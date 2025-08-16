using GestionRegistroAdquisiciones.Dominio.Entidades;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Queries;

public record ObtenerAdquisicionPorIdQuery(int Id) : IRequest<Adquisicion?>;
