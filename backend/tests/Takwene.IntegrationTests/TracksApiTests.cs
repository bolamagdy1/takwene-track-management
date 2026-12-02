using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Takwene.Application.Auth;
using Takwene.Application.Common;
using Takwene.Application.Tracks;

namespace Takwene.IntegrationTests;

public class TracksApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private async Task<HttpClient> AuthorizedClientAsync()
    {
        var client = factory.CreateClient();
        var res = await client.PostAsJsonAsync("/api/auth/token", new LoginRequest(ApiFactory.Username, ApiFactory.Password));
        res.EnsureSuccessStatusCode();
        var token = await res.Content.ReadFromJsonAsync<TokenResponse>(Json);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
        return client;
    }

    [Fact]
    public async Task Seeded_tracks_are_listed_and_filterable_by_status()
    {
        var client = factory.CreateClient();

        var all = await client.GetFromJsonAsync<PagedResult<TrackSummaryDto>>("/api/tracks?pageSize=100", Json);
        Assert.True(all!.TotalCount >= 8);

        var drafts = await client.GetFromJsonAsync<PagedResult<TrackSummaryDto>>("/api/tracks?status=DRAFT&pageSize=100", Json);
        Assert.NotEmpty(drafts!.Items);
        Assert.All(drafts.Items, t => Assert.Equal("draft", t.Status));
    }

    [Fact]
    public async Task Genre_filter_is_case_insensitive()
    {
        var client = factory.CreateClient();
        var result = await client.GetFromJsonAsync<PagedResult<TrackSummaryDto>>("/api/tracks?genre=khaleeji", Json);
        Assert.NotEmpty(result!.Items);
        Assert.All(result.Items, t => Assert.Equal("Khaleeji", t.Genre));
    }

    [Fact]
    public async Task Invalid_status_filter_returns_400_with_field_error()
    {
        var res = await factory.CreateClient().GetAsync("/api/tracks?status=live");
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Contains("\"status\"", await res.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Track_detail_includes_dsp_distributions()
    {
        var track = await factory.CreateClient().GetFromJsonAsync<TrackDetailDto>("/api/tracks/1", Json);
        Assert.NotEmpty(track!.Distributions);
        Assert.All(track.Distributions, d => Assert.False(string.IsNullOrEmpty(d.DspName)));
    }

    [Fact]
    public async Task Unknown_track_returns_404_problem_details()
    {
        var res = await factory.CreateClient().GetAsync("/api/tracks/99999");
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
        Assert.Equal("application/problem+json", res.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("POST", "/api/tracks")]
    [InlineData("POST", "/api/tracks/1/distribute")]
    [InlineData("PATCH", "/api/tracks/1/status")]
    [InlineData("GET", "/api/artists")]
    [InlineData("POST", "/api/artists")]
    public async Task Protected_endpoints_require_a_token(string method, string url)
    {
        var req = new HttpRequestMessage(new HttpMethod(method), url) { Content = JsonContent.Create(new { }) };
        var res = await factory.CreateClient().SendAsync(req);
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Wrong_password_returns_401()
    {
        var res = await factory.CreateClient().PostAsJsonAsync("/api/auth/token", new LoginRequest(ApiFactory.Username, "nope"));
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Create_distribute_and_publish_a_track()
    {
        var client = await AuthorizedClientAsync();

        var create = await client.PostAsJsonAsync("/api/tracks",
            new CreateTrackRequest("Integration Song", 1, "EG-T01-26-12345", new DateOnly(2026, 6, 1), "Arabic Pop"));
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var track = await create.Content.ReadFromJsonAsync<TrackDetailDto>(Json);
        Assert.Equal("draft", track!.Status);
        Assert.Equal("EGT012612345", track.Isrc);

        var duplicate = await client.PostAsJsonAsync("/api/tracks",
            new CreateTrackRequest("Copy", 1, "EGT012612345", new DateOnly(2026, 6, 1), "Arabic Pop"));
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);

        var distribute = await client.PostAsJsonAsync($"/api/tracks/{track.Id}/distribute", new DistributeTrackRequest([1, 2]));
        distribute.EnsureSuccessStatusCode();
        var distributed = await distribute.Content.ReadFromJsonAsync<TrackDetailDto>(Json);
        Assert.Equal("submitted", distributed!.Status);
        Assert.Equal(2, distributed.Distributions.Count);
        Assert.All(distributed.Distributions, d => Assert.Equal("pending", d.Status));
        Assert.All(distributed.Distributions, d => Assert.Equal(DateTimeKind.Utc, d.SubmittedAt.Kind));

        var again = await client.PostAsJsonAsync($"/api/tracks/{track.Id}/distribute", new DistributeTrackRequest([2]));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);

        var publish = await client.PatchAsJsonAsync($"/api/tracks/{track.Id}/status", new UpdateTrackStatusRequest("distributed"));
        publish.EnsureSuccessStatusCode();

        var backToDraft = await client.PatchAsJsonAsync($"/api/tracks/{track.Id}/status", new UpdateTrackStatusRequest("draft"));
        Assert.Equal(HttpStatusCode.Conflict, backToDraft.StatusCode);
    }

    [Fact]
    public async Task Distribute_to_unknown_dsp_returns_404()
    {
        var client = await AuthorizedClientAsync();
        var res = await client.PostAsJsonAsync("/api/tracks/4/distribute", new DistributeTrackRequest([999]));
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task Create_track_with_invalid_payload_returns_validation_errors()
    {
        var client = await AuthorizedClientAsync();
        var res = await client.PostAsJsonAsync("/api/tracks",
            new CreateTrackRequest("", 1, "not-an-isrc", new DateOnly(2026, 1, 1), ""));
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var body = await res.Content.ReadAsStringAsync();
        Assert.Contains("\"isrc\"", body);
        Assert.Contains("\"title\"", body);
    }
}
