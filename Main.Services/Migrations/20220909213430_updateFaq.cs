using Microsoft.EntityFrameworkCore.Migrations;

namespace Main.Services.Migrations
{
    public partial class updateFaq : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApplicationId",
                table: "FAQs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_FAQs_ApplicationId",
                table: "FAQs",
                column: "ApplicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_FAQs_Applications_ApplicationId",
                table: "FAQs",
                column: "ApplicationId",
                principalTable: "Applications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FAQs_Applications_ApplicationId",
                table: "FAQs");

            migrationBuilder.DropIndex(
                name: "IX_FAQs_ApplicationId",
                table: "FAQs");

            migrationBuilder.DropColumn(
                name: "ApplicationId",
                table: "FAQs");
        }
    }
}
