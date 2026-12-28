using AnimeStream.Buisnes.DTOs.UserDtos;
using FluentValidation;

namespace AnimeStream.Buisnes.Validators
{
    public class ProfileUpdateDtoValidator : AbstractValidator<ProfileUpdateDto>
    {
        public ProfileUpdateDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Ad və soyadı yaz")
                .Length(3, 100).WithMessage("Ad və soyad 3-100 simvol olmalıdır");
        }
    }
}
