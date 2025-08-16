using GestionRegistroAdquisiciones.Dominio.Entidades;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Queries;

public record ObtenerAdquisicionesQuery() : IRequest<List<Adquisicion>>;
