using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.Commands.CreateUser
{
    /// <summary>
    /// CreateUserCommandValidator
    /// </summary>
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.BanqueId)
                .GreaterThan(0).WithMessage("Un utilisateur doit avoir un compte bancaire spécifié");

            RuleFor(x => x.Adresse)
                .NotEmpty().WithMessage("Un client doit avoir une adresse spécifique");
        }

    }
}
