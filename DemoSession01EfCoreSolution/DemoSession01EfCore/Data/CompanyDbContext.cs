
using DemoSession01EfCore.Data.Configurations;
using DemoSession01EfCore.Data.Models;
using DemoSession01EfCore.Data.Models.MtoM;
using DemoSession01EfCore.Data.Models.Views;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DemoSession01EfCore.Data
{
    //static class SqlServerTypes
    //{
    //    public static string varchar20 => "varchar(20)";
    //}
    public class CompanyDbContext:DbContext
    {
        public CompanyDbContext():base()
        {
            
        }

     
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            //optionsBuilder.UseSqlServer("Data Source=DESKTOP-4M2VPDA\\MSSQLSERVER02 ;Initial Catalog=Company;Integrated Security=True");//Old
            optionsBuilder.UseLazyLoadingProxies().UseSqlServer("Server=DESKTOP-4M2VPDA\\MSSQLSERVER02 ; Database= Company ;Trusted_Connection=True ; TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);
            //Fluent APIS For Every Model 


            //modelBuilder.ApplyConfiguration/*<Employee>*/(new EmployeeConfigurations());
            //modelBuilder.ApplyConfiguration/*<Employee>*/(new ProductConfiguration());

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            //modelBuilder.Entity<Project>()
            //            .Property(p => p.CreationDate);
            //.HasDefaultValue(DateOnly.FromDateTime(DateTime.Now));
            //.HasDefaultValueSql("GETDATE()");
            //.HasComputedColumnSql("GETDATE()");


            modelBuilder.Entity<Employee>().OwnsOne(e => e.EmpAddress, address => address.WithOwner());



            #region Work  (1 to many)

            //modelBuilder.Entity<Employee>()
            //    .HasOne(e => e.WorkDepartment)
            //    .WithMany(d=>d.Employees)
            //    .IsRequired(false)
            //    .HasForeignKey(e=>e.DepartmentId)
            //    .OnDelete(DeleteBehavior.NoAction);




            #endregion

            #region Manage




            //modelBuilder.Entity<Department>()
            //    .HasOne(d => d.Manager)
            //    .WithOne(e=> e.DepartmentToManage)
            //    .IsRequired(true)
            //    .HasForeignKey<Department>(d => d.MangerId)
            //    .OnDelete(DeleteBehavior.Cascade);

            #endregion

            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });


            // From Demoooooooooooooooooooo

            modelBuilder.Entity<DepartmentsAndEmps>()
                        .HasNoKey()
                        .ToView("DepartmentsAndEmps");

        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentCourse> StudentsCourses { get; set; }
        public DbSet<DepartmentsAndEmps> DepartmentsAndEmps { get; set; }  // Demo


    }
}
