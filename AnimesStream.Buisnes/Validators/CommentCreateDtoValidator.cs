using AnimeStream.Buisnes.DTOs.CommentDtos;
using FluentValidation;

namespace AnimeStream.Buisnes.Validators
{
    public class CommentCreateDtoValidator : AbstractValidator<CommentCreateDto>
    {
        public CommentCreateDtoValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Şərh boş ola bilməz")
                .MaximumLength(1000).WithMessage("Şərh ən çox 1000 simvol ola bilər");

            RuleFor(x => x.VideoSecond)
                .InclusiveBetween(0, 86400).WithMessage("Video vaxtı düzgün deyil");
        }
    }
}
