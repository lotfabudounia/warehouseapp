using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Main.Services.Migrations
{
    public partial class UpdateonPermission1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "Guid",
                table: "Permissions",
                type: "uniqueidentifier",
                maxLength: 400,
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Guid",
                table: "Permissions");
        }
    }
}
