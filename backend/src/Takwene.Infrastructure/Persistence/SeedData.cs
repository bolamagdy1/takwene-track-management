using Microsoft.EntityFrameworkCore;
using Takwene.Domain.Entities;
using Takwene.Domain.Enums;

namespace Takwene.Infrastructure.Persistence;

/// <summary>
/// Deterministic seed data applied through migrations (HasData), so `dotnet ef database update`
/// produces the same database everywhere. Artists are fictional; emails use the reserved example.com domain.
/// </summary>
internal static class SeedData
{
    public static void Apply(ModelBuilder mb)
    {
        mb.Entity<Dsp>().HasData(
            new Dsp { Id = 1, Name = "Spotify" },
            new Dsp { Id = 2, Name = "Apple Music" },
            new Dsp { Id = 3, Name = "YouTube Music" },
            new Dsp { Id = 4, Name = "Anghami" });

        mb.Entity<Artist>().HasData(
            new Artist { Id = 1, Name = "Nour El Sayed", Email = "nour.elsayed@example.com", Country = "EG" },
            new Artist { Id = 2, Name = "Rami Haddad", Email = "rami.haddad@example.com", Country = "LB" },
            new Artist { Id = 3, Name = "Layla Al Mansouri", Email = "layla.almansouri@example.com", Country = "AE" },
            new Artist { Id = 4, Name = "Youssef Benali", Email = "youssef.benali@example.com", Country = "MA" },
            new Artist { Id = 5, Name = "Zaki El Masry", Email = "zaki.elmasry@example.com", Country = "EG" });

        var tracks = new[]
        {
            Seed(1, "Leil El Qahera", 1, "EGA012400001", new(2024, 3, 14), "Arabic Pop", TrackStatus.Distributed),
            Seed(2, "Ya Habibi Ta'ala", 1, "EGA012500002", new(2025, 6, 1), "Arabic Pop", TrackStatus.Submitted),
            Seed(3, "Beirut Rooftops", 2, "LBB022400011", new(2024, 9, 20), "Indie", TrackStatus.Distributed),
            Seed(4, "Ma Fi Shi", 2, "LBB022600012", new(2026, 1, 10), "Indie", TrackStatus.Draft),
            Seed(5, "Rimal", 3, "AEC032400021", new(2024, 11, 5), "Khaleeji", TrackStatus.Distributed),
            Seed(6, "Sahra Ma'ak", 3, "AEC032500022", new(2025, 12, 12), "Khaleeji", TrackStatus.Submitted),
            Seed(7, "Wahran Nights", 4, "MAD042500031", new(2025, 4, 18), "Rai", TrackStatus.Submitted),
            Seed(8, "Casablanca Flow", 4, "MAD042600032", new(2026, 2, 27), "Hip-Hop", TrackStatus.Draft),
            Seed(9, "Mahragan El Shaware'", 5, "EGE052500041", new(2025, 8, 8), "Mahraganat", TrackStatus.Distributed),
            Seed(10, "Bassita", 5, "EGE052600042", new(2026, 3, 3), "Mahraganat", TrackStatus.Draft),
        };
        mb.Entity<Track>().HasData(tracks);

        static DateTime At(int y, int m, int d) => new(y, m, d, 9, 0, 0, DateTimeKind.Utc);

        mb.Entity<TrackDistribution>().HasData(
            // Distributed tracks: live on most DSPs, one rejection to show a realistic mix.
            Dist(1, 1, 1, At(2024, 3, 1), DistributionStatus.Live),
            Dist(2, 1, 2, At(2024, 3, 1), DistributionStatus.Live),
            Dist(3, 1, 4, At(2024, 3, 1), DistributionStatus.Live),
            Dist(4, 3, 1, At(2024, 9, 5), DistributionStatus.Live),
            Dist(5, 3, 3, At(2024, 9, 5), DistributionStatus.Rejected),
            Dist(6, 5, 1, At(2024, 10, 20), DistributionStatus.Live),
            Dist(7, 5, 2, At(2024, 10, 20), DistributionStatus.Live),
            Dist(8, 5, 3, At(2024, 10, 20), DistributionStatus.Live),
            Dist(9, 5, 4, At(2024, 10, 20), DistributionStatus.Live),
            Dist(10, 9, 3, At(2025, 7, 25), DistributionStatus.Live),
            Dist(11, 9, 4, At(2025, 7, 25), DistributionStatus.Live),
            // Submitted tracks: still in review.
            Dist(12, 2, 1, At(2025, 5, 15), DistributionStatus.Pending),
            Dist(13, 2, 4, At(2025, 5, 15), DistributionStatus.Pending),
            Dist(14, 6, 2, At(2025, 11, 28), DistributionStatus.Pending),
            Dist(15, 7, 1, At(2025, 4, 2), DistributionStatus.Rejected),
            Dist(16, 7, 3, At(2025, 4, 2), DistributionStatus.Pending));
    }

    private static Track Seed(int id, string title, int artistId, string isrc, DateOnly release, string genre,
        TrackStatus status)
    {
        var track = Track.Create(title, artistId, isrc, release, genre, status);
        track.Id = id;
        return track;
    }

    private static TrackDistribution Dist(int id, int trackId, int dspId, DateTime submittedAt,
        DistributionStatus status) => new()
    {
        Id = id, TrackId = trackId, DspId = dspId, SubmittedAt = submittedAt, Status = status,
    };
}
