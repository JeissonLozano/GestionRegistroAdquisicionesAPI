using GestionRegistroAdquisiciones.Dominio.Entidades;
using GestionRegistroAdquisiciones.Infraestructura.Persistencia;
using GestionRegistroAdquisiciones.Infraestructura.Puerto;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GestionRegistroAdquisiciones.Infraestructura.Adaptadores;

public class RepositorioGenerico<T>(
    ContextoBaseDatos contexto
) : IRepositorioGenerico<T> where T : EntidadDominio
{
    private readonly char[] _separador = [','];

    private IQueryable<T> AplicarFiltrosYPropiedades(
        IQueryable<T> consulta,
        Expression<Func<T, bool>>? filtro = null,
        string? propiedadesIncluidas = null)
    {
        if (filtro != null)
        {
            consulta = consulta.Where(filtro);
        }

        if (!string.IsNullOrEmpty(propiedadesIncluidas))
        {
            foreach (string propiedad in propiedadesIncluidas.Split(_separador, StringSplitOptions.RemoveEmptyEntries))
            {
                consulta = consulta.Include(propiedad);
            }
        }

        return consulta;
    }

    public async Task<IEnumerable<T>> ObtenerTodosAsync(
        Expression<Func<T, bool>>? filtro = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? ordenarPor = null,
        string propiedadesIncluidas = "",
        bool conSeguimiento = false)
    {
        IQueryable<T> consulta = AplicarFiltrosYPropiedades(contexto.Set<T>(), filtro, propiedadesIncluidas);

        if (ordenarPor != null)
        {
            return await ordenarPor(consulta).ToListAsync().ConfigureAwait(false);
        }

        return !conSeguimiento
            ? await consulta.AsNoTracking().ToListAsync()
            : await consulta.ToListAsync();
    }

    public async Task<T> ObtenerPorIdAsync(int id, string? propiedadesIncluidas = default)
    {
        IQueryable<T> consulta = AplicarFiltrosYPropiedades(contexto.Set<T>(), e => e.Id == id, propiedadesIncluidas);
        T? resultado = await consulta.FirstOrDefaultAsync();
        return resultado ?? throw new InvalidOperationException($"No se encontró la entidad con ID {id}");
    }

    public async Task<T> AgregarAsync(T entidad)
    {
        _ = entidad ?? throw new ArgumentNullException(nameof(entidad), "La entidad no puede ser nula.");
        await contexto.Set<T>().AddAsync(entidad);
        return entidad;
    }

    public void Actualizar(T entidad)
    {
        _ = entidad ?? throw new ArgumentNullException(nameof(entidad), "La entidad no puede ser nula.");
        contexto.Set<T>().Update(entidad);
    }

    public void Eliminar(T entidad)
    {
        _ = entidad ?? throw new ArgumentNullException(nameof(entidad), "La entidad no puede ser nula.");
        contexto.Set<T>().Remove(entidad);
    }

    public Task<int> ObtenerCantidadAsync()
    {
        return contexto.Set<T>().CountAsync();
    }
}
