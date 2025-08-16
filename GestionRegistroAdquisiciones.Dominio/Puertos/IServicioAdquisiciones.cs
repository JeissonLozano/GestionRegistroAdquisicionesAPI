using GestionRegistroAdquisiciones.Dominio.Entidades;

namespace GestionRegistroAdquisiciones.Dominio.Puertos;

public interface IServicioAdquisiciones
{
    Task<int> CrearAdquisicionAsync(Adquisicion adquisicion);

     Task<List<Adquisicion>> ObtenerTodasAsync();

    Task<Adquisicion?> ObtenerPorIdAsync(int id);

     Task ModificarAdquisicionAsync(
        int id,
        decimal presupuesto,
        string unidadAdministrativa,
        string tipoBienServicio,
        int cantidad,
        decimal valorUnitario,
        DateTime fechaAdquisicion,
        string proveedor,
        string documentacion,
        string usuarioModificador
    );

    Task DesactivarAdquisicionAsync(int id, string usuarioModificador);
    Task ReactivarAdquisicionAsync(int id, string usuarioModificador);
}
