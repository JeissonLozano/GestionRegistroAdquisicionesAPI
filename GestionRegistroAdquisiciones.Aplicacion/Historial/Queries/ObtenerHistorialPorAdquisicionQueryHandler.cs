using GestionRegistroAdquisiciones.Dominio.Entidades;
using GestionRegistroAdquisiciones.Dominio.Puertos;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Historial.Queries;

public class ObtenerHistorialPorAdquisicionHandler(IServicioHistorial servicioHistorial)
    : IRequestHandler<ObtenerHistorialPorAdquisicionQuery, List<HistorialAdquisicion>>
{
    public async Task<List<HistorialAdquisicion>> Handle(ObtenerHistorialPorAdquisicionQuery request, CancellationToken cancellationToken) =>
        await servicioHistorial.ObtenerHistorialPorAdquisicionAsync(request.AdquisicionId);
}