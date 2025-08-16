using GestionRegistroAdquisiciones.Dominio.Entidades;
using GestionRegistroAdquisiciones.Dominio.Puertos;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Queries;

public class ObtenerAdquisicionPorIdHandler(IServicioAdquisiciones servicioAdquisiciones)
    : IRequestHandler<ObtenerAdquisicionPorIdQuery, Adquisicion?>
{
    public async Task<Adquisicion?> Handle(ObtenerAdquisicionPorIdQuery request, CancellationToken cancellationToken) =>
        await servicioAdquisiciones.ObtenerPorIdAsync(request.Id);
}