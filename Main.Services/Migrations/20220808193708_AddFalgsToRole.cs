using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Main.Services.Migrations
{
    public partial class AddFalgsToRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEditable",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabledExpiration",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Applications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Appkey = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    ActiveBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ActiveAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Descrption = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", maxLength: 300, nullable: false),
                    AreaName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UrlLink = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applications", x => x.Id);
                });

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
                    ActionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applications = table.Column<string>(type: "nvarchar(max)", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "Modules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationId = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TitleAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TitleEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Order = table.Column<int>(type: "int", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModuleId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TitleAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TitleEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRolePermission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRolePermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRolePermission_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetRolePermission_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AuditCategorys",
                columns: new[] { "ID", "ActionCode", "ActionDescription", "ActionName", "ActionNameEn", "Applications", "TableName" },
                values: new object[,]
                {
                    { 1, "AddTreatment", null, "اضافة معاملة", "Add Treatment", null, "dbo.Treatment" },
                    { 2, "EditTreatment", null, "تعديل معاملة", "Edit Treatment", null, "dbo.Treatment" },
                    { 3, "DeleteTreatment", null, "حذف معاملة", "Delete Treatment", null, "dbo.Treatment" },
                    { 4, "AddTreatmentAttachment", null, "اضافة مرفق", "Add Treatment Attachment", null, "dbo.Attachment" },
                    { 5, "EditTreatmentAttachment", null, "تعديل مرفق", "Edit Treatment Attachment", null, "dbo.Attachment" },
                    { 6, "DeleteTreatmentAttachment", null, "حذف مرفق", "Delete Treatment Attachment", null, "dbo.Attachment" },
                    { 7, "UserLogin", null, "دخول مستخدم", "User Login", null, null },
                    { 8, "UserLogout", null, "خروج مستخدم", "User Logout", null, null },
                    { 9, "ViewTreatment", null, "عرض تفاصيل معاملة", "View Treatment Details", null, "dbo.Treatment" },
                    { 10, "ViewTreatment", null, "مراجعة معاملة", "Treatment Review", null, "dbo.Treatment" },
                    { 11, "ViewTreatment", null, "اعتماد معاملة", "Treatment Approval", null, "dbo.Treatment" },
                    { 12, "ViewTreatment", null, "رفض معاملة", "Treatment Rejection", null, "dbo.Treatment" },
                    { 13, "ViewTreatment", null, "طلب تعديل بيانات معاملة", "Treatment Update Request", null, "dbo.Treatment" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRolePermission_PermissionId",
                table: "AspNetRolePermission",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRolePermission_RoleId",
                table: "AspNetRolePermission",
                column: "RoleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Applications");

            migrationBuilder.DropTable(
                name: "AspNetRolePermission");

            migrationBuilder.DropTable(
                name: "AuditCategorys");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "Modules");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropColumn(
                name: "IsEditable",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "IsEnabledExpiration",
                table: "AspNetRoles");
        }
    }
}
