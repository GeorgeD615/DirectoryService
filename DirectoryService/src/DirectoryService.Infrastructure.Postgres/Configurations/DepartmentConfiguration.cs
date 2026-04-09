using DirectoryService.Domain.Entities;
using DirectoryService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectoryService.Infrastructure.Postgres.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("departments");
        builder
            .HasKey(d => d.Id)
            .HasName("pk_departments");

        builder
            .Property(d => d.Id)
            .HasConversion(
                d => d.Value, 
                id => new DepartmentId(id))
            .HasColumnName("id");

        builder.ComplexProperty(d => d.Name, nb =>
        {
            nb.Property(n => n.Value)
                .IsRequired()
                .HasColumnName("name")
                .HasMaxLength(DepartmentName.MAXLENGHT);
        });

        builder.ComplexProperty(d => d.Depth, db =>
        {
            db.Property(d => d.Value)
                .IsRequired()
                .HasColumnName("depth");
        });

        builder.ComplexProperty(d => d.Identifier, di =>
        {
            di.Property(d => d.Value)
                .IsRequired()
                .HasColumnName("identifier");
        });

        builder.ComplexProperty(d => d.Path, dp =>
        {
            dp.Property(d => d.Value)
                .IsRequired()
                .HasColumnName("path");
        });

        builder.ComplexProperty(d => d.ParentId, pb =>
        {
            pb.Property(d => d.Value)
                .IsRequired()
                .HasColumnName("parent_id");
        });

        /*builder?.OwnsOne(d => d.Name, nb =>
        {
            nb.Property(d => d.Value)
                .HasMaxLength(150)
                .HasColumnName("name");
        });
        builder?.Navigation(d => d.Name).IsRequired();*/
    }
}