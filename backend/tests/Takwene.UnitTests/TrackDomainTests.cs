using Takwene.Domain.Entities;
using Takwene.Domain.Enums;
using Takwene.Domain.Exceptions;

namespace Takwene.UnitTests;

public class TrackDomainTests
{
    private static Track NewTrack(TrackStatus status = TrackStatus.Draft) =>
        Track.Create("Song", 1, "EGA012400001", new DateOnly(2025, 1, 1), "Pop", status);

    [Theory]
    [InlineData(TrackStatus.Draft, TrackStatus.Submitted)]
    [InlineData(TrackStatus.Submitted, TrackStatus.Distributed)]
    [InlineData(TrackStatus.Submitted, TrackStatus.Draft)]
    public void ChangeStatus_allows_valid_transitions(TrackStatus from, TrackStatus to)
    {
        var track = NewTrack(from);
        track.ChangeStatus(to);
        Assert.Equal(to, track.Status);
    }

    [Theory]
    [InlineData(TrackStatus.Draft, TrackStatus.Distributed)]
    [InlineData(TrackStatus.Distributed, TrackStatus.Draft)]
    [InlineData(TrackStatus.Distributed, TrackStatus.Submitted)]
    public void ChangeStatus_rejects_invalid_transitions(TrackStatus from, TrackStatus to)
    {
        var track = NewTrack(from);
        Assert.Throws<InvalidStatusTransitionException>(() => track.ChangeStatus(to));
        Assert.Equal(from, track.Status);
    }

    [Fact]
    public void ChangeStatus_to_same_status_is_a_no_op()
    {
        var track = NewTrack(TrackStatus.Distributed);
        track.ChangeStatus(TrackStatus.Distributed);
        Assert.Equal(TrackStatus.Distributed, track.Status);
    }

    [Fact]
    public void DistributeTo_creates_pending_rows_and_submits_a_draft()
    {
        var track = NewTrack();
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var created = track.DistributeTo([1, 2, 2], now);

        Assert.Equal(2, created.Count); // duplicates in the request are collapsed
        Assert.All(created, d => Assert.Equal(DistributionStatus.Pending, d.Status));
        Assert.All(created, d => Assert.Equal(now, d.SubmittedAt));
        Assert.Equal(TrackStatus.Submitted, track.Status);
    }

    [Fact]
    public void DistributeTo_rejects_a_dsp_the_track_was_already_sent_to()
    {
        var track = NewTrack();
        track.DistributeTo([1], DateTime.UtcNow);

        var ex = Assert.Throws<DomainException>(() => track.DistributeTo([1, 3], DateTime.UtcNow));
        Assert.Contains("1", ex.Message);
        Assert.Single(track.Distributions);
    }

    [Fact]
    public void DistributeTo_rejects_an_already_distributed_track()
    {
        var track = NewTrack(TrackStatus.Distributed);
        Assert.Throws<DomainException>(() => track.DistributeTo([1], DateTime.UtcNow));
    }
}
