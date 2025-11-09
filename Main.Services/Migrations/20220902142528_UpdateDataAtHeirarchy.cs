using Microsoft.EntityFrameworkCore.Migrations;

namespace Main.Services.Migrations
{
    public partial class UpdateDataAtHeirarchy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameEn",
                value: "General Command");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameEn",
                value: "Workbook Management");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameEn",
                value: "Systems Management");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameEn",
                value: "Department of Human Resources");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameEn",
                value: "Information Technology Branch");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameEn",
                value: "Packing Branch");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "NameEn",
                value: "Works branch");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "NameEn",
                value: "Branch No. 3");

            migrationBuilder.UpdateData(
                table: "LKExternalUnits",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameEn",
                value: "Civil Defense");

            migrationBuilder.UpdateData(
                table: "LKExternalUnits",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameEn",
                value: "Ambulance");

            migrationBuilder.UpdateData(
                table: "LKExternalUnits",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameEn",
                value: "Police");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameEn",
                value: "القيادة العامة");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameEn",
                value: "ادارة المصنفات");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameEn",
                value: "ادارة النظم");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameEn",
                value: "ادارة الافراد");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameEn",
                value: "فرع تقنية المعلومات");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameEn",
                value: "فرع التعبئه");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "NameEn",
                value: "فرع المصنفات");

            migrationBuilder.UpdateData(
                table: "HierarchyItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "NameEn",
                value: "فرع رقم 3");

            migrationBuilder.UpdateData(
                table: "LKExternalUnits",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameEn",
                value: "الادارة العامة");

            migrationBuilder.UpdateData(
                table: "LKExternalUnits",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameEn",
                value: "الإدارة العامة للسجون");

            migrationBuilder.UpdateData(
                table: "LKExternalUnits",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameEn",
                value: "الإدارة العامة للشرطة");
        }
    }
}
