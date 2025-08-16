using GestionRegistroAdquisiciones.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GestionRegistroAdquisiciones.Infraestructura.Persistencia;

public class ContextoBaseDatos(
    DbContextOptions<ContextoBaseDatos> opciones
) : DbContext(opciones)
{
    public DbSet<Adquisicion> Adquisiciones => Set<Adquisicion>();
    public DbSet<HistorialAdquisicion> HistorialAdquisiciones => Set<HistorialAdquisicion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
