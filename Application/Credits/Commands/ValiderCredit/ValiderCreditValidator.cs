using FluentValidation;

namespace Application.Credits.Commands
{
    /// <summary>
    /// Validation pour la commande ValiderCreditCommand
    /// </summary>
    public class ValiderCreditValidator : AbstractValidator<ValiderCreditCommand>
    {
        /// <summary>
        /// ValiderCreditValidator
        /// </summary>
        public ValiderCreditValidator()
        {
           
            RuleFor(x => x.CreditId)
                .GreaterThan(0).WithMessage("L'identifiant du crédit doit être supérieur à 0.");

         
            RuleFor(x => x.Reponse)
                .NotNull().WithMessage("La réponse doit être fournie (acceptation ou refus).");
        }
    }
}
