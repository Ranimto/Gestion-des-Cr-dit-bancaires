using Application.Banques.Commands.CreateBanque;
using Application.Banques.Commands.DeleteBanque;
using Application.Banques.Commands.UpdateBanque;
using Application.Banques.Queries.ListerBanques;
using Application.Users.Queries.listerUsers;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionCreditsBancaires.WebAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class BanqueController : ControllerBase
    {
        public readonly IMediator _mediator;

        public BanqueController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBanqueCommand command)
        {
            //mediator.Send(command) = appelle automatiquement le bon Handler.
            //récupère l’ID du crédit créé.
            var id = await _mediator.Send(command);
            return Ok(id);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromBody] UpdateBanqueCommand command)
        {
            //mediator.Send(command) = appelle automatiquement le bon Handler. dispatcher la commande
            //récupère l’ID du crédit créé.
            var id = await _mediator.Send(command);
            return Ok(id);
        }
        /// <summary>
        /// Delete
        /// On crée nous-mêmes un DeleteCreditCommand(id) et on l’envoie au MediatR.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteBanqueCommand(id));
            return NoContent();
        }
        /// <summary>
        ///  Get All
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<Banque> Banques = await _mediator.Send(new GetAllBanquesQuery());
            return Ok(Banques);
        }
    }
}
