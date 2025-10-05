using Application.AmortissementsMensuels.Commands.UpdateAmortissementMensuel;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.AmortissementsMensuels.Commands.DeleteAmortissementMensuel
{
    public record DeleteAmortissementMensuelCommand(int Id) : IRequest<bool>;
    public class DeleteAmortissementMensuelHandler : IRequestHandler<DeleteAmortissementMensuelCommand, bool>
    {
        public readonly IApplicationDbContext _context;

        /// <summary>
        /// Handle
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<bool> Handle(DeleteAmortissementMensuelCommand request, CancellationToken cancellationToken)
        {
            AmortissementMensuel amortissement = await _context.AmortissementMensuels.FindAsync(new object[] { request.Id }, cancellationToken);
            if (amortissement == null) return false;

            _context.AmortissementMensuels.Remove(amortissement);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}