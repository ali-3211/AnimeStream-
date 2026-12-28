using AnimeStream.Buisnes.DTOs.AnimeDtos;
using FluentValidation;

namespace AnimeStream.Buisnes.Validators
{
    public class AnimeFormDtoValidator : AbstractValidator<AnimeFormDto>
    {
        public AnimeFormDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Adı yaz")
                .MaximumLength(150).WithMessage("Ad ən çox 150 simvol ola bilər");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Təsviri yaz")
                .Length(10, 2000).WithMessage("Təsvir 10-2000 simvol olmalıdır");

            RuleFor(x => x.ReleaseYear)
                .InclusiveBetween(1950, 2100).WithMessage("İl 1950-2100 arası olmalıdır");

            RuleFor(x => x.Rating)
                .InclusiveBetween(0, 10).WithMessage("Reytinq 0-10 arası olmalıdır");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Status seç");

            RuleFor(x => x.Color)
                .NotEmpty().WithMessage("Rəng seç")
                .Matches("^#[0-9a-fA-F]{6}$").WithMessage("Rəng #ff2b4e formatında olmalıdır");

            RuleFor(x => x.TrailerId)
                .Matches("^[a-zA-Z0-9_-]{11}$").WithMessage("YouTube kodu 11 simvoldur, məsələn RIyb52EMx8c");

            RuleFor(x => x.StudioId)
                .GreaterThan(0).WithMessage("Studiya seç");

            RuleFor(x => x.GenreIds)
                .NotEmpty().WithMessage("Ən azı bir janr seç");
        }
    }
}
