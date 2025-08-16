using GestionRegistroAdquisiciones.Dominio.Entidades;
using GestionRegistroAdquisiciones.Dominio.Puertos;

namespace GestionRegistroAdquisiciones.Dominio.Servicios;

public class ServicioAdquisiciones(
    IRepositorioAdquisiciones repositorioAdquisiciones,
    IServicioHistorial servicioHistorial
) : IServicioAdquisiciones
{
    public async Task<int> CrearAdquisicionAsync(Adquisicion adquisicion)
    {
        await repositorioAdquisiciones.AgregarAsync(adquisicion);
        return adquisicion.Id;
    }
     public async Task<List<Adquisicion>> ObtenerTodasAsync() =>
        await repositorioAdquisiciones.ObtenerTodasAsync();

     public async Task<Adquisicion?> ObtenerPorIdAsync(int id) =>
        await repositorioAdquisiciones.ObtenerPorIdAsync(id);

  
    public async Task ModificarAdquisicionAsync(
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
)
    {
        Adquisicion adquisicion = await repositorioAdquisiciones.ObtenerPorIdAsync(id)
            ?? throw new KeyNotFoundException($"No se encontró la adquisición con ID {id}.");


        List<(string Campo, string ValorAnterior, string ValorNuevo)> cambios = new List<(string Campo, string ValorAnterior, string ValorNuevo)>();

        if (adquisicion.Presupuesto != presupuesto)
            cambios.Add(("Presupuesto", adquisicion.Presupuesto.ToString(), presupuesto.ToString()));

        if (adquisicion.Cantidad != cantidad)
            cambios.Add(("Cantidad", adquisicion.Cantidad.ToString(), cantidad.ToString()));

        if (adquisicion.Proveedor != proveedor)
            cambios.Add(("Proveedor", adquisicion.Proveedor, proveedor));

        if (adquisicion.FechaAdquisicion != fechaAdquisicion)
            cambios.Add(("Fecha de Adquisición", adquisicion.FechaAdquisicion.ToString("yyyy-MM-dd"), fechaAdquisicion.ToString("yyyy-MM-dd")));

        if (adquisicion.UnidadAdministrativa != unidadAdministrativa)
            cambios.Add(("Unidad Administrativa", adquisicion.UnidadAdministrativa, unidadAdministrativa));

        if (adquisicion.TipoBienServicio != tipoBienServicio)
            cambios.Add(("Tipo de Bien o Servicio", adquisicion.TipoBienServicio, tipoBienServicio));

        if (adquisicion.ValorUnitario != valorUnitario)
            cambios.Add(("Valor Unitario", adquisicion.ValorUnitario.ToString(), valorUnitario.ToString()));

        if (adquisicion.Documentacion != documentacion)
            cambios.Add(("Documentación", adquisicion.Documentacion, documentacion));

         foreach ((string Campo, string ValorAnterior, string ValorNuevo) in cambios)
        {
            await servicioHistorial.RegistrarCambioAsync(id, Campo, ValorAnterior, ValorNuevo, usuarioModificador);
        }

        adquisicion.ModificarPresupuesto(presupuesto, usuarioModificador);
        adquisicion.ModificarCantidad(cantidad, usuarioModificador);
        adquisicion.ModificarProveedor(proveedor, usuarioModificador);
        adquisicion.ModificarFechaAdquisicion(fechaAdquisicion, usuarioModificador);
        adquisicion.ModificarUnidadAdministrativa(unidadAdministrativa, usuarioModificador);
        adquisicion.ModificarTipoBienServicio(tipoBienServicio, usuarioModificador);
        adquisicion.ModificarValorUnitario(valorUnitario, usuarioModificador);
        adquisicion.ModificarDocumentacion(documentacion, usuarioModificador);
      
        await repositorioAdquisiciones.ActualizarAsync(adquisicion);
    }

     public async Task DesactivarAdquisicionAsync(int id, string usuarioModificador)
    {
        Adquisicion adquisicion = await repositorioAdquisiciones.ObtenerPorIdAsync(id)
            ?? throw new KeyNotFoundException($"No se encontró la adquisición con ID {id}.");

        if (adquisicion.Activo)
        {
            adquisicion.Desactivar(usuarioModificador);
            await servicioHistorial.RegistrarCambioAsync(id, "Estado", "Activo", "Inactivo", usuarioModificador);
            await repositorioAdquisiciones.ActualizarAsync(adquisicion);
        }
    }

    public async Task ReactivarAdquisicionAsync(int id, string usuarioModificador)
    {
        Adquisicion adquisicion = await repositorioAdquisiciones.ObtenerPorIdAsync(id)
            ?? throw new KeyNotFoundException($"No se encontró la adquisición con ID {id}.");

        if (!adquisicion.Activo)
        {
            adquisicion.Reactivar(usuarioModificador);
            await servicioHistorial.RegistrarCambioAsync(id, "Estado", "Inactivo", "Activo", usuarioModificador);
            await repositorioAdquisiciones.ActualizarAsync(adquisicion);
        }
    }
}
