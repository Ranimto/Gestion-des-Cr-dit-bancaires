using Application.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Users.Commands.UpdateUser
{
    /// <summary>
    ///Request avec la valeur de retour est un entier  
    /// </summary>
    /// <param name="Montant"></param>
    /// <param name="ClientId"></param>
    public record UpdateUserCommand(int Id,string Nom, string Email, string MotDePasse, string Role, int BanqueId, string Adresse) : IRequest<bool>;

    /// <summary> : traite la requete
    ///Request Handler 
    /// </summary>
    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public UpdateUserHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.Utilisateurs.FindAsync(new object[] { request.Id }, cancellationToken);
            if (user == null) return false;

            user.Nom = request.Nom;
            user.Adresse = request.Adresse;
            user.Role = request.Role;
            user.Email = request.Email;
            user.MotDePasse = request.MotDePasse;


            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }

}
