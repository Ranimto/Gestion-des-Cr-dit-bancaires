using Domain.Entities;
using Infrastructure.Persistance;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Identity
{
    public class JwtService
    {
        private readonly IConfiguration _config;
        private readonly DbContextApplication _context;

        public JwtService(IConfiguration config, DbContextApplication context)
        {
            _config = config;
            _context = context;
        }

        /// <summary>
        /// GenerateToken
        /// </summary>
        /// <param name="user"></param>
        /// <param name="roles"></param>
        /// <returns></returns>
        public string GenerateToken(UtilisateurIdentity  user, IList<string> roles)
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.NameIdentifier, user.Id)
        };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

           var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(20), //  durée courte
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

       /// <summary>
       ///  Générer un refresh token
       /// </summary>
       /// <param name="utilisateur"></param>
       /// <returns></returns>
        public async Task<string> GenerateRefreshTokenAsync(Utilisateur utilisateur)
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            var refreshToken = new RefreshToken
            {
                Token = Convert.ToBase64String(randomBytes),
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                UtilisateurId = utilisateur.Id
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return refreshToken.Token;
        }

        /// <summary>
        ///  Valider un refresh token 
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        public async Task<RefreshToken?> ValidateRefreshTokenAsync(string refreshToken)
        {
            return await _context.RefreshTokens
                .Include(r => r.Utilisateur)
                .FirstOrDefaultAsync(r => r.Token == refreshToken &&
                                          r.ExpiryDate > DateTime.UtcNow &&
                                          !r.IsRevoked);
        }

    }
}

