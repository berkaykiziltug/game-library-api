using FluentValidation;
using GameLibrary.Application.Dtos.GameDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Application.Validators
{
    public class UpdateGameValidator : AbstractValidator<UpdateGameDto>
    {
        public UpdateGameValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title cannot be empty")
                .MinimumLength(2).WithMessage("Title must be atleast 2 characters long");


            RuleFor(x => x.Genre)
                .NotEmpty().WithMessage("Genre cannot be empty");
        }
    }
}
