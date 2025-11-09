using Microsoft.EntityFrameworkCore.Migrations;

namespace Stocks.Services.Migrations
{
    public partial class AddDepartmentsinRequestMaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentID2",
                table: "RequestMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentID3",
                table: "RequestMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentID4",
                table: "RequestMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentName1",
                table: "RequestMasters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentName2",
                table: "RequestMasters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentName3",
                table: "RequestMasters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentName4",
                table: "RequestMasters",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentID2",
                table: "RequestMasters");

            migrationBuilder.DropColumn(
                name: "DepartmentID3",
                table: "RequestMasters");

            migrationBuilder.DropColumn(
                name: "DepartmentID4",
                table: "RequestMasters");

            migrationBuilder.DropColumn(
                name: "DepartmentName1",
                table: "RequestMasters");

            migrationBuilder.DropColumn(
                name: "DepartmentName2",
                table: "RequestMasters");

            migrationBuilder.DropColumn(
                name: "DepartmentName3",
                table: "RequestMasters");

            migrationBuilder.DropColumn(
                name: "DepartmentName4",
                table: "RequestMasters");
        }
    }
}
