using DemoSession01EfCore.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DemoSession01EfCore.Data.DataSeeding
{
    public static class CompanyDbContextSeed
    {

        public static void Seed(CompanyDbContext dbContext)
        {
            //Employees
            if (!dbContext.Employees.Any(e=>e.Id>-1))
            {
                var empsData = File.ReadAllText("E:\\C44Demos\\Group Sun And Wed\\EfC\\DemoSession01EfCoreSolution\\DemoSession01EfCore\\Data\\DataSeeding\\employees.json");
                var employees = JsonSerializer.Deserialize<List<Employee>>(empsData);

                foreach (var emp in employees)
                {
                    dbContext.Employees.Add(emp);
                }
                dbContext.SaveChanges(); 
            }

            //Departments

            if (!dbContext.Departments.Any())
            {
                var deptsData = File.ReadAllText("E:\\C44Demos\\Group Sun And Wed\\EfC\\DemoSession01EfCoreSolution\\DemoSession01EfCore\\Data\\DataSeeding\\departments.json");
                var departments = JsonSerializer.Deserialize<List<Department>>(deptsData);

                foreach (var dept in departments)
                {
                    dbContext.Departments.Add(dept);
                }
                dbContext.SaveChanges();
            }

        }
    }
}
