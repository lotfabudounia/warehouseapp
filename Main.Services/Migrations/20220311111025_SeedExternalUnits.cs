using Microsoft.EntityFrameworkCore.Migrations;

namespace Main.Services.Migrations
{
    public partial class SeedExternalUnits : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "LKExternalUnits",
                columns: new[] { "Id", "Name", "NameEn", "Order" },
                values: new object[] { 1, "الدفاع المدني", "الادارة العامة", 1 });

            migrationBuilder.InsertData(
                table: "LKExternalUnits",
                columns: new[] { "Id", "Name", "NameEn", "Order" },
                values: new object[] { 2, "الاسعاف", "الإدارة العامة للسجون", 2 });

            migrationBuilder.InsertData(
                table: "LKExternalUnits",
                columns: new[] { "Id", "Name", "NameEn", "Order" },
                values: new object[] { 3, "الشرطة", "الإدارة العامة للشرطة", 3 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "LKExternalUnits",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LKExternalUnits",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LKExternalUnits",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
