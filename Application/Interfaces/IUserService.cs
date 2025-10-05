using Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IUserService
    {
        Task<UtilisateurDto> GetUserByIdAsync(string userId);
        Task<bool> IsInRoleAsync(string userId, string role);
    }
}
