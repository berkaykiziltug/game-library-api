using FluentValidation;
using GameLibrary.Application.Dtos.PlatformDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Application.Validators
{
    public class CreatePlatformValidator : AbstractValidator<CreatePlatformDto>
    {
        public CreatePlatformValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Platform name cannot be null")
                .MinimumLength(2).WithMessage("Platform name must be at least 2 characters long")
                .MaximumLength(50).WithMessage("Platform name cannot exceed 50 characters");
        }
    }
}
