using GestionRegistroAdquisiciones.Dominio.Entidades;

namespace GestionRegistroAdquisiciones.Dominio.Puertos;

public interface IServicioHistorial
{
    Task<List<HistorialAdquisicion>> ObtenerHistorialPorAdquisicionAsync(int adquisicionId);

    Task RegistrarCambioAsync(
        int adquisicionId,
        string campoModificado,
        string valorAnterior,
        string valorNuevo,
        string usuarioModificador
    );
}
