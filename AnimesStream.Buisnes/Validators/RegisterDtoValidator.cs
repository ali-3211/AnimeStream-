using AnimeStream.Buisnes.DTOs.UserDtos;
using FluentValidation;

namespace AnimeStream.Buisnes.Validators
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Ad və soyadı yaz")
                .Length(3, 100).WithMessage("Ad və soyad 3-100 simvol olmalıdır");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("İstifadəçi adını yaz")
                .Matches("^[a-zA-Z0-9_.]{3,20}$").WithMessage("3-20 simvol: ingilis hərfləri, rəqəm, nöqtə və alt xətt");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email yaz")
                .EmailAddress().WithMessage("Email düzgün deyil")
                .MaximumLength(200).WithMessage("Email çox uzundur");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifrə yaz")
                .Length(8, 64).WithMessage("Şifrə 8-64 simvol olmalıdır");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Şifrəni təkrar yaz")
                .Equal(x => x.Password).WithMessage("Şifrələr eyni deyil");
        }
    }
}
