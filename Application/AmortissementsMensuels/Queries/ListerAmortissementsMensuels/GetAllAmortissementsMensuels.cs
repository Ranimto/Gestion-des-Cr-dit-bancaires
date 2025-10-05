using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.AmortissementsMensuels.Queries.ListerAmortissementsMensuels
{
    public record GetAllAmortissementsMensuelsQuery():IRequest<List<AmortissementMensuel>>;
    public class GetAllAmortissementsMensuelsHandler : IRequestHandler<GetAllAmortissementsMensuelsQuery, List<AmortissementMensuel>>
    {
        public readonly IApplicationDbContext _context;

        public GetAllAmortissementsMensuelsHandler(IApplicationDbContext context)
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
        public async Task<List<AmortissementMensuel>> Handle(GetAllAmortissementsMensuelsQuery request, CancellationToken cancellationToken)
        {
         return await _context.AmortissementMensuels.ToListAsync();
        }
    }
}
