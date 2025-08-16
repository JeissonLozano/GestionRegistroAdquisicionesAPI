using GestionRegistroAdquisiciones.Dominio.Entidades;
using System.Linq.Expressions;

namespace GestionRegistroAdquisiciones.Infraestructura.Puerto;

public interface IRepositorioGenerico<T> where T : EntidadDominio
{
    Task<T> ObtenerPorIdAsync(
        int id,
        string? propiedadesIncluidas = default
    );

    Task<IEnumerable<T>> ObtenerTodosAsync(
        Expression<Func<T, bool>>? filtro = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? ordenarPor = null,
        string propiedadesIncluidas = "",
        bool conSeguimiento = false
    );

    Task<T> AgregarAsync(T entidad);

    void Actualizar(T entidad);

    void Eliminar(T entidad);

    Task<int> ObtenerCantidadAsync();
}
