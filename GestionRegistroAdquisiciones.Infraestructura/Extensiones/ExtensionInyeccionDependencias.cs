using GestionRegistroAdquisiciones.Dominio.Puertos;
using GestionRegistroAdquisiciones.Dominio.Servicios;
using GestionRegistroAdquisiciones.Infraestructura.Adaptadores;
using GestionRegistroAdquisiciones.Infraestructura.Persistencia;
using GestionRegistroAdquisiciones.Infraestructura.Puerto;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GestionRegistroAdquisiciones.Infraestructura.Extensiones;

public static class ExtensionInyeccionDependencias
{
    public static IServiceCollection AgregarInfraestructura(
        this IServiceCollection servicios
    )
    {
        servicios
            .AgregarBaseDatos()
            .AgregarServicios()
            .AgregarRepositorios();

        return servicios;
    }

    private static IServiceCollection AgregarRepositorios(
        this IServiceCollection servicios
    )
    {
        servicios.AddScoped<IRepositorioAdquisiciones, RepositorioAdquisiciones>();
        servicios.AddScoped<IRepositorioHistorial, RepositorioHistorial>();
        servicios.AddScoped(typeof(IRepositorioGenerico<>), typeof(RepositorioGenerico<>));
        servicios.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();

        return servicios;
    }

    private static IServiceCollection AgregarServicios(
        this IServiceCollection servicios
    )
    {
        servicios.AddScoped<IServicioAdquisiciones, ServicioAdquisiciones>();
        servicios.AddScoped<IServicioHistorial, ServicioHistorial>();

        return servicios;
    }

    private static IServiceCollection AgregarBaseDatos(
        this IServiceCollection servicios
    )
    {
        servicios.AddDbContext<ContextoBaseDatos>((serviceProvider, options) =>
        {
            options.UseInMemoryDatabase("BaseDeDatosMemoria");
        });

        return servicios;
    }
}