using DirectoryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectoryService.Infrastructure.Postgres.Configurations;

public class DepartmentLocationsConfiguration : IEntityTypeConfiguration<DepartmentLocation>
{
    public void Configure(EntityTypeBuilder<DepartmentLocation> builder)
    {
        builder.ToTable("department_locations");
        builder
            .HasKey(dl => dl.Id)
            .HasName("pk_department_locations");
        
        builder
            .Property(dl => dl.Id)
            .HasConversion(
                d => d.Value, 
                id => new DepartmentLocationId(id))
            .HasColumnName("id");

        builder.Property(dl => dl.DepartmentId).HasConversion(
            d => d.Value,
            id => new DepartmentId(id)).HasColumnName("department_id");
        
        builder.Property(dl => dl.LocationId).HasConversion(
            l => l.Value,
            id => new LocationId(id)).HasColumnName("location_id");
    }
}