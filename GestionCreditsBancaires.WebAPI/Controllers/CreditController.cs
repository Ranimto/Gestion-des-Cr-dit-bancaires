using Application.Credits.Commands.CreateCredit;
using Application.Credits.Commands.UpdateCredit;
using Application.Credits.Commands.DeleteCredit;
using Application.Credits.Queries.ListerCredits;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Application.Credits.Commands;


namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CreditController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// CreditController constructor
    /// </summary>
    /// <param name="mediator"></param>
    public CreditController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Command = ce que le client envoie (l’intention).
    /// _mediator.Send() prend comme argument la commande/Query adequate
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DemandeCreditCommand command)
    {
        //mediator.Send(command) = appelle automatiquement le bon Handler.
        //récupère l’ID du crédit créé.
        int id = await _mediator.Send(command);
        return Ok(id);
    }

  
    /// <summary>
    /// Update
    /// </summary>
    /// <param name="id"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCreditCommand command)
    {
        if (id != command.CreditId)
            return BadRequest("Id mismatch");

        //mediator.Send(command) = appelle automatiquement le bon Handler.
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Delete
    /// On crée nous-mêmes un DeleteCreditCommand(id) et on l’envoie au MediatR.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteCreditCommand(id));
        return NoContent();
    }

    [HttpPost("{id}/decision")]
    [Authorize(Roles = "Conseiller,BackOffice")]
    public async Task<IActionResult> DecideLoan(int id, [FromBody] ValiderCreditCommand request)
    {
        ValiderCreditCommand command = new ValiderCreditCommand(
            CreditId: id,
            Reponse: request.Reponse,
            ConseillerId: request.ConseillerId,
            Commentaire: request.Commentaire
        );

        var result = await _mediator.Send(command);

        return Ok(new { Success = result });
    }
    [HttpPost]
    public async Task<IActionResult> DemandeCredit( [FromBody] DemandeCreditCommand command)
    {
        if (command == null)
            throw new Exception("La commade de valisation est null");
        else
        {
            int id = await _mediator.Send(command);
            return Ok(id);
        }
        
    }
    /// <summary>
    ///  Get All
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<Credit> credits = await _mediator.Send(new GetAllCreditsQuery());
        return Ok(credits);
    }
}
