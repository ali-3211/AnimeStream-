using AnimeStream.Buisnes.DTOs.UserDtos;
using FluentValidation;

namespace AnimeStream.Buisnes.Validators
{
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.UserNameOrEmail)
                .NotEmpty().WithMessage("Email və ya istifadəçi adını yaz");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifrəni yaz");
        }
    }
}
