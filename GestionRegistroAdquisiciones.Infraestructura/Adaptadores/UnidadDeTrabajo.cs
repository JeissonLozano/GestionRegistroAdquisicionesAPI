using GestionRegistroAdquisiciones.Dominio.Puertos;
using GestionRegistroAdquisiciones.Infraestructura.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace GestionRegistroAdquisiciones.Infraestructura.Adaptadores;

public class UnidadDeTrabajo(
    ContextoBaseDatos contexto,
    IRepositorioAdquisiciones repositorioAdquisiciones,
    IRepositorioHistorial repositorioHistorial
) : IUnidadDeTrabajo
{
    public IRepositorioAdquisiciones RepositorioAdquisiciones { get; } = repositorioAdquisiciones;
    public IRepositorioHistorial RepositorioHistorial { get; } = repositorioHistorial;    

    public async Task GuardarCambiosAsync(CancellationToken? cancellationToken = null)
    {
        CancellationToken token = cancellationToken ?? new CancellationTokenSource().Token;
        await contexto.SaveChangesAsync(token);
    }
}
