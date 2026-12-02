namespace Takwene.Application.Artists;

public record ArtistDto(int Id, string Name, string Email, string Country, int TrackCount);

public record CreateArtistRequest(string Name, string Email, string Country);
