using Takwene.Domain.Enums;
using Takwene.Domain.Exceptions;

namespace Takwene.Domain.Entities;

public class Track
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ArtistId { get; set; }
    public Artist Artist { get; set; } = null!;

    /// <summary>International Standard Recording Code — unique per recording.</summary>
    public string Isrc { get; set; } = string.Empty;

    public DateOnly ReleaseDate { get; set; }
    public string Genre { get; set; } = string.Empty;
    public TrackStatus Status { get; private set; } = TrackStatus.Draft;

    public ICollection<TrackDistribution> Distributions { get; set; } = new List<TrackDistribution>();

    /// <summary>
    /// Allowed lifecycle: Draft → Submitted → Distributed, plus Submitted → Draft (pulled back for edits).
    /// Distributed is terminal: once a track is live on DSPs it cannot silently go back to draft.
    /// </summary>
    private static readonly Dictionary<TrackStatus, TrackStatus[]> AllowedTransitions = new()
    {
        [TrackStatus.Draft] = [TrackStatus.Submitted],
        [TrackStatus.Submitted] = [TrackStatus.Distributed, TrackStatus.Draft],
        [TrackStatus.Distributed] = [],
    };

    public static bool CanTransition(TrackStatus from, TrackStatus to) =>
        AllowedTransitions.TryGetValue(from, out var targets) && targets.Contains(to);

    public void ChangeStatus(TrackStatus newStatus)
    {
        if (newStatus == Status) return;
        if (!CanTransition(Status, newStatus))
            throw new InvalidStatusTransitionException(Status.ToString(), newStatus.ToString());
        Status = newStatus;
    }

    /// <summary>
    /// Submits the track to the given DSPs. Creates one pending distribution per DSP and
    /// moves a draft track to Submitted. Re-submitting to a DSP that already has a distribution is rejected.
    /// </summary>
    public IReadOnlyList<TrackDistribution> DistributeTo(IEnumerable<int> dspIds, DateTime nowUtc)
    {
        if (Status == TrackStatus.Distributed)
            throw new DomainException("Track is already distributed.");

        var ids = dspIds.Distinct().ToList();
        var duplicates = ids.Where(id => Distributions.Any(d => d.DspId == id)).ToList();
        if (duplicates.Count > 0)
            throw new DomainException($"Track has already been submitted to DSP(s): {string.Join(", ", duplicates)}.");

        var created = ids.Select(id => new TrackDistribution
        {
            DspId = id,
            SubmittedAt = nowUtc,
            Status = DistributionStatus.Pending,
        }).ToList();

        foreach (var d in created) Distributions.Add(d);

        if (Status == TrackStatus.Draft) Status = TrackStatus.Submitted;
        return created;
    }

    /// <summary>Used by seeding/factories to set an initial status without going through transitions.</summary>
    public static Track Create(string title, int artistId, string isrc, DateOnly releaseDate, string genre,
        TrackStatus status = TrackStatus.Draft) => new()
    {
        Title = title,
        ArtistId = artistId,
        Isrc = isrc,
        ReleaseDate = releaseDate,
        Genre = genre,
        Status = status,
    };
}
