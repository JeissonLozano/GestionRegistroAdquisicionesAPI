using GestionRegistroAdquisiciones.Dominio.Puertos;
using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Commands;

public class DesactivarAdquisicionHandler(
    IServicioAdquisiciones servicioAdquisiciones,
    IUnidadDeTrabajo unidadDeTrabajo
) : IRequestHandler<DesactivarAdquisicionCommand>
{
    public async Task Handle(DesactivarAdquisicionCommand request, CancellationToken cancellationToken)
    {
        await servicioAdquisiciones.DesactivarAdquisicionAsync(request.Id, request.UsuarioModificador);
        await unidadDeTrabajo.GuardarCambiosAsync();
    }
}