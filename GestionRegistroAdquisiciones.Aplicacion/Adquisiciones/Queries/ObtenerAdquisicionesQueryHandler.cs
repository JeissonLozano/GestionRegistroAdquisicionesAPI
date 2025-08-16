using GestionRegistroAdquisiciones.Dominio.Entidades;
using GestionRegistroAdquisiciones.Dominio.Puertos;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Queries;

public class ObtenerAdquisicionesHandler(IServicioAdquisiciones servicioAdquisiciones)
    : IRequestHandler<ObtenerAdquisicionesQuery, List<Adquisicion>>
{
    public async Task<List<Adquisicion>> Handle(ObtenerAdquisicionesQuery request, CancellationToken cancellationToken) =>
        await servicioAdquisiciones.ObtenerTodasAsync();
}