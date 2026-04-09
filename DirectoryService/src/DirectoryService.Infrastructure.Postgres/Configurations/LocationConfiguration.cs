using DirectoryService.Domain.Entities;
using DirectoryService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectoryService.Infrastructure.Postgres.Configurations;

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("locations");
        
        builder
            .HasKey(l => l.Id)
            .HasName("pk_locations");

        builder
            .Property(l => l.Id)
            .HasConversion(
                l => l.Value,
                id => new LocationId(id))
            .HasColumnName("id");

        builder
            .ComplexProperty(l => l.Name, nb =>
            {
                nb
                    .Property(n => n.Value)
                    .IsRequired()
                    .HasColumnName("name")
                    .HasMaxLength(LocationName.MAXLENGHT);
            });

        builder.ComplexProperty(l => l.Address, ab =>
        {
            ab
                .Property(a => a.Street)
                .HasColumnName("street");
            ab
                .Property(a => a.City)
                .HasColumnName("city");
            ab
                .Property(a => a.House)
                .HasColumnName("house");
            ab
                .Property(a => a.RoomNumber)
                .HasColumnName("room_number");
        });

        builder.ComplexProperty(l => l.Timezone, tb =>
        {
            tb
                .Property(t => t.Value)
                .HasColumnName("timezone");
        });

    }
}