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
    public class CreateCreditCommandValidator : AbstractValidator<DemandeCreditCommand>
    {
        public CreateCreditCommandValidator()
        {
            RuleFor(x => x.Montant)
                .GreaterThan(100).WithMessage("Le montant doit être supérieur à 100");

            RuleFor(x => x.ClientId)
                .NotEmpty().WithMessage("Un client doit être spécifié");

            RuleFor(x => x.DureeMois).GreaterThan(120).WithMessage("La durée doit être supérieur à 120 mois");
        }

    }
}

