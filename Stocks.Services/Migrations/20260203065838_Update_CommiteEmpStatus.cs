using Microsoft.EntityFrameworkCore.Migrations;

namespace Stocks.Services.Migrations
{
    public partial class Update_CommiteEmpStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CommitteeEmpState",
                keyColumn: "ID",
                keyValue: 3,
                column: "Name",
                value: "اجازة");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CommitteeEmpState",
                keyColumn: "ID",
                keyValue: 3,
                column: "Name",
                value: "غياب");
        }
    }
}
