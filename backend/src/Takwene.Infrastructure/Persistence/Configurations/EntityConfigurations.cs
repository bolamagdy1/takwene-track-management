using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Takwene.Domain.Entities;

namespace Takwene.Infrastructure.Persistence.Configurations;

public class ArtistConfiguration : IEntityTypeConfiguration<Artist>
{
    public void Configure(EntityTypeBuilder<Artist> b)
    {
        b.ToTable("Artists");
        b.Property(a => a.Name).HasMaxLength(200).IsRequired();
        b.Property(a => a.Email).HasMaxLength(320).IsRequired();
        b.Property(a => a.Country).HasMaxLength(2).IsFixedLength().IsRequired();
        b.HasIndex(a => a.Email).IsUnique();
    }
}

public class TrackConfiguration : IEntityTypeConfiguration<Track>
{
    public void Configure(EntityTypeBuilder<Track> b)
    {
        b.ToTable("Tracks");
        b.Property(t => t.Title).HasMaxLength(300).IsRequired();
        b.Property(t => t.Isrc).HasMaxLength(12).IsFixedLength().IsRequired();
        b.Property(t => t.Genre).HasMaxLength(100).IsRequired();
        b.Property(t => t.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        b.HasIndex(t => t.Isrc).IsUnique();
        b.HasIndex(t => t.Status);
        b.HasIndex(t => t.Genre);

        b.HasOne(t => t.Artist)
            .WithMany(a => a.Tracks)
            .HasForeignKey(t => t.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class DspConfiguration : IEntityTypeConfiguration<Dsp>
{
    public void Configure(EntityTypeBuilder<Dsp> b)
    {
        b.ToTable("Dsps");
        b.Property(d => d.Name).HasMaxLength(100).IsRequired();
        b.HasIndex(d => d.Name).IsUnique();
    }
}

public class TrackDistributionConfiguration : IEntityTypeConfiguration<TrackDistribution>
{
    public void Configure(EntityTypeBuilder<TrackDistribution> b)
    {
        b.ToTable("TrackDistributions");
        b.Property(d => d.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        // A track can be submitted to each DSP only once.
        b.HasIndex(d => new { d.TrackId, d.DspId }).IsUnique();

        b.HasOne(d => d.Track)
            .WithMany(t => t.Distributions)
            .HasForeignKey(d => d.TrackId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(d => d.Dsp)
            .WithMany(p => p.Distributions)
            .HasForeignKey(d => d.DspId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
