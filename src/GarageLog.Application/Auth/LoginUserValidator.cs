using FluentValidation;
using GarageLog.Application.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageLog.Application.Auth
{
    public class LoginUserCommandValidator : AbstractValidator<LoginRequest>
    {
        public LoginUserCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.");
        }
    }
}
