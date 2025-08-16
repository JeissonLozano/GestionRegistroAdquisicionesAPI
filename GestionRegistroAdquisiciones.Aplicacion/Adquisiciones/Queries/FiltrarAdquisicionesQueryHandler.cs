using GestionRegistroAdquisiciones.Dominio.Entidades;
using GestionRegistroAdquisiciones.Dominio.Puertos;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Queries;

public class FiltrarAdquisicionesQueryHandler(IServicioAdquisiciones servicioAdquisiciones)
    : IRequestHandler<FiltrarAdquisicionesQuery, IEnumerable<Adquisicion>>
{
    public async Task<IEnumerable<Adquisicion>> Handle(FiltrarAdquisicionesQuery request, CancellationToken cancellationToken)
    {
        List<Adquisicion> todasLasAdquisiciones = await servicioAdquisiciones.ObtenerTodasAsync();

        IEnumerable<Adquisicion> adquisicionesFiltradas = todasLasAdquisiciones.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(request.UnidadAdministrativa))
        {
            adquisicionesFiltradas = adquisicionesFiltradas
                .Where(a => a.UnidadAdministrativa.Contains(request.UnidadAdministrativa, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(request.TipoBienServicio))
        {
            adquisicionesFiltradas = adquisicionesFiltradas
                .Where(a => a.TipoBienServicio.Contains(request.TipoBienServicio, StringComparison.OrdinalIgnoreCase));
        }

        if (request.PresupuestoMin.HasValue)
        {
            adquisicionesFiltradas = adquisicionesFiltradas
                .Where(a => a.Presupuesto >= request.PresupuestoMin.Value);
        }

        if (request.PresupuestoMax.HasValue)
        {
            adquisicionesFiltradas = adquisicionesFiltradas
                .Where(a => a.Presupuesto <= request.PresupuestoMax.Value);
        }

        if (request.FechaDesde.HasValue)
        {
            adquisicionesFiltradas = adquisicionesFiltradas
                .Where(a => a.FechaAdquisicion >= request.FechaDesde.Value);
        }

        if (request.FechaHasta.HasValue)
        {
            adquisicionesFiltradas = adquisicionesFiltradas
                .Where(a => a.FechaAdquisicion <= request.FechaHasta.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Proveedor))
        {
            adquisicionesFiltradas = adquisicionesFiltradas
                .Where(a => a.Proveedor.Contains(request.Proveedor, StringComparison.OrdinalIgnoreCase));
        }

        if (request.Activo.HasValue)
        {
            adquisicionesFiltradas = adquisicionesFiltradas
                .Where(a => a.Activo == request.Activo.Value);
        }

        return adquisicionesFiltradas.OrderByDescending(a => a.FechaAdquisicion);
    }
} 