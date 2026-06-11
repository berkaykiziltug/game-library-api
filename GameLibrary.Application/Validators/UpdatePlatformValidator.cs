using FluentValidation;
using GameLibrary.Application.Dtos.PlatformDtos;

namespace GameLibrary.Application.Validators
{
    public class UpdatePlatformValidator :AbstractValidator<UpdatePlatformDto>
    {
        public UpdatePlatformValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Platform Id cannot be null");


            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Platform name cannot be null")
                .MinimumLength(2).WithMessage("Platform name must be at least 2 characters long")
                .MaximumLength(50).WithMessage("Platform name must be maximum 50 characters long");

        }
    }
}
