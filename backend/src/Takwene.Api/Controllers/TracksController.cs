using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Takwene.Application.Common;
using Takwene.Application.Tracks;

namespace Takwene.Api.Controllers;

/// <summary>Reads are public; every write requires a JWT (fallback authorization policy).</summary>
[ApiController]
[Route("api/tracks")]
public class TracksController(ITrackService tracks) : ControllerBase
{
    /// <summary>List tracks. Filters: artistId, genre (case-insensitive), status (draft|submitted|distributed).</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<PagedResult<TrackSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public Task<PagedResult<TrackSummaryDto>> Get([FromQuery] TrackQuery query, CancellationToken ct) =>
        tracks.GetAsync(query, ct);

    /// <summary>Track details including per-DSP distribution statuses.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType<TrackDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<TrackDetailDto> GetById(int id, CancellationToken ct) => tracks.GetByIdAsync(id, ct);

    [HttpPost]
    [ProducesResponseType<TrackDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TrackDetailDto>> Create(CreateTrackRequest request, CancellationToken ct)
    {
        var track = await tracks.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = track.Id }, track);
    }

    /// <summary>Submit a track to one or more DSPs. A draft track moves to "submitted".</summary>
    [HttpPost("{id:int}/distribute")]
    [ProducesResponseType<TrackDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<TrackDetailDto> Distribute(int id, DistributeTrackRequest request, CancellationToken ct) =>
        tracks.DistributeAsync(id, request, ct);

    /// <summary>Change status. Allowed: draft→submitted, submitted→distributed, submitted→draft.</summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<TrackDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<TrackDetailDto> UpdateStatus(int id, UpdateTrackStatusRequest request, CancellationToken ct) =>
        tracks.UpdateStatusAsync(id, request, ct);
}
