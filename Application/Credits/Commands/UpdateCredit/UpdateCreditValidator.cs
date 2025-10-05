using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Credits.Commands.CreateCredit
{
    /// <summary>
    /// CreateCreditCommandValidator
    /// </summary>
    public class UpdateCreditCommandValidator : AbstractValidator<DemandeCreditCommand>
    {
        public UpdateCreditCommandValidator()
        {
            RuleFor(x => x.Montant)
                .GreaterThan(0).WithMessage("Le montant doit être supérieur à 0");

            RuleFor(x => x.ClientId)
                .NotEmpty().WithMessage("Un client doit être spécifié");
        }

    }
}
