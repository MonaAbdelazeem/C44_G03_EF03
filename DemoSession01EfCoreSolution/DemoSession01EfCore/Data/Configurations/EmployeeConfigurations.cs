using DemoSession01EfCore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DemoSession01EfCore.Data.Configurations
{
    internal class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
    {
        void IEntityTypeConfiguration<Employee>.Configure(EntityTypeBuilder<Employee> builder)
        {



            //Shadow Property : Not In Your .Net Class But Will Be In The Table
            //builder.Property<string>("Address"); //Address Not In Model  & Will Be In The Table
                                                 //entityBuilder.Property(nameof(Employee.Name));//nameof
            builder.Property(p => p.Name)//Lambda ex
                                               .HasColumnType("varchar")
                                               .HasMaxLength(40)
                                               .IsRequired();



           builder
                 .HasOne(e => e.DepartmentToManage)
                 .WithOne(d => d.Manager)
                 .IsRequired(true)
                 .HasForeignKey<Department>(d => d.MangerId)
                 .OnDelete(DeleteBehavior.Cascade);


            builder.HasData(new Employee() { Id = -1 ,  Name ="Super" ,Salary=10_000});
        }
    }
}
