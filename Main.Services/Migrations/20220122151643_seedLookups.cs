using Microsoft.EntityFrameworkCore.Migrations;

namespace Main.Services.Migrations
{
    public partial class seedLookups : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "HierarchyItems",
                columns: new[] { "Id", "IsActive", "Name", "NameEn", "ParantId", "TypeId" },
                values: new object[,]
                {
                    { 1, true, "القيادة العامة", "القيادة العامة", 0, 1 },
                    { 2, true, "ادارة المصنفات", "ادارة المصنفات", 1, 1 },
                    { 3, true, "ادارة النظم", "ادارة النظم", 1, 1 },
                    { 4, true, "ادارة الافراد", "ادارة الافراد", 1, 1 },
                    { 5, true, "فرع تقنية المعلومات", "فرع تقنية المعلومات", 3, 1 },
                    { 6, true, "فرع التعبئه", "فرع التعبئه", 0, 4 },
                    { 7, true, "فرع المصنفات", "فرع المصنفات", 0, 2 },
                    { 8, true, "فرع رقم 3", "فرع رقم 3", 0, 2 }
                });

            migrationBuilder.InsertData(
                table: "LKUnits",
                columns: new[] { "Id", "Name", "NameEn", "Order" },
                values: new object[,]
                {
                    { 1, "الادارة العامة", "الادارة العامة", 1 },
                    { 2, "الإدارة العامة للسجون", "الإدارة العامة للسجون", 2 },
                    { 3, "الإدارة العامة للشرطة", "الإدارة العامة للشرطة", 3 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "LKUnits",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LKUnits",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LKUnits",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
