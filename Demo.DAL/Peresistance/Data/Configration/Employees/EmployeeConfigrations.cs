using Demo.DAL.CommonThings.Enums;
using Demo.DAL.Entities.Employees;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Peresistance.Data.Configration.Employees
{
    public class EmployeeConfigrations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(E => E.Name).HasColumnType("varchar(50)").IsRequired();

            builder.Property(E => E.Address).HasColumnType("varchar(100)");

            builder.Property(E => E.Salary).HasColumnType("decimal(8,2)");

            builder.Property(E => E.CreatedOn).HasDefaultValueSql("GETUTCDATE()");

            builder.Property(E => E.Email).IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");

            builder.Property(E => E.Gender).HasConversion(
                (gender) => gender.ToString(),
                (gender) => (Gender) Enum.Parse(typeof(Gender) , gender)
                );

            builder.Property(E => E.EmployeeType).HasConversion(
                (employeeType) => employeeType.ToString(),
                (employeeType) => (EmployeeType)Enum.Parse(typeof(EmployeeType), employeeType)
                );
        }
    }
}
