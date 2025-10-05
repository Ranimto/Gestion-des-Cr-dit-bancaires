using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Credits.Queries.ListerCredits
{
    /// <summary>
    /// GetAllCreditsQuery
    /// </summary>
    public record GetAllCreditsQuery() : IRequest<List<Credit>>;

    /// <summary>
    /// GetAllCreditsHandler
    /// </summary>
    public class GetAllCreditsHandler : IRequestHandler<GetAllCreditsQuery, List<Credit>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllCreditsHandler(IApplicationDbContext context) 
        {
            _context = context;
        }

        public async Task<List<Credit>> Handle(GetAllCreditsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Credits.ToListAsync(cancellationToken);
        }
    }

}
