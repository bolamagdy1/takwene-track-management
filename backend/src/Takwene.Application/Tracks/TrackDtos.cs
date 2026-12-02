namespace Takwene.Application.Tracks;

public record TrackSummaryDto(
    int Id, string Title, int ArtistId, string ArtistName, string Isrc,
    DateOnly ReleaseDate, string Genre, string Status);

public record TrackDistributionDto(int Id, int DspId, string DspName, DateTime SubmittedAt, string Status);

public record TrackDetailDto(
    int Id, string Title, int ArtistId, string ArtistName, string ArtistCountry, string Isrc,
    DateOnly ReleaseDate, string Genre, string Status, IReadOnlyList<TrackDistributionDto> Distributions);

public record CreateTrackRequest(string Title, int ArtistId, string Isrc, DateOnly ReleaseDate, string Genre);

/// <summary>Query-string filters for GET /api/tracks. Strings are validated rather than bound to enums
/// so callers get a meaningful 400 instead of a silently ignored filter.</summary>
public record TrackQuery
{
    public int? ArtistId { get; init; }
    public string? Genre { get; init; }
    public string? Status { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public record DistributeTrackRequest(IReadOnlyList<int> DspIds);

public record UpdateTrackStatusRequest(string Status);
