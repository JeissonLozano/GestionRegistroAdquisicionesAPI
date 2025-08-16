using GestionRegistroAdquisiciones.Dominio.Entidades;
using GestionRegistroAdquisiciones.Dominio.Puertos;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Commands;

public class CrearAdquisicionHandler(
    IServicioAdquisiciones servicioAdquisiciones,
    IUnidadDeTrabajo unidadDeTrabajo
) : IRequestHandler<CrearAdquisicionCommand, int>
{
    public async Task<int> Handle(CrearAdquisicionCommand request, CancellationToken cancellationToken)
    {
        int adquisicionId = await servicioAdquisiciones.CrearAdquisicionAsync(new Adquisicion(
            request.Presupuesto,
            request.UnidadAdministrativa,
            request.TipoBienServicio,
            request.Cantidad,
            request.ValorUnitario,
            request.FechaAdquisicion,
            request.Proveedor,
            request.Documentacion
        ));
        await unidadDeTrabajo.GuardarCambiosAsync();
        return adquisicionId;
    }
}
