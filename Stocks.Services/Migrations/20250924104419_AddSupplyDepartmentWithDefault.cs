using Microsoft.EntityFrameworkCore.Migrations;

namespace Stocks.Services.Migrations
{
    public partial class AddSupplyDepartmentWithDefault : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SupplyDepartmentID",
                table: "Warehouse",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "SupplyDepartmentID",
                table: "ItemsGroup",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_SupplyDepartmentID",
                table: "Warehouse",
                column: "SupplyDepartmentID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsGroup_SupplyDepartmentID",
                table: "ItemsGroup",
                column: "SupplyDepartmentID");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemsGroup_SupplyDepartments_SupplyDepartmentID",
                table: "ItemsGroup",
                column: "SupplyDepartmentID",
                principalTable: "SupplyDepartments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Warehouse_SupplyDepartments_SupplyDepartmentID",
                table: "Warehouse",
                column: "SupplyDepartmentID",
                principalTable: "SupplyDepartments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemsGroup_SupplyDepartments_SupplyDepartmentID",
                table: "ItemsGroup");

            migrationBuilder.DropForeignKey(
                name: "FK_Warehouse_SupplyDepartments_SupplyDepartmentID",
                table: "Warehouse");

            migrationBuilder.DropIndex(
                name: "IX_Warehouse_SupplyDepartmentID",
                table: "Warehouse");

            migrationBuilder.DropIndex(
                name: "IX_ItemsGroup_SupplyDepartmentID",
                table: "ItemsGroup");

            migrationBuilder.DropColumn(
                name: "SupplyDepartmentID",
                table: "Warehouse");

            migrationBuilder.DropColumn(
                name: "SupplyDepartmentID",
                table: "ItemsGroup");
        }
    }
}
