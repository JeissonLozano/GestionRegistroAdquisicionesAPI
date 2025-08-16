using GestionRegistroAdquisiciones.Dominio.Entidades;

namespace GestionRegistroAdquisiciones.Dominio.Puertos;

public interface IUnidadDeTrabajo
{
    Task GuardarCambiosAsync(CancellationToken? cancellationToken = null);
    IRepositorioAdquisiciones RepositorioAdquisiciones { get; }
    IRepositorioHistorial RepositorioHistorial { get; }
}
