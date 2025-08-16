namespace GestionRegistroAdquisiciones.Dominio.Puertos;

public interface IUnidadDeTrabajo
{
    Task GuardarCambiosAsync(CancellationToken? cancellationToken = null);
    IRepositorioAdquisiciones ApoyoAdministrativoRepositorio { get; }
    IRepositorioHistorial ContratistaRepositorio { get; }
}
