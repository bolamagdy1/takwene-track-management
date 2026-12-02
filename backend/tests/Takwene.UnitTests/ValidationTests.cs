using Takwene.Application.Artists;
using Takwene.Application.Common;
using Takwene.Application.Tracks;

namespace Takwene.UnitTests;

public class ValidationTests
{
    [Theory]
    [InlineData("EG-A01-24-00001", true)]
    [InlineData("ega012400001", true)]
    [InlineData("USRC17607839", true)]
    [InlineData("EGA01240001", false)]   // too short
    [InlineData("1GA012400001", false)]  // country must be letters
    [InlineData("EGA0124000AB", false)]  // year/designation must be digits
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Isrc_validation(string? isrc, bool expected) => Assert.Equal(expected, Isrc.IsValid(isrc));

    [Fact]
    public void Isrc_normalize_strips_hyphens_and_uppercases() =>
        Assert.Equal("EGA012400001", Isrc.Normalize(" eg-a01-24-00001 "));

    [Theory]
    [InlineData("draft", true)]
    [InlineData("SUBMITTED", true)]
    [InlineData("Distributed", true)]
    [InlineData("live", false)]
    [InlineData("1", false)] // Enum.TryParse would accept numeric strings
    public void Status_update_validation(string status, bool expected)
    {
        var result = new UpdateTrackStatusRequestValidator().Validate(new UpdateTrackStatusRequest(status));
        Assert.Equal(expected, result.IsValid);
    }

    [Fact]
    public void Create_artist_requires_valid_email_and_iso_country()
    {
        var result = new CreateArtistRequestValidator().Validate(new CreateArtistRequest("Name", "not-an-email", "Egypt"));
        Assert.Contains(result.Errors, e => e.PropertyName == "Email");
        Assert.Contains(result.Errors, e => e.PropertyName == "Country");
    }

    [Fact]
    public void Distribute_requires_at_least_one_dsp()
    {
        var result = new DistributeTrackRequestValidator().Validate(new DistributeTrackRequest([]));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Track_query_rejects_oversized_pages()
    {
        var result = new TrackQueryValidator().Validate(new TrackQuery { PageSize = 1000 });
        Assert.False(result.IsValid);
    }
}
