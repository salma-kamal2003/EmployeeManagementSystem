using Demo.DAL.Entities.Departments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Peresistance.Data.Configration.Departments
{
    internal class DepartmentConfigrations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(D => D.Id)
       .UseIdentityColumn(10, 10);

            builder.Property(D => D.Name)
                   .HasColumnType("varchar(50)")
                   .IsRequired();

            builder.Property(D => D.Code)
                   .HasColumnType("varchar(50)")
                   .IsRequired();

            builder.Property(D => D.LastModifiedOn)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(D => D.CreationDate)              
                   .HasDefaultValueSql("GETDATE()");    
            

            builder.HasMany(D => D.Employees)
                   .WithOne(E => E.Department)
                   .HasForeignKey(E => E.DepartmentId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
