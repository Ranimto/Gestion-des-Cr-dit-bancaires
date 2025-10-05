using Application.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.AmortissementsMensuels.Commands.CreateAmortissementMensuel
{
    /// <summary>
    ///Request avec la valeur de retour est un entier  
    /// </summary>
    /// <param name="Montant"></param>
    /// <param name="ClientId"></param>
    public record CreateAmortissementMensuelCommand(decimal CapitalRembourse, decimal CapitalRestant, decimal Interet, decimal Mensualite, DateTime DateEcheance) : IRequest<int>;

    /// <summary> : traite la requete
    ///Request Handler 
    /// </summary>
    public class CreateAmortissementMensuelHandler : IRequestHandler<CreateAmortissementMensuelCommand, int>
    {
        private readonly IApplicationDbContext _context;

        public CreateAmortissementMensuelHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateAmortissementMensuelCommand request, CancellationToken cancellationToken)
        {
            AmortissementMensuel amortissementMensuel = new AmortissementMensuel
            {
                CapitalRembourse = request.CapitalRembourse,
                CapitalRestant = request.CapitalRestant,
                Interet = request.Interet,
                Mensualite = request.Mensualite,
                DateEcheance = request.DateEcheance,

            };

            _context.AmortissementMensuels.Add(amortissementMensuel);
            await _context.SaveChangesAsync(cancellationToken);

            return amortissementMensuel.Id; // Retourne l’ID créé
        }
    }

}
