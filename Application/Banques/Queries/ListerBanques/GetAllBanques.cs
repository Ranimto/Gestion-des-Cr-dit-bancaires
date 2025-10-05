using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Banques.Queries.ListerBanques
{
    public record GetAllBanquesQuery():IRequest<List<Banque>>;
    public  class GetAllBanquesHandler : IRequestHandler<GetAllBanquesQuery, List<Banque>>
    {
        public readonly IApplicationDbContext _context;
        public GetAllBanquesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

      
        public async Task<List<Banque>> Handle(GetAllBanquesQuery request, CancellationToken cancellationToken)
        {
          return await _context.Banques.ToListAsync();
        }
    }
}
