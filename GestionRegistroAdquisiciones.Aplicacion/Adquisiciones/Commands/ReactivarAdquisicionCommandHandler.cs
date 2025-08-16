using GestionRegistroAdquisiciones.Dominio.Puertos;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Commands;

public class ReactivarAdquisicionHandler(
    IServicioAdquisiciones servicioAdquisiciones,
    IUnidadDeTrabajo unidadDeTrabajo
) : IRequestHandler<ReactivarAdquisicionCommand>
{
    public async Task Handle(ReactivarAdquisicionCommand request, CancellationToken cancellationToken)
    {
        await servicioAdquisiciones.ReactivarAdquisicionAsync(request.Id, request.UsuarioModificador);
        await unidadDeTrabajo.GuardarCambiosAsync();
    }
} 