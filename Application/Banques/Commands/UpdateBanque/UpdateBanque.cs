using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Banques.Commands.UpdateBanque
{
    public record UpdateBanqueCommand(int Id,string Nom, string Adresse) :IRequest<bool>;
    public class UpdateBanqueHandler : IRequestHandler<UpdateBanqueCommand, bool>
    {
        public readonly IApplicationDbContext _context;

        public UpdateBanqueHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Handle
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> Handle(UpdateBanqueCommand request, CancellationToken cancellationToken)
        {
            Banque banque= await _context.Banques.FindAsync(new object[] { request.Id }, cancellationToken); 

            if (banque == null) return false;
            banque.Adresse = request.Adresse;
            banque.Nom = request.Nom;

           await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
