using Application.Interfaces;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Banques.Commands.DeleteBanque
{
    public record DeleteBanqueCommand(int Id):IRequest<bool>;
    public class DeleteBanqueHandler : IRequestHandler<DeleteBanqueCommand, bool>
    {
        public readonly IApplicationDbContext _context;

        public DeleteBanqueHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Handle
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<bool> Handle(DeleteBanqueCommand request, CancellationToken cancellationToken)
        {
            Banque banque=await _context.Banques.FindAsync( new object[] { request.Id }, cancellationToken);
            if (banque == null) return false;

           _context.Banques.Remove(banque);
           await _context.SaveChangesAsync(cancellationToken);

           return true;
        }
    }
}
