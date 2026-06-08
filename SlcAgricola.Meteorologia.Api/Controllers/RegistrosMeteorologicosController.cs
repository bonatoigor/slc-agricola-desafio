using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SlcAgricola.Meteorologia.Application;
using FluentValidation;

namespace SlcAgricola.Meteorologia.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize] // Endpoint protegido: requer token JWT válido com escopo 'weather.read' via OAuth 2.0.
public class RegistrosMeteorologicosController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<RegistrosMeteorologicosController> _logger;

    public RegistrosMeteorologicosController(IMediator mediator, ILogger<RegistrosMeteorologicosController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([FromQuery] GetRegistrosMeteorologicosQuery query)
    {
        try
        {
            _logger.LogInformation("Buscando registros para Fazenda {FazendaId}, Lavoura {LavouraId}", query.FazendaId, query.LavouraId);

            var stream = await _mediator.Send(query);

            return Ok(stream);
        }
        catch (ValidationException ex)
        {
            var erros = ex.Errors.Select(e => e.ErrorMessage);
            return BadRequest(new { mensagem = "Dados de busca inválidos", erros });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro interno catastrófico.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { mensagem = "Erro interno no servidor." });
        }
    }
}