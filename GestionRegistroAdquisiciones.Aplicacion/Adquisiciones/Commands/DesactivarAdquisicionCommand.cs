using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Commands;

public record DesactivarAdquisicionCommand(int Id, string UsuarioModificador) : IRequest;
