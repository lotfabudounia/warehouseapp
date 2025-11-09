using Microsoft.EntityFrameworkCore.Migrations;

namespace Stocks.Services.Migrations
{
    public partial class AddDepartmentsinRequestMaster1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentID1",
                table: "RequestMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentID5",
                table: "RequestMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentName5",
                table: "RequestMasters",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentID1",
                table: "RequestMasters");

            migrationBuilder.DropColumn(
                name: "DepartmentID5",
                table: "RequestMasters");

            migrationBuilder.DropColumn(
                name: "DepartmentName5",
                table: "RequestMasters");
        }
    }
}
