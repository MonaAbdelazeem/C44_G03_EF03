using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoSession01EfCore.Data.Migrations
{
    /// <inheritdoc />
    public partial class TestView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"create view DepartmentsAndEmps
                                  with encryption ,schemabinding
                                  as
                                      select  D.DepartmentId , D.Name as 'DepartmentName' , E.Name as 'EmployeeName'
                                  	from dbo.Departments D left outer join dbo.Employees E
                                  	on D.DepartmentId = E.DepartmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"drop view DepartmentsAndEmps");

        }
    }
}
