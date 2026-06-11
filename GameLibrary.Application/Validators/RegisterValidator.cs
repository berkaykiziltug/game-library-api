using FluentValidation;
using GameLibrary.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Application.Validators
{
    public class RegisterValidator :AbstractValidator<RegisterDto>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Username cannot be null or empty")
                .MinimumLength(3).WithMessage("Username must be at least 3 characters long");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email cannot be null or empty")
                .EmailAddress().WithMessage("Enter a valid email address");


            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password cannot be null or empty")
                .MinimumLength(6).WithMessage("Password must be minimum 6 characters long");

        }
    }
}
