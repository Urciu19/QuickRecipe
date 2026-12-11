using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuickRecipesApp.Database.Entities;

namespace QuickRecipesApp.Database.EntityConfigurations;
public class RetetaConfig : IEntityTypeConfiguration<Reteta>
{
    public void Configure(EntityTypeBuilder<Reteta> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).IsRequired();
        builder.Property(e => e.NumeReteta).IsRequired().HasMaxLength(255);
        builder.Property(e => e.DescriereReteta).IsRequired().HasMaxLength(4096);
        builder.Property(e => e.IngredienteReteta).IsRequired().HasMaxLength(4096);
        builder.Property(e => e.Categorie).IsRequired().HasMaxLength(255);
        builder.HasOne(e => e.Utilizator)
            .WithMany(e => e.Retete)
            .HasForeignKey(e => e.UtilizatorId)
            .HasPrincipalKey(e => e.Id)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}