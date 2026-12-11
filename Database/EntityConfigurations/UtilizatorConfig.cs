using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuickRecipesApp.Database.Entities;

namespace QuickRecipesApp.Database.EntityConfigurations;
public class UtilizatorConfig : IEntityTypeConfiguration<Utilizator>
{
    public void Configure(EntityTypeBuilder<Utilizator> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).IsRequired();
        builder.HasIndex(e => e.Nume).IsUnique();
        builder.Property(e => e.Nume).HasMaxLength(255).IsRequired();
        builder.Property(e => e.Parola).HasMaxLength(255).IsRequired();
    }
}