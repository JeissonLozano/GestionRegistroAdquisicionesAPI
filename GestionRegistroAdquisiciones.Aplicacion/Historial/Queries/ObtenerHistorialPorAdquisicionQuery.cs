using GestionRegistroAdquisiciones.Dominio.Entidades;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Historial.Queries;

public record ObtenerHistorialPorAdquisicionQuery(int AdquisicionId) : IRequest<List<HistorialAdquisicion>>;
