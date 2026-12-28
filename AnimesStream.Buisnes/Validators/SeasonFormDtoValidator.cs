using AnimeStream.Buisnes.DTOs.SeasonDtos;
using FluentValidation;

namespace AnimeStream.Buisnes.Validators
{
    public class SeasonFormDtoValidator : AbstractValidator<SeasonFormDto>
    {
        public SeasonFormDtoValidator()
        {
            RuleFor(x => x.SeasonNumber)
                .InclusiveBetween(1, 100).WithMessage("Sezon nömrəsi 1-100 arası olmalıdır");

            RuleFor(x => x.Title)
                .MaximumLength(150).WithMessage("Ad ən çox 150 simvol ola bilər");
        }
    }
}
