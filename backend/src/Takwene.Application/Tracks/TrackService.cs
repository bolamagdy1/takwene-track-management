using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Takwene.Application.Common;
using Takwene.Domain.Entities;
using Takwene.Domain.Enums;
using Takwene.Domain.Exceptions;

namespace Takwene.Application.Tracks;

public interface ITrackService
{
    Task<PagedResult<TrackSummaryDto>> GetAsync(TrackQuery query, CancellationToken ct);
    Task<TrackDetailDto> GetByIdAsync(int id, CancellationToken ct);
    Task<TrackDetailDto> CreateAsync(CreateTrackRequest request, CancellationToken ct);
    Task<TrackDetailDto> DistributeAsync(int id, DistributeTrackRequest request, CancellationToken ct);
    Task<TrackDetailDto> UpdateStatusAsync(int id, UpdateTrackStatusRequest request, CancellationToken ct);
}

public class TrackService(
    IApplicationDbContext db,
    TimeProvider clock,
    IValidator<TrackQuery> queryValidator,
    IValidator<CreateTrackRequest> createValidator,
    IValidator<DistributeTrackRequest> distributeValidator,
    IValidator<UpdateTrackStatusRequest> statusValidator) : ITrackService
{
    public async Task<PagedResult<TrackSummaryDto>> GetAsync(TrackQuery query, CancellationToken ct)
    {
        await queryValidator.ValidateAndThrowAsync(query, ct);

        var tracks = db.Tracks.AsNoTracking();

        if (query.ArtistId is { } artistId)
            tracks = tracks.Where(t => t.ArtistId == artistId);

        if (!string.IsNullOrWhiteSpace(query.Genre))
        {
            // Case-insensitive match; ToLower() translates to SQL LOWER() on every provider.
            var genre = query.Genre.Trim().ToLower();
            tracks = tracks.Where(t => t.Genre.ToLower() == genre);
        }

        if (EnumParsing.TryParseName<TrackStatus>(query.Status, out var status))
            tracks = tracks.Where(t => t.Status == status);

        var total = await tracks.CountAsync(ct);
        var rows = await tracks
            .OrderByDescending(t => t.ReleaseDate).ThenBy(t => t.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(t => new
            {
                t.Id, t.Title, t.ArtistId, ArtistName = t.Artist.Name, t.Isrc, t.ReleaseDate, t.Genre, t.Status,
            })
            .ToListAsync(ct);

        var items = rows
            .Select(t => new TrackSummaryDto(t.Id, t.Title, t.ArtistId, t.ArtistName, t.Isrc, t.ReleaseDate,
                t.Genre, ToApi(t.Status)))
            .ToList();

        return new PagedResult<TrackSummaryDto>(items, query.Page, query.PageSize, total);
    }

    public async Task<TrackDetailDto> GetByIdAsync(int id, CancellationToken ct)
    {
        var track = await db.Tracks.AsNoTracking()
            .Include(t => t.Artist)
            .Include(t => t.Distributions).ThenInclude(d => d.Dsp)
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException(nameof(Track), id);

        return ToDetail(track);
    }

    public async Task<TrackDetailDto> CreateAsync(CreateTrackRequest request, CancellationToken ct)
    {
        await createValidator.ValidateAndThrowAsync(request, ct);

        if (!await db.Artists.AnyAsync(a => a.Id == request.ArtistId, ct))
            throw new NotFoundException(nameof(Artist), request.ArtistId);

        var isrc = Isrc.Normalize(request.Isrc);
        // Friendly pre-check; the unique index on Isrc is the real guarantee under concurrency.
        if (await db.Tracks.AnyAsync(t => t.Isrc == isrc, ct))
            throw new ConflictException($"A track with ISRC '{isrc}' already exists.");

        var track = Track.Create(request.Title.Trim(), request.ArtistId, isrc, request.ReleaseDate, request.Genre.Trim());
        db.Tracks.Add(track);
        await db.SaveChangesAsync(ct);

        return await GetByIdAsync(track.Id, ct);
    }

    public async Task<TrackDetailDto> DistributeAsync(int id, DistributeTrackRequest request, CancellationToken ct)
    {
        await distributeValidator.ValidateAndThrowAsync(request, ct);

        var track = await db.Tracks
            .Include(t => t.Distributions)
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException(nameof(Track), id);

        var requested = request.DspIds.Distinct().ToList();
        var existing = await db.Dsps.Where(d => requested.Contains(d.Id)).Select(d => d.Id).ToListAsync(ct);
        var missing = requested.Except(existing).ToList();
        if (missing.Count > 0)
            throw new NotFoundException("DSP", string.Join(", ", missing));

        // The domain enforces "no duplicate DSP" and Draft -> Submitted; the composite unique
        // index (TrackId, DspId) backs it up. SaveChanges runs as a single transaction.
        track.DistributeTo(requested, clock.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task<TrackDetailDto> UpdateStatusAsync(int id, UpdateTrackStatusRequest request, CancellationToken ct)
    {
        await statusValidator.ValidateAndThrowAsync(request, ct);
        EnumParsing.TryParseName<TrackStatus>(request.Status, out var newStatus);

        var track = await db.Tracks.FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException(nameof(Track), id);

        track.ChangeStatus(newStatus);
        await db.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    private static string ToApi<TEnum>(TEnum value) where TEnum : struct, Enum =>
        value.ToString().ToLowerInvariant();

    private static TrackDetailDto ToDetail(Track t) => new(
        t.Id, t.Title, t.ArtistId, t.Artist.Name, t.Artist.Country, t.Isrc, t.ReleaseDate, t.Genre,
        ToApi(t.Status),
        t.Distributions
            .OrderBy(d => d.Dsp.Name)
            .Select(d => new TrackDistributionDto(d.Id, d.DspId, d.Dsp.Name, d.SubmittedAt, ToApi(d.Status)))
            .ToList());
}
