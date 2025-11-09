using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Main.Services.Migrations
{
    public partial class UpdateOnItems : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "HierarchyItems",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDate",
                table: "HierarchyItems",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "HierarchyItems",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "HierarchyItems",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "HierarchyItems",
                type: "int",
                maxLength: 200,
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HierarchyItems");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "HierarchyItems");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "HierarchyItems");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "HierarchyItems");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "HierarchyItems");
        }
    }
}
