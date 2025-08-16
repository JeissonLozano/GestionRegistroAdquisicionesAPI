using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Queries;

public record ObtenerEstadisticasQuery() : IRequest<object>; 