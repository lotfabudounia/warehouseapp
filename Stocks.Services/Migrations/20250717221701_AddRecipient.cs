using Microsoft.EntityFrameworkCore.Migrations;

namespace Stocks.Services.Migrations
{
    public partial class AddRecipient : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MobailRecipient",
                table: "RequestMasters",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameRecipient",
                table: "RequestMasters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalIDRecipient",
                table: "RequestMasters",
                type: "nvarchar(max)",
                nullable: true);
             
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MobailRecipient",
                table: "RequestMasters");

            migrationBuilder.DropColumn(
                name: "NameRecipient",
                table: "RequestMasters");

            migrationBuilder.DropColumn(
                name: "NationalIDRecipient",
                table: "RequestMasters"); 
        }
    }
}
