using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Takwene.Application.Common;
using Takwene.Domain.Entities;
using Takwene.Domain.Exceptions;

namespace Takwene.Application.Artists;

public interface IArtistService
{
    Task<IReadOnlyList<ArtistDto>> GetAllAsync(CancellationToken ct);
    Task<ArtistDto> CreateAsync(CreateArtistRequest request, CancellationToken ct);
}

public class ArtistService(IApplicationDbContext db, IValidator<CreateArtistRequest> validator) : IArtistService
{
    public async Task<IReadOnlyList<ArtistDto>> GetAllAsync(CancellationToken ct) =>
        await db.Artists.AsNoTracking()
            .OrderBy(a => a.Name)
            .Select(a => new ArtistDto(a.Id, a.Name, a.Email, a.Country, a.Tracks.Count))
            .ToListAsync(ct);

    public async Task<ArtistDto> CreateAsync(CreateArtistRequest request, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Artists.AnyAsync(a => a.Email == email, ct))
            throw new ConflictException($"An artist with email '{email}' already exists.");

        var artist = new Artist
        {
            Name = request.Name.Trim(),
            Email = email,
            Country = request.Country.Trim().ToUpperInvariant(),
        };
        db.Artists.Add(artist);
        await db.SaveChangesAsync(ct);

        return new ArtistDto(artist.Id, artist.Name, artist.Email, artist.Country, 0);
    }
}
