using GestionRegistroAdquisiciones.Dominio.Entidades;
using GestionRegistroAdquisiciones.Dominio.Puertos;
using GestionRegistroAdquisiciones.Infraestructura.Puerto;

namespace GestionRegistroAdquisiciones.Infraestructura.Adaptadores;

public class RepositorioHistorial(
    IRepositorioGenerico<HistorialAdquisicion> repositorio
) : IRepositorioHistorial
{
    //public async Task<List<HistorialAdquisicion>> ObtenerPorAdquisicionIdAsync(int adquisicionId) =>
    //    await contexto.HistorialAdquisiciones
    //        .AsNoTracking()
    //        .Where(h => h.AdquisicionId == adquisicionId)
    //        .OrderByDescending(h => h.FechaCambio)
    //        .ToListAsync();

    public async Task<List<HistorialAdquisicion>> ObtenerPorAdquisicionIdAsync(int adquisicionId)
    {
        IEnumerable<HistorialAdquisicion> historial = await repositorio.ObtenerTodosAsync(h => h.AdquisicionId == adquisicionId);
        return [.. historial];
    }

    public async Task AgregarAsync(HistorialAdquisicion historial)
    {
        await repositorio.AgregarAsync(historial);
    }
}