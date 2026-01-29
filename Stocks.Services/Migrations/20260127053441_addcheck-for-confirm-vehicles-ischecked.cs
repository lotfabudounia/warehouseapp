using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Stocks.Services.Migrations
{
    public partial class addcheckforconfirmvehiclesischecked : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isconfirm",
                table: "Vehicle",
                type: "bit",
                nullable: true);

      


        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isconfirm",
                table: "Vehicle");

            

        }
    }
}
