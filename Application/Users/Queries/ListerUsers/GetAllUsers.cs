using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.Queries.listerUsers
{
    /// <summary>
    /// GetAllCreditsQuery
    /// </summary>
    public record GetAllUsersQuery() : IRequest<List<Utilisateur>>;

    /// <summary>
    /// GetAllCreditsHandler
    /// </summary>
    public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, List<Utilisateur>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllUsersHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<Utilisateur>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            return await _context.Utilisateurs.ToListAsync(cancellationToken);
        }
    }

}
