using Microsoft.EntityFrameworkCore.Migrations;

namespace Stocks.Services.Migrations
{
    public partial class AddGroupIDToRequestMaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GroupID",
                table: "RequestMasters",
                type: "int",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.CreateIndex(
                name: "IX_RequestMasters_GroupID",
                table: "RequestMasters",
                column: "GroupID");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestMasters_ItemsGroup_GroupID",
                table: "RequestMasters",
                column: "GroupID",
                principalTable: "ItemsGroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestMasters_ItemsGroup_GroupID",
                table: "RequestMasters");

            migrationBuilder.DropIndex(
                name: "IX_RequestMasters_GroupID",
                table: "RequestMasters");

            migrationBuilder.DropColumn(
                name: "GroupID",
                table: "RequestMasters");
        }
    }
}
