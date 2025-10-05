using Application.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Credits.Commands.UpdateCredit
{
    /// <summary>
    ///Request avec la valeur de retour est un entier  
    /// </summary>
    /// <param name="Montant"></param>
    /// <param name="ClientId"></param>
    public record UpdateCreditCommand(int CreditId, decimal Montant) : IRequest<bool>;

    /// <summary> : traite la requete
    ///Request Handler 
    /// </summary>
    public class UpdateCreditHandler : IRequestHandler<UpdateCreditCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public UpdateCreditHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateCreditCommand request, CancellationToken cancellationToken)
        {
            Credit credit = await _context.Credits.FindAsync(new object[] { request.CreditId }, cancellationToken);
            if (credit == null) return false;

            credit.Montant = request.Montant;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }

}
