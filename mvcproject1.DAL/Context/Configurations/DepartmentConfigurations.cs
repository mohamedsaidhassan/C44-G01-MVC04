using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using mvcproject1.DAL.Entities;

namespace mvcproject1.DAL.Context.Configurations
{
    internal class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");

            builder.Property(d => d.Id)
                .UseIdentityColumn(10, 10);

            builder.Property(d => d.Name)
                .IsRequired(true)
                .HasMaxLength(50)
                .HasColumnType("varchar");

            builder.Property(d => d.Description)
                .IsRequired(true)
                .HasMaxLength(100)
                .HasColumnType("varchar");

            builder.Property(d => d.code)
                .IsRequired(true)
                .HasMaxLength(50)
                .HasColumnType("varchar");

            builder.Property(x => x.createdOn)
                .HasDefaultValueSql("GETDATE()");


        }

    }
}
