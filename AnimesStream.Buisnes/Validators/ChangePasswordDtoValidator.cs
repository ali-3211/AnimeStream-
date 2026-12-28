using AnimeStream.Buisnes.DTOs.UserDtos;
using FluentValidation;

namespace AnimeStream.Buisnes.Validators
{
    public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
    {
        public ChangePasswordDtoValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Hazırkı şifrəni yaz");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Yeni şifrəni yaz")
                .Length(8, 64).WithMessage("Şifrə 8-64 simvol olmalıdır");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Yeni şifrəni təkrar yaz")
                .Equal(x => x.NewPassword).WithMessage("Şifrələr eyni deyil");
        }
    }
}
