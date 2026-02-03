using Microsoft.EntityFrameworkCore.Migrations;

namespace Stocks.Services.Migrations
{
    public partial class add_state_to_CommitteesApproval : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsNotSign",
                table: "ApproveMovementComitPaths",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ResonNotSign",
                table: "ApproveMovementComitPaths",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsNotSign",
                table: "ApproveMovementComitPaths");

            migrationBuilder.DropColumn(
                name: "ResonNotSign",
                table: "ApproveMovementComitPaths");
        }
    }
}
