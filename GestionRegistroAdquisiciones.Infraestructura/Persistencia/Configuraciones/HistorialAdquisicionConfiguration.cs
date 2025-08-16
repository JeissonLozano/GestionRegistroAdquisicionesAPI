using GestionRegistroAdquisiciones.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionRegistroAdquisiciones.Infraestructura.Configuraciones;

internal class HistorialAdquisicionConfiguration : IEntityTypeConfiguration<HistorialAdquisicion>
{
    public void Configure(EntityTypeBuilder<HistorialAdquisicion> builder)
    {
        builder.ToTable("HistorialAdquisiciones", "msAdquisiciones");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.AdquisicionId)
            .IsRequired()
            .HasComment("Identificador de la adquisición relacionada");

        builder.Property(e => e.ModificadoPor)
            .HasMaxLength(150)
            .IsRequired()
            .HasComment("Usuario que realizó la modificación");

        builder.Property(e => e.FechaCambio)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("GETUTCDATE()")
            .IsRequired()
            .HasComment("Fecha y hora en que se realizó el cambio");

        builder.Property(e => e.CampoModificado)
            .HasMaxLength(100)
            .IsRequired()
            .HasComment("Nombre del campo que fue modificado");

        builder.Property(e => e.ValorAnterior)
            .HasMaxLength(500)
            .IsRequired()
            .HasComment("Valor anterior del campo modificado");

        builder.Property(e => e.ValorNuevo)
            .HasMaxLength(500)
            .IsRequired()
            .HasComment("Nuevo valor del campo modificado");

        builder.HasOne<Adquisicion>()
               .WithMany()
               .HasForeignKey(h => h.AdquisicionId)
               .OnDelete(DeleteBehavior.Cascade)
               .HasConstraintName("FK_HistorialAdquisiciones_Adquisiciones");

        builder.HasIndex(e => e.AdquisicionId)
               .HasDatabaseName("IX_HistorialAdquisiciones_AdquisicionId");

        builder.HasIndex(e => e.FechaCambio)
               .HasDatabaseName("IX_HistorialAdquisiciones_FechaCambio");

        builder.HasIndex(e => e.ModificadoPor)
               .HasDatabaseName("IX_HistorialAdquisiciones_ModificadoPor");

        builder.HasIndex(e => new { e.AdquisicionId, e.FechaCambio })
               .HasDatabaseName("IX_HistorialAdquisiciones_AdquisicionId_FechaCambio");
    }
} 