using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework para la entidad Product.
/// Define cómo se mapea la entidad a la tabla de base de datos.
/// </summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // Nombre de la tabla
        builder.ToTable("Products");

        // Clave primaria
        builder.HasKey(p => p.Id);

        // Configuración de propiedades
        builder.Property(p => p.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Sku)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.Stock)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(p => p.Category)
            .IsRequired()
            .HasMaxLength(100);

        // Índices únicos
        builder.HasIndex(p => p.Sku)
            .IsUnique()
            .HasDatabaseName("IX_Products_Sku");

        // Índice para búsquedas por nombre
        builder.HasIndex(p => p.Name)
            .HasDatabaseName("IX_Products_Name");

        // Índice para filtrado por categoría
        builder.HasIndex(p => p.Category)
            .HasDatabaseName("IX_Products_Category");
    }
}
