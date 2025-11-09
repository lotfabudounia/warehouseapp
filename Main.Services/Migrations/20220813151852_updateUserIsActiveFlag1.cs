using Microsoft.EntityFrameworkCore.Migrations;

namespace Main.Services.Migrations
{
    public partial class updateUserIsActiveFlag1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IaActive",
                table: "AspNetUsers",
                newName: "IsActiveUser");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsActiveUser",
                table: "AspNetUsers",
                newName: "IaActive");
        }
    }
}
