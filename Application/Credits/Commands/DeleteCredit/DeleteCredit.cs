using Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Credits.Commands.DeleteCredit
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Id"></param>
    public record DeleteCreditCommand(int Id) : IRequest<bool>;
    /// <summary>
    /// 
    /// </summary>
    public class DeleteCreditHandler : IRequestHandler<DeleteCreditCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public DeleteCreditHandler(IApplicationDbContext context) => _context = context;

        public async Task<bool> Handle(DeleteCreditCommand request, CancellationToken cancellationToken)
        {
            var credit = await _context.Credits.FindAsync(new object[] { request.Id }, cancellationToken);
            if (credit == null) return false;

            _context.Credits.Remove(credit);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }

}
