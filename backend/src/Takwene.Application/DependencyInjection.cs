using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Takwene.Application.Artists;
using Takwene.Application.Dsps;
using Takwene.Application.Tracks;

namespace Takwene.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IArtistService, ArtistService>();
        services.AddScoped<ITrackService, TrackService>();
        services.AddScoped<IDspService, DspService>();
        return services;
    }
}
