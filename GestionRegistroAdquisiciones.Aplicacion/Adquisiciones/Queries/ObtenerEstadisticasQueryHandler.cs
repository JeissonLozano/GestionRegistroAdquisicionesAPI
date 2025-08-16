using GestionRegistroAdquisiciones.Dominio.Puertos;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Queries;

public class ObtenerEstadisticasQueryHandler(IServicioAdquisiciones servicioAdquisiciones)
    : IRequestHandler<ObtenerEstadisticasQuery, object>
{
    public async Task<object> Handle(ObtenerEstadisticasQuery request, CancellationToken cancellationToken)
    {
        List<Dominio.Entidades.Adquisicion> adquisiciones = await servicioAdquisiciones.ObtenerTodasAsync();
        
        if (!adquisiciones.Any())
        {
            return new
            {
                TotalAdquisiciones = 0,
                TotalPresupuesto = 0,
                TotalValorAdquisiciones = 0,
                PromedioValorUnitario = 0,
                UnidadesAdministrativas = 0,
                TiposBienServicio = 0,
                Proveedores = 0,
                AdquisicionesActivas = 0,
                AdquisicionesInactivas = 0
            };
        }

        List<Dominio.Entidades.Adquisicion> adquisicionesActivas = [.. adquisiciones.Where(a => a.Activo)];
        List<Dominio.Entidades.Adquisicion> adquisicionesInactivas = [.. adquisiciones.Where(a => !a.Activo)];
        
        var estadisticas = new
        {
            TotalAdquisiciones = adquisiciones.Count,
            TotalPresupuesto = adquisiciones.Sum(a => a.Presupuesto),
            TotalValorAdquisiciones = adquisiciones.Sum(a => a.ValorTotal),
            PromedioValorUnitario = adquisiciones.Average(a => a.ValorUnitario),
            UnidadesAdministrativas = adquisiciones.Select(a => a.UnidadAdministrativa).Distinct().Count(),
            TiposBienServicio = adquisiciones.Select(a => a.TipoBienServicio).Distinct().Count(),
            Proveedores = adquisiciones.Select(a => a.Proveedor).Distinct().Count(),
            AdquisicionesActivas = adquisicionesActivas.Count,
            AdquisicionesInactivas = adquisicionesInactivas.Count,
            PresupuestoUtilizado = adquisicionesActivas.Sum(a => a.ValorTotal),
            PresupuestoDisponible = adquisicionesActivas.Sum(a => a.Presupuesto - a.ValorTotal),
            TopUnidadesAdministrativas = adquisiciones
                .GroupBy(a => a.UnidadAdministrativa)
                .Select(g => new { Unidad = g.Key, Cantidad = g.Count() })
                .OrderByDescending(x => x.Cantidad)
                .Take(5),
            TopProveedores = adquisiciones
                .GroupBy(a => a.Proveedor)
                .Select(g => new { Proveedor = g.Key, Cantidad = g.Count() })
                .OrderByDescending(x => x.Cantidad)
                .Take(5)
        };

        return estadisticas;
    }
} 