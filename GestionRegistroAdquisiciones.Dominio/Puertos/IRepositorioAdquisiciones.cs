using GestionRegistroAdquisiciones.Dominio.Entidades;

namespace GestionRegistroAdquisiciones.Dominio.Puertos;

public interface IRepositorioAdquisiciones
{
    Task<List<Adquisicion>> ObtenerTodasAsync();

    Task<Adquisicion?> ObtenerPorIdAsync(int id);

    Task AgregarAsync(Adquisicion adquisicion);

    Task ActualizarAsync(Adquisicion adquisicion);
}
