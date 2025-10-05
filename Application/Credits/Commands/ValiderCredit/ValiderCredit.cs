using Application.Common.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Credits.Commands
{
    /// <summary>
    /// Command pour valider ou refuser un crédit
    /// </summary>
    public record ValiderCreditCommand(int CreditId,bool Reponse,int ConseillerId, string Commentaire) : IRequest<bool>;

    public class ValiderCreditHandler : IRequestHandler<ValiderCreditCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public ValiderCreditHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(ValiderCreditCommand request, CancellationToken cancellationToken)
        {
            // Récupérer le crédit
            var credit = await _context.Credits
                .FirstOrDefaultAsync(c => c.Id == request.CreditId, cancellationToken);

            if (credit == null)

                throw new NotFoundException(nameof(Credit), request.CreditId);

            else if (!credit.Etat.Equals(EtatsCredit.EnCours))
            {
                throw new CreditAlreadyProcessedException(credit.Id);
            }
            else if (credit.Score < 600 && request.Reponse)
            {
                throw new Exception("Score insuffisant pour approbation.");
            }
            else
            {
                if (request.Reponse)
                {
                    credit.Etat = EtatsCredit.Acceptée;
                    credit.ConseillerId = request.ConseillerId;
                    credit.Commentaire = request.Commentaire;
                    credit.ReponseDate = DateTime.UtcNow;

                    // Générer le plan d’amortissement
                    credit.Amortissements = GenerateSchedule(credit);

                }
                else
                {
                    credit.Etat = EtatsCredit.Refusée;
                    credit.ConseillerId = request.ConseillerId;
                    credit.Commentaire = request.Commentaire;
                    credit.ReponseDate = DateTime.UtcNow;
                }

            }
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        /// <summary>
        /// La liste des mensualités que l’emprunteur devra payer chaque mois.
        /// </summary>
        /// <param name="credit"></param>
        /// <returns></returns>
        private List<AmortissementMensuel> GenerateSchedule(Credit credit)
        {
            // Génératon des mensualités du crédit
            var schedule = new List<AmortissementMensuel>();

            // PMT: formule d’annuité en finance
            decimal tauxMensuel = credit.TauxInteretAnnuel / 12;
            decimal MontantParMois = (credit.Montant * tauxMensuel) / (1 - (decimal)Math.Pow(1 + (double)tauxMensuel, -credit.DureeMois)); ;
            
            for (int mois = 1; mois <= credit.DureeMois; mois++)
            {
                schedule.Add(new AmortissementMensuel
                {
                    CreditId = credit.Id,
                    DateEcheance = credit.DateValidation.AddMonths(mois),
                    Mensualite = MontantParMois,
                   
                });
            }
            return schedule;
        }
    }
    }

