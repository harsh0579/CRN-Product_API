using CRN.ProductApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRN.ProductApi.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.ProductName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(p => p.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.ModifiedBy)
            .HasMaxLength(100);

        // Products are looked up / filtered by name often enough to justify an index.
        builder.HasIndex(p => p.ProductName);

        builder.HasMany(p => p.Items)
            .WithOne(i => i.Product)
            .HasForeignKey(i => i.ProductId)
            // The DDL given in the assessment has no ON DELETE CASCADE, so SQL Server's
            // default (NO ACTION) applies - mirrored here as Restrict rather than assuming
            // cascading behaviour that wasn't specified.
            .OnDelete(DeleteBehavior.Restrict);
    }
}
