using Azure.Core;
using Domain.Entities;
using Infrastructure.Identity;
using Infrastructure.Persistance;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionCreditsBancaires.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<UtilisateurIdentity> _userManager;
        private readonly RoleManager<UtilisateurIdentity> _roleManager;
        private readonly SignInManager<UtilisateurIdentity> _signInManager;
        private readonly JwtService _jwtService;
        public DbContextApplication _context { get; set; }

        public AuthController(UserManager<UtilisateurIdentity> userManager,
                              SignInManager<UtilisateurIdentity> signInManager,
                              JwtService jwtService,
                              DbContextApplication context,
                              RoleManager<UtilisateurIdentity> roleManager)

        {  _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
            _context = context;
            _roleManager = roleManager;
        }   
        /// <summary>
        /// Register
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register(string nom, string email, string password, string adresse, int banqueId)
        {
            var banqueExists = await _context.Banques.AnyAsync(b => b.Id == banqueId);
            if (!banqueExists)
            {
                return BadRequest($"La banque avec Id {banqueId} n'existe pas.");
            }
            var user = new UtilisateurIdentity { UserName = email, Email = email };
            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            //  Créer ton utilisateur métier (Domain)
            var utilisateur = new Utilisateur
            {
                Nom = nom,
                Email = email,
                Adresse = adresse,
                Role = "Client", // ou "Conseiller"
                BanqueId = banqueId,
                IdentityUserId = user.Id // clé étrangère vers AspNetUsers
            };

            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();

            // Générer AccessToken
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwtService.GenerateToken(user, roles);

            // Générer RefreshToken
            var refreshToken = await _jwtService.GenerateRefreshTokenAsync(utilisateur);

            return Ok(new { accessToken, refreshToken });

        }
        /// <summary>
        /// Login
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return Unauthorized();

            var result = await _signInManager.CheckPasswordSignInAsync(user, password, false);
            if (!result.Succeeded) return Unauthorized();

            var utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.IdentityUserId == user.Id);
            if (utilisateur == null) return Unauthorized("Utilisateur non trouvé");

            // Révoquer anciens RefreshTokens pour éviter les réutilisations.
            var oldTokens = _context.RefreshTokens
                .Where(rt => rt.UtilisateurId == utilisateur.Id && !rt.IsRevoked)
                .ToList();
            oldTokens.ForEach(t => t.IsRevoked = true);
            await _context.SaveChangesAsync();

            // Générer AccessToken
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwtService.GenerateToken(user, roles);

            // Générer RefreshToken
            var refreshToken = await _jwtService.GenerateRefreshTokenAsync(utilisateur);

            return Ok(new { accessToken, refreshToken });
        }

        /// <summary>
        /// Refresh
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] string refreshToken)
        {
            var existingToken = await _context.RefreshTokens
                .Include(rt => rt.Utilisateur)
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (existingToken == null || existingToken.IsRevoked || existingToken.ExpiryDate < DateTime.UtcNow)
                return Unauthorized("Invalid or expired refresh token");

            var utilisateur = existingToken.Utilisateur;
            var user = await _userManager.FindByIdAsync(utilisateur.IdentityUserId);
            var roles = await _userManager.GetRolesAsync(user);

            var newAccessToken = _jwtService.GenerateToken(user, roles);
            var newRefreshToken = await _jwtService.GenerateRefreshTokenAsync(utilisateur);

            existingToken.IsRevoked = true; // révoquer l'ancien
            await _context.SaveChangesAsync();

            return Ok(new { accessToken = newAccessToken, refreshToken = newRefreshToken });
        }
        /// <summary>
        /// Change le rôle d’un utilisateur (ex: Client → Conseiller)
        /// </summary>
        [HttpPost("change-role")]
        public async Task<IActionResult> ChangeUserRole(string userId, string newRole)
        {
            // Vérifie si l’utilisateur existe
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("Utilisateur introuvable.");

            // Vérifie si le rôle existe
            if (!await _roleManager.RoleExistsAsync(newRole))
                return BadRequest("Ce rôle n’existe pas.");

            // Récupère les rôles actuels
            var currentRoles = await _userManager.GetRolesAsync(user);

            // Supprime les anciens rôles
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            // Ajoute le nouveau rôle
            var result = await _userManager.AddToRoleAsync(user, newRole);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok($"Le rôle de l’utilisateur {user.Email} a été changé en {newRole}");
        }

    }

}
