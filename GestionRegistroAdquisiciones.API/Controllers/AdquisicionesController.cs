using GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Commands;
using GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace GestionRegistroAdquisiciones.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
[SwaggerTag("Operaciones CRUD para la gestión de adquisiciones en el sistema")]
public class AdquisicionesController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [SwaggerOperation(
        Summary = "Crear nueva adquisición",
        Description = "Crea una nueva adquisición en el sistema con validaciones de negocio"
    )]
    [SwaggerResponse(201, "Adquisición creada exitosamente", typeof(CrearAdquisicionCommand))]
    [SwaggerResponse(400, "Datos de entrada inválidos")]
    public async Task<IActionResult> CrearAdquisicion([FromBody] CrearAdquisicionCommand command)
    {
        var id = await mediator.Send(command);
        return CreatedAtAction(nameof(ObtenerAdquisicionPorId), new { id }, command);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [SwaggerOperation(
        Summary = "Obtener todas las adquisiciones",
        Description = "Retorna la lista completa de todas las adquisiciones activas en el sistema"
    )]
    [SwaggerResponse(200, "Lista de adquisiciones obtenida exitosamente")]
    public async Task<IActionResult> ObtenerAdquisiciones()
    {
        var adquisiciones = await mediator.Send(new ObtenerAdquisicionesQuery());
        return Ok(adquisiciones);
    }

    [HttpGet("filtrar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [SwaggerOperation(
        Summary = "Filtrar adquisiciones",
        Description = "Retorna adquisiciones filtradas por diferentes criterios"
    )]
    [SwaggerResponse(200, "Lista de adquisiciones filtradas obtenida exitosamente")]
    public async Task<IActionResult> FiltrarAdquisiciones(
        [FromQuery] string? unidadAdministrativa = null,
        [FromQuery] string? tipoBienServicio = null,
        [FromQuery] decimal? presupuestoMin = null,
        [FromQuery] decimal? presupuestoMax = null,
        [FromQuery] DateTime? fechaDesde = null,
        [FromQuery] DateTime? fechaHasta = null,
        [FromQuery] string? proveedor = null,
        [FromQuery] bool? activo = null)
    {
        var query = new FiltrarAdquisicionesQuery(
            unidadAdministrativa,
            tipoBienServicio,
            presupuestoMin,
            presupuestoMax,
            fechaDesde,
            fechaHasta,
            proveedor,
            activo
        );
        
        var adquisiciones = await mediator.Send(query);
        return Ok(adquisiciones);
    }

    [HttpGet("estadisticas")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [SwaggerOperation(
        Summary = "Obtener estadísticas de adquisiciones",
        Description = "Retorna estadísticas generales de las adquisiciones en el sistema"
    )]
    [SwaggerResponse(200, "Estadísticas obtenidas exitosamente")]
    public async Task<IActionResult> ObtenerEstadisticas()
    {
        var estadisticas = await mediator.Send(new ObtenerEstadisticasQuery());
        return Ok(estadisticas);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SwaggerOperation(
        Summary = "Obtener adquisición por ID",
        Description = "Busca y retorna una adquisición específica por su identificador único"
    )]
    [SwaggerResponse(200, "Adquisición encontrada exitosamente")]
    [SwaggerResponse(404, "Adquisición no encontrada")]
    public async Task<IActionResult> ObtenerAdquisicionPorId([Range(1, int.MaxValue)] int id)
    {
        var adquisicion = await mediator.Send(new ObtenerAdquisicionPorIdQuery(id));
        if (adquisicion == null)
            return NotFound($"No se encontró la adquisición con ID {id}");

        return Ok(adquisicion);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SwaggerOperation(
        Summary = "Modificar adquisición existente",
        Description = "Actualiza los datos de una adquisición existente y registra los cambios en el historial"
    )]
    [SwaggerResponse(204, "Adquisición modificada exitosamente")]
    [SwaggerResponse(400, "Datos de entrada inválidos o ID no coincide")]
    [SwaggerResponse(404, "Adquisición no encontrada")]
    public async Task<IActionResult> ModificarAdquisicion([Range(1, int.MaxValue)] int id, [FromBody] ModificarAdquisicionCommand command)
    {
        if (id != command.Id)
            return BadRequest("El ID de la solicitud no coincide con el ID de la URL.");

        await mediator.Send(command);
        return NoContent();
    }

    [HttpPut("{id:int}/desactivar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SwaggerOperation(
        Summary = "Desactivar adquisición",
        Description = "Cambia el estado de una adquisición de activa a inactiva (soft delete)"
    )]
    [SwaggerResponse(204, "Adquisición desactivada exitosamente")]
    [SwaggerResponse(400, "ID de adquisición inválido")]
    [SwaggerResponse(404, "Adquisición no encontrada")]
    public async Task<IActionResult> DesactivarAdquisicion([Range(1, int.MaxValue)] int id)
    {
        await mediator.Send(new DesactivarAdquisicionCommand(id, "UsuarioSistema"));
        return NoContent();
    }

    [HttpPut("{id:int}/reactivar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SwaggerOperation(
        Summary = "Reactivar adquisición",
        Description = "Cambia el estado de una adquisición de inactiva a activa"
    )]
    [SwaggerResponse(204, "Adquisición reactivada exitosamente")]
    [SwaggerResponse(400, "ID de adquisición inválido")]
    [SwaggerResponse(404, "Adquisición no encontrada")]
    public async Task<IActionResult> ReactivarAdquisicion([Range(1, int.MaxValue)] int id)
    {
        await mediator.Send(new ReactivarAdquisicionCommand(id, "UsuarioSistema"));
        return NoContent();
    }
}
