using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Credits.Commands.CreateCredit
{
    /// <summary>
    ///Request avec la valeur de retour est un entier  
    /// </summary>
    /// <param name="Montant"></param>
    /// <param name="ClientId"></param>
    public record DemandeCreditCommand(decimal Montant, int ClientId,int DureeMois, decimal TauxInteret) : IRequest<int>;

    /// <summary> : traite la requete
    ///Request Handler 
    /// </summary>
    public class DemandeCredit : IRequestHandler<DemandeCreditCommand, int>
    {
        private readonly IApplicationDbContext _context;

        public DemandeCredit(IApplicationDbContext context)
        {
            _context = context;
        }
        /// <summary>
        /// DemandeCreditCommandHandler
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> Handle(DemandeCreditCommand request, CancellationToken cancellationToken)

        {
            // Vérifier si l’utilisateur existe
            var utilisateur = await _context.Utilisateurs
                .Include(u => u.Banque)
                .FirstOrDefaultAsync(u => u.Id == request.ClientId);

            if (utilisateur == null)
                throw new Exception("Utilisateur introuvable.");

            else if (utilisateur.BanqueId == null)
            {
                throw new Exception("Utilisateur n’est rattaché à aucune banque.");
            }
            else 
            {
                // Calcul de la mensualité (simplifiée)
                decimal mensualite = (request.Montant * (1 + (request.TauxInteret / 100))) / request.DureeMois;

                // Créer l’entité DemandeCredit
                Credit DemandeCredit = new Credit
                {
                    ClientId = utilisateur.Id,
                    BanqueId = utilisateur.BanqueId,
                    Montant = request.Montant,
                    DureeMois = request.DureeMois,
                    TauxInteretAnnuel = request.TauxInteret,
                    Mensualite = mensualite,
                    Etat = EtatsCredit.EnCours, // au début, le conseiller doit valider
                    DateDemande = DateTime.UtcNow
                };

                _context.Credits.Add(DemandeCredit);
                await _context.SaveChangesAsync(cancellationToken);

                return DemandeCredit.Id;

            } 

           
        }
    }

}
