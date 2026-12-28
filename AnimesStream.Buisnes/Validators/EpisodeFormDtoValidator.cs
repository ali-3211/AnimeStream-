using AnimeStream.Buisnes.DTOs.EpisodeDtos;
using FluentValidation;

namespace AnimeStream.Buisnes.Validators
{
    public class EpisodeFormDtoValidator : AbstractValidator<EpisodeFormDto>
    {
        public EpisodeFormDtoValidator()
        {
            RuleFor(x => x.SeasonId)
                .GreaterThan(0).WithMessage("Sezon seç");

            RuleFor(x => x.EpisodeNumber)
                .InclusiveBetween(1, 5000).WithMessage("Bölüm nömrəsi 1-5000 arası olmalıdır");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Bölümün adını yaz")
                .MaximumLength(150).WithMessage("Ad ən çox 150 simvol ola bilər");

            RuleFor(x => x.YouTubeId)
                .Matches("^[a-zA-Z0-9_-]{11}$").WithMessage("YouTube kodu 11 simvoldur, məsələn RIyb52EMx8c");

            RuleFor(x => x.DurationSeconds)
                .InclusiveBetween(0, 86400).WithMessage("Müddət düzgün deyil");
        }
    }
}
