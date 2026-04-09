using DirectoryService.Domain.Entities;
using DirectoryService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectoryService.Infrastructure.Postgres.Configurations;

public class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("positions");
        
        builder
            .HasKey(d => d.Id)
            .HasName("pk_positions");

        builder
            .Property(d => d.Id)
            .HasConversion(
                p => p.Value,
                id => new PositionId(id))
            .HasColumnName("id");

        builder.ComplexProperty(p => p.Name, nb =>
        {
            nb.Property(nb => nb.Value)
                .IsRequired()
                .HasColumnName("name")
                .HasMaxLength(PositionName.MAXLENGHT);
        });

        builder.ComplexProperty(p => p.Description, pb =>
        {
            pb
                .Property(p => p.Value)
                .HasMaxLength(PositionDescription.MAXLENGTH)
                .HasColumnName("description");
        });
    }
}