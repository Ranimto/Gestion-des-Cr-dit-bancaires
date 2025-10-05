using Application.Interfaces;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.AmortissementsMensuels.Commands.UpdateAmortissementMensuel
{
    public record UpdateAmortissementMensuelCommand(int Id,decimal CapitalRembourse, decimal CapitalRestant, decimal Interet, decimal Mensualite, DateTime DateEcheance) : IRequest<bool>;
    public class UpdateAmortissementMensuelHandler : IRequestHandler<UpdateAmortissementMensuelCommand, bool>
    {
        public readonly IApplicationDbContext _context;

        /// <summary>
        /// Handle
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<bool> Handle(UpdateAmortissementMensuelCommand request, CancellationToken cancellationToken)
        {
            AmortissementMensuel amortissement = await _context.AmortissementMensuels.FindAsync(new object[] { request.Id }, cancellationToken);
            if (amortissement == null) return false;
            else
            {
                amortissement.Interet = request.Interet;
                amortissement.CapitalRestant = request.CapitalRestant;
                amortissement.Mensualite = request.Mensualite;
                amortissement.DateEcheance = request.DateEcheance;
                amortissement.CapitalRembourse = request.Mensualite;
                await _context.SaveChangesAsync(cancellationToken);

                return true;
            }
           
        }
    }
}
