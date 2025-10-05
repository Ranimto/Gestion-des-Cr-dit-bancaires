using Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.Commands.DeleteUser
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Id"></param>
    public record DeleteUserCommand(int Id) : IRequest<bool>;
    /// <summary>
    /// 
    /// </summary>
    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public DeleteUserHandler(IApplicationDbContext context) => _context = context;

        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.Utilisateurs.FindAsync(new object[] { request.Id }, cancellationToken);
            if (user == null) return false;

            _context.Utilisateurs.Remove(user);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }

}
