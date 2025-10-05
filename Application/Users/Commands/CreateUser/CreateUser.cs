using Application.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Users.Commands.CreateUser
{
    /// <summary>
    ///Request avec la valeur de retour est un entier  
    /// </summary>
    /// <param name="Montant"></param>
    /// <param name="ClientId"></param>
    public record CreateUserCommand(string Nom, string Email, string MotDePasse, string Role, int BanqueId, string Adresse) : IRequest<int>
    {

    }

    /// <summary> : traite la requete
    ///Request Handler 
    /// </summary>
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, int>
    {
        private readonly IApplicationDbContext _context;

        public CreateUserHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            Utilisateur user = new Utilisateur
            {
                Nom = request.Nom,
                Adresse = request.Adresse,
                Email = request.Email,
                MotDePasse = request.MotDePasse,
                Role = request.Role,
                BanqueId = request.BanqueId
            };

            _context.Utilisateurs.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            return user.Id; // Retourne l’ID créé
        }
    }

}
