using System.Threading.Tasks;

namespace Application.Common.Interfaces
{
    public interface IIdentityService
    {
        /// <summary>
        /// Crée un nouvel utilisateur avec un mot de passe et un rôle, et retourne son Id.
        /// </summary>
        Task<string> CreateUserAsync(string email, string password, string role);

        /// <summary>
        /// Vérifie si l’utilisateur est dans le rôle spécifié.
        /// </summary>
        Task<bool> IsInRoleAsync(string userId, string role);

        /// <summary>
        /// Supprime un utilisateur.
        /// </summary>
        Task DeleteUserAsync(string userId);

        /// <summary>
        /// Récupère le nom (email) de l’utilisateur.
        /// </summary>
        Task<string> GetUserNameAsync(string userId);
    }
}
