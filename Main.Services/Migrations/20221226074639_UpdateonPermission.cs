using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Main.Services.Migrations
{
    public partial class UpdateonPermission : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ModuleGuid",
                table: "Permissions",
                type: "uniqueidentifier",
                maxLength: 300,
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "AppGuid",
                table: "Modules",
                type: "uniqueidentifier",
                maxLength: 300,
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "Guid",
                table: "Modules",
                type: "uniqueidentifier",
                maxLength: 350,
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModuleGuid",
                table: "Permissions");

            migrationBuilder.DropColumn(
                name: "AppGuid",
                table: "Modules");

            migrationBuilder.DropColumn(
                name: "Guid",
                table: "Modules");
        }
    }
}
