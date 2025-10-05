using Application.AmortissementsMensuels.Commands.CreateAmortissementMensuel;
using Application.AmortissementsMensuels.Commands.DeleteAmortissementMensuel;
using Application.AmortissementsMensuels.Commands.UpdateAmortissementMensuel;
using Application.AmortissementsMensuels.Queries.ListerAmortissementsMensuels;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GestionCreditsBancaires.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AmortissementMensuelController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// CreditController constructor
    /// </summary>
    /// <param name="mediator"></param>
    public AmortissementMensuelController(IMediator mediator)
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
    public async Task<IActionResult> Create([FromBody] CreateAmortissementMensuelCommand command)
    {
        //mediator.Send(command) = appelle automatiquement le bon Handler.
        //récupère l’ID du crédit créé.
        var id = await _mediator.Send(command);
        return Ok(id);
    }


    /// <summary>
    /// Update
    /// </summary>
    /// <param name="id"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAmortissementMensuelCommand command)
    {
        if (id != command.Id)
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
        await _mediator.Send(new DeleteAmortissementMensuelCommand(id));
        return NoContent();
    }

  
    /// <summary>
    ///  Get All
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<AmortissementMensuel> amortissementMensuels = await _mediator.Send(new GetAllAmortissementsMensuelsQuery());
        return Ok(amortissementMensuels);
    }
}
}
