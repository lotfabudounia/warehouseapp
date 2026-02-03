using Microsoft.EntityFrameworkCore.Migrations;

namespace Stocks.Services.Migrations
{
    public partial class add_CommiteEmpStatustable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "State",
                table: "Committee",
                newName: "CommitteeEmpStateID");

            migrationBuilder.CreateTable(
                name: "CommitteeEmpState",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommitteeEmpState", x => x.ID);
                });

            migrationBuilder.InsertData(
                table: "CommitteeEmpState",
                columns: new[] { "ID", "Name" },
                values: new object[] { 1, "حاضر" });

            migrationBuilder.InsertData(
                table: "CommitteeEmpState",
                columns: new[] { "ID", "Name" },
                values: new object[] { 2, "مهمة" });

            migrationBuilder.InsertData(
                table: "CommitteeEmpState",
                columns: new[] { "ID", "Name" },
                values: new object[] { 3, "اجازة" });

            migrationBuilder.CreateIndex(
                name: "IX_Committee_CommitteeEmpStateID",
                table: "Committee",
                column: "CommitteeEmpStateID");

            migrationBuilder.AddForeignKey(
                name: "FK_Committee_CommitteeEmpState_CommitteeEmpStateID",
                table: "Committee",
                column: "CommitteeEmpStateID",
                principalTable: "CommitteeEmpState",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Committee_CommitteeEmpState_CommitteeEmpStateID",
                table: "Committee");

            migrationBuilder.DropTable(
                name: "CommitteeEmpState");

            migrationBuilder.DropIndex(
                name: "IX_Committee_CommitteeEmpStateID",
                table: "Committee");

            migrationBuilder.RenameColumn(
                name: "CommitteeEmpStateID",
                table: "Committee",
                newName: "State");
        }
    }
}
