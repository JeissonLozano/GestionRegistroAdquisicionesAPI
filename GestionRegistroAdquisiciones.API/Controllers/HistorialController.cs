using GestionRegistroAdquisiciones.Aplicacion.Historial.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace GestionRegistroAdquisiciones.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
[SwaggerTag("Consultas del historial de cambios y auditoría de adquisiciones")]
public class HistorialController(IMediator mediator) : ControllerBase
{
    [HttpGet("{adquisicionId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [SwaggerOperation(
        Summary = "Obtener historial de adquisición",
        Description = "Retorna el historial completo de todos los cambios realizados en una adquisición específica"
    )]
    [SwaggerResponse(200, "Historial obtenido exitosamente")]
    [SwaggerResponse(400, "ID de adquisición inválido")]
    public async Task<IActionResult> ObtenerHistorialPorAdquisicion([Range(1, int.MaxValue)] int adquisicionId)
    {
        var historial = await mediator.Send(new ObtenerHistorialPorAdquisicionQuery(adquisicionId));
        return Ok(historial);
    }
}
