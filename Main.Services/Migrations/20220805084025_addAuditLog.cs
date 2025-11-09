using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Main.Services.Migrations
{
    public partial class addAuditLog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditCategorys",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TableName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditCategorys", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AuditCategoryID = table.Column<byte>(type: "tinyint", nullable: false),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ComputerUserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IPAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Browser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    URL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentID = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.ID);
                });

            migrationBuilder.InsertData(
                table: "AuditCategorys",
                columns: new[] { "ID", "ActionCode", "ActionDescription", "ActionName", "ActionNameEn", "TableName" },
                values: new object[,]
                {
                    { 1, "AddTreatment", null, "اضافة معاملة", "Add Treatment", "dbo.Treatment" },
                    { 2, "EditTreatment", null, "تعديل معاملة", "Edit Treatment", "dbo.Treatment" },
                    { 3, "DeleteTreatment", null, "حذف معاملة", "Delete Treatment", "dbo.Treatment" },
                    { 4, "AddTreatmentAttachment", null, "اضافة مرفق", "Add Treatment Attachment", "dbo.Attachment" },
                    { 5, "EditTreatmentAttachment", null, "تعديل مرفق", "Edit Treatment Attachment", "dbo.Attachment" },
                    { 6, "DeleteTreatmentAttachment", null, "حذف مرفق", "Delete Treatment Attachment", "dbo.Attachment" },
                    { 7, "UserLogin", null, "دخول مستخدم", "User Login", null },
                    { 8, "UserLogout", null, "خروج مستخدم", "User Logout", null },
                    { 9, "ViewTreatment", null, "عرض تفاصيل معاملة", "View Treatment Details", "dbo.Treatment" },
                    { 10, "ViewTreatment", null, "مراجعة معاملة", "Treatment Review", "dbo.Treatment" },
                    { 11, "ViewTreatment", null, "اعتماد معاملة", "Treatment Approval", "dbo.Treatment" },
                    { 12, "ViewTreatment", null, "رفض معاملة", "Treatment Rejection", "dbo.Treatment" },
                    { 13, "ViewTreatment", null, "طلب تعديل بيانات معاملة", "Treatment Update Request", "dbo.Treatment" }
                });

            migrationBuilder.UpdateData(
                table: "LKExternalUnits",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameEn",
                value: "dbo.Treatment");

            migrationBuilder.UpdateData(
                table: "LKUnits",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "NameEn" },
                values: new object[] { "dbo.Treatment", "dbo.Treatment" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditCategorys");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.UpdateData(
                table: "LKExternalUnits",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameEn",
                value: "الإدارة العامة للشرطة");

            migrationBuilder.UpdateData(
                table: "LKUnits",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "NameEn" },
                values: new object[] { "الإدارة العامة للشرطة", "الإدارة العامة للشرطة" });
        }
    }
}
