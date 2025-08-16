using GestionRegistroAdquisiciones.Dominio.Entidades;
using GestionRegistroAdquisiciones.Dominio.Puertos;
using GestionRegistroAdquisiciones.Infraestructura.Puerto;

namespace GestionRegistroAdquisiciones.Infraestructura.Adaptadores;

public class RepositorioAdquisiciones(
    IRepositorioGenerico<Adquisicion> repositorio
) : IRepositorioAdquisiciones
{
    public async Task<List<Adquisicion>> ObtenerTodasAsync()
    {
        IEnumerable<Adquisicion> adquisiciones = await repositorio.ObtenerTodosAsync();

        return [.. adquisiciones];
    }

    public async Task<Adquisicion?> ObtenerPorIdAsync(int id)
    {
        return await repositorio.ObtenerPorIdAsync(id);
    }

    public async Task AgregarAsync(Adquisicion adquisicion)
    {
        await repositorio.AgregarAsync(adquisicion);
    }

    public async Task ActualizarAsync(Adquisicion adquisicion)
    {
        await Task.Run(() => repositorio.Actualizar(adquisicion));
    }
}
