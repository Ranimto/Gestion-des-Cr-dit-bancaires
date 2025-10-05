using Application.Users.Commands;
using Application.Users.Queries;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Users.Commands.CreateUser;
using Application.Users.Commands.DeleteUser;
using Application.Users.Commands.UpdateUser;
using Application.Users.Queries.listerUsers;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UtilisateurController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IIdentityService _identityService;

        public UtilisateurController(IMediator mediator, IIdentityService identityService)
        {
            _mediator = mediator;
            _identityService = identityService;
        }

        /// <summary>
        /// Vérifie si un utilisateur est dans un rôle donné
        /// </summary>
        [HttpGet("{userId}/role/{role}")]
        public async Task<IActionResult> IsInRole(string userId, string role)
        {
            var isInRole = await _identityService.IsInRoleAsync(userId, role);
            return Ok(isInRole);
        }

        /// <summary>
        /// Crée un nouvel utilisateur (via MediatR)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        /// <summary>
        /// Met à jour un utilisateur existant
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserCommand command)
        {
            if (id != command.Id)
                return BadRequest("Id mismatch");

            await _mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Supprime un utilisateur
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteUserCommand(id));
            return NoContent();
        }

        /// <summary>
        /// Récupère tous les utilisateurs
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var utilisateurs = await _mediator.Send(new GetAllUsersQuery());
            return Ok(utilisateurs);
        }
    }
}
