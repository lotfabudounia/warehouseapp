using Microsoft.EntityFrameworkCore.Migrations;

namespace Main.Services.Migrations
{
    public partial class UpdateSite2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeleteNotes",
                table: "HierarchyItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DeletedByAdmin",
                table: "HierarchyItems",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeleteNotes",
                table: "HierarchyItems");

            migrationBuilder.DropColumn(
                name: "DeletedByAdmin",
                table: "HierarchyItems");
        }
    }
}
