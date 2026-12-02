using FluentValidation;
using Takwene.Application.Common;
using Takwene.Domain.Enums;

namespace Takwene.Application.Tracks;

public class CreateTrackRequestValidator : AbstractValidator<CreateTrackRequest>
{
    public CreateTrackRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.ArtistId).GreaterThan(0);
        RuleFor(x => x.Genre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Isrc)
            .NotEmpty()
            .Must(Isrc.IsValid)
            .WithMessage("ISRC must follow the CC-XXX-YY-NNNNN format (e.g. EG-A01-24-00001).");
        RuleFor(x => x.ReleaseDate)
            .Must(d => d.Year >= 1900)
            .WithMessage("Release date is not valid.");
    }
}

public class TrackQueryValidator : AbstractValidator<TrackQuery>
{
    public TrackQueryValidator()
    {
        RuleFor(x => x.ArtistId).GreaterThan(0).When(x => x.ArtistId.HasValue);
        RuleFor(x => x.Genre).MaximumLength(100);
        RuleFor(x => x.Status)
            .Must(s => EnumParsing.TryParseName<TrackStatus>(s, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.Status))
            .WithMessage($"Status must be one of: {EnumParsing.AllowedValues<TrackStatus>()}.");
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public class DistributeTrackRequestValidator : AbstractValidator<DistributeTrackRequest>
{
    public DistributeTrackRequestValidator()
    {
        RuleFor(x => x.DspIds).NotEmpty().WithMessage("At least one DSP id is required.");
        RuleFor(x => x.DspIds.Count).LessThanOrEqualTo(50).When(x => x.DspIds is not null);
        RuleForEach(x => x.DspIds).GreaterThan(0);
    }
}

public class UpdateTrackStatusRequestValidator : AbstractValidator<UpdateTrackStatusRequest>
{
    public UpdateTrackStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => EnumParsing.TryParseName<TrackStatus>(s, out _))
            .WithMessage($"Status must be one of: {EnumParsing.AllowedValues<TrackStatus>()}.");
    }
}
