using AnimeStream.Buisnes.DTOs.CommonDtos;
using FluentValidation;

namespace AnimeStream.Buisnes.Validators
{
    public class NameFormDtoValidator : AbstractValidator<NameFormDto>
    {
        public NameFormDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ad boş ola bilməz")
                .Length(2, 50).WithMessage("Ad 2-50 simvol olmalıdır");
        }
    }
}
