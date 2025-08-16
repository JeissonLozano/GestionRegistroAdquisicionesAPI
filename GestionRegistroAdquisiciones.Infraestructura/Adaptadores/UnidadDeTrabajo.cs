using GestionRegistroAdquisiciones.Dominio.Puertos;
using GestionRegistroAdquisiciones.Infraestructura.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionRegistroAdquisiciones.Infraestructura.Adaptadores;

public class UnidadDeTrabajo(
    ContextoBaseDatos contexto,
    IRepositorioAdquisiciones repositorioAdquisiciones,
    IRepositorioHistorial repositorioHistorial
    ) : IUnidadDeTrabajo
{
    public IRepositorioAdquisiciones ApoyoAdministrativoRepositorio { get; } = repositorioAdquisiciones;
    public IRepositorioHistorial ContratistaRepositorio { get; } = repositorioHistorial;    

    public async Task GuardarCambiosAsync(CancellationToken? cancellationToken = null)
    {
        CancellationToken token = cancellationToken ?? new CancellationTokenSource().Token;

        await contexto.SaveChangesAsync(token);
    }
}
