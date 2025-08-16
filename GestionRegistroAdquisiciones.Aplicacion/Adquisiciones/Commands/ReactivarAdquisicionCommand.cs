using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Commands;

public record ReactivarAdquisicionCommand(int Id, string UsuarioModificador) : IRequest; 