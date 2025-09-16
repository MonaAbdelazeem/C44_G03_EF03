using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoSession01EfCore.Data.Migrations
{
    /// <inheritdoc />
    public partial class TestSeedByHasData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Employees",             
                columns: new[] { "Id", "Age", "DepartmentId", "Name", "Salary" },
                values: new object[] { -1, null, null, "Super", 10000.0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: -1);
        }
    }
}
