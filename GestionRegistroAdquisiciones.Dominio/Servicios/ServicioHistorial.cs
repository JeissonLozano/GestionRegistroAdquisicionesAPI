using GestionRegistroAdquisiciones.Dominio.Entidades;
using GestionRegistroAdquisiciones.Dominio.Puertos;

namespace GestionRegistroAdquisiciones.Dominio.Servicios;

public class ServicioHistorial(IRepositorioHistorial repositorioHistorial) : IServicioHistorial
{
    public async Task<List<HistorialAdquisicion>> ObtenerHistorialPorAdquisicionAsync(int adquisicionId)
    {
        return await repositorioHistorial.ObtenerPorAdquisicionIdAsync(adquisicionId);
    }

    public async Task RegistrarCambioAsync(
        int adquisicionId,
        string campoModificado,
        string valorAnterior,
        string valorNuevo,
        string usuarioModificador
    )
    {
        var historial = new HistorialAdquisicion(adquisicionId, usuarioModificador, campoModificado, valorAnterior, valorNuevo);
        await repositorioHistorial.AgregarAsync(historial);
    }
}
