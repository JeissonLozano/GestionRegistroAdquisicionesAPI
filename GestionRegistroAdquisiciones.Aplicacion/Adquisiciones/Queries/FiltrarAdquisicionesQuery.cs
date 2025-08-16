using GestionRegistroAdquisiciones.Dominio.Entidades;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Queries;

public record FiltrarAdquisicionesQuery(
    string? UnidadAdministrativa = null,
    string? TipoBienServicio = null,
    decimal? PresupuestoMin = null,
    decimal? PresupuestoMax = null,
    DateTime? FechaDesde = null,
    DateTime? FechaHasta = null,
    string? Proveedor = null,
    bool? Activo = null
) : IRequest<IEnumerable<Adquisicion>>; 