using GestionRegistroAdquisiciones.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionRegistroAdquisiciones.Infraestructura.Persistencia.Configuraciones;

internal class AdquisicionConfiguration : IEntityTypeConfiguration<Adquisicion>
{
    public void Configure(EntityTypeBuilder<Adquisicion> builder)
    {
        builder.ToTable("Adquisiciones", "msAdquisiciones");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Presupuesto)
            .HasColumnType("decimal(18,2)")
            .IsRequired()
            .HasComment("Presupuesto asignado para la adquisición");

        builder.Property(e => e.UnidadAdministrativa)
            .HasMaxLength(150)
            .IsRequired()
            .HasComment("Unidad administrativa responsable de la adquisición");

        builder.Property(e => e.TipoBienServicio)
            .HasMaxLength(150)
            .IsRequired()
            .HasComment("Tipo de bien o servicio a adquirir");

        builder.Property(e => e.Cantidad)
            .IsRequired()
            .HasComment("Cantidad de unidades a adquirir");

        builder.Property(e => e.ValorUnitario)
            .HasColumnType("decimal(18,2)")
            .IsRequired()
            .HasComment("Valor unitario del bien o servicio");

        builder.Property(e => e.FechaAdquisicion)
            .HasColumnType("datetime2")
            .IsRequired()
            .HasComment("Fecha en que se realizó la adquisición");

        builder.Property(e => e.Proveedor)
            .HasMaxLength(200)
            .IsRequired()
            .HasComment("Nombre del proveedor del bien o servicio");

        builder.Property(e => e.Documentacion)
            .HasMaxLength(500)
            .HasComment("Documentación relacionada con la adquisición");

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .HasComment("Indica si la adquisición está activa en el sistema");

        builder.HasMany<HistorialAdquisicion>()
               .WithOne()
               .HasForeignKey(h => h.AdquisicionId)
               .OnDelete(DeleteBehavior.Cascade)
               .HasConstraintName("FK_HistorialAdquisiciones_Adquisiciones");

        // Configurar índices para mejorar el rendimiento
        builder.HasIndex(e => e.UnidadAdministrativa)
               .HasDatabaseName("IX_Adquisiciones_UnidadAdministrativa");

        builder.HasIndex(e => e.FechaAdquisicion)
               .HasDatabaseName("IX_Adquisiciones_FechaAdquisicion");

        builder.HasIndex(e => e.Proveedor)
               .HasDatabaseName("IX_Adquisiciones_Proveedor");

        builder.HasIndex(e => e.Activo)
               .HasDatabaseName("IX_Adquisiciones_Activo");
    }
} 