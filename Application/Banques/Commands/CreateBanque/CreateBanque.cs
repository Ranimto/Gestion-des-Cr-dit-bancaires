using Application.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Banques.Commands.CreateBanque
{
    /// <summary>
    /// CreateBanqueCommand
    /// </summary>
    /// <param name="Nom"></param>
    /// <param name="Adresse"></param>
    public record CreateBanqueCommand(string Nom, string Adresse) : IRequest<int>
    {
    }
    /// <summary>
    /// CreateBanqueHandler
    /// </summary>
    public class CreateBanqueHandler : IRequestHandler<CreateBanqueCommand, int>
    {
        public readonly IApplicationDbContext _context;

        public CreateBanqueHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(CreateBanqueCommand request, CancellationToken cancellationToken)
        {
            Banque banque = new Banque
            {
                Adresse = request.Adresse,
                Nom = request.Nom,

            };
            _context.Banques.Add(banque);
            await _context.SaveChangesAsync(cancellationToken);

            return banque.Id;
        }
    }
}
