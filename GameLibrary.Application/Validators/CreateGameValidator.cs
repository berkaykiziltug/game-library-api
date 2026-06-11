using FluentValidation;
using GameLibrary.Application.Dtos.GameDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Application.Validators
{
    public class CreateGameValidator : AbstractValidator<CreateGameDto>
    {
        public CreateGameValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Game name cannot be empty")
                .MinimumLength(2).WithMessage("Game name must be atleast 2 characters long");


            RuleFor(x => x.Genre)
                .NotEmpty().WithMessage("Genre cannot be empty");
                
        }
    }
}
