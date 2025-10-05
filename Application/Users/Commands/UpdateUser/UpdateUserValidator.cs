using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Users.Commands.CreateUser;
using FluentValidation;

namespace Application.Users.Commands.UpdateUser
{
    /// <summary>
    /// CreateCreditCommandValidator
    /// </summary>
    public class UpdateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.BanqueId)
                .GreaterThan(0).WithMessage("Un utilisateur doit avoir un compte bancaire spécifié");

            RuleFor(x => x.Adresse)
                .NotEmpty().WithMessage("Un client doit avoir une adresse spécifique");
        }

    }
}
