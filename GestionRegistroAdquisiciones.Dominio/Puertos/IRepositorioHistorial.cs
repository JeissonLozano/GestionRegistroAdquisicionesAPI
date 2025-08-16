using GestionRegistroAdquisiciones.Dominio.Entidades;

namespace GestionRegistroAdquisiciones.Dominio.Puertos;

public interface IRepositorioHistorial
{
    Task<List<HistorialAdquisicion>> ObtenerPorAdquisicionIdAsync(int adquisicionId);

    Task AgregarAsync(HistorialAdquisicion historial);
}
