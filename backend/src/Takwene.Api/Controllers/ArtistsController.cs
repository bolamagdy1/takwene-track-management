using Microsoft.AspNetCore.Mvc;
using Takwene.Application.Artists;

namespace Takwene.Api.Controllers;

/// <summary>Artist endpoints. Both require a JWT: the list exposes artist emails (personal data).</summary>
[ApiController]
[Route("api/artists")]
public class ArtistsController(IArtistService artists) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ArtistDto>>(StatusCodes.Status200OK)]
    public async Task<IReadOnlyList<ArtistDto>> GetAll(CancellationToken ct) => await artists.GetAllAsync(ct);

    [HttpPost]
    [ProducesResponseType<ArtistDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ArtistDto>> Create(CreateArtistRequest request, CancellationToken ct)
    {
        var artist = await artists.CreateAsync(request, ct);
        return Created($"/api/artists/{artist.Id}", artist);
    }
}
