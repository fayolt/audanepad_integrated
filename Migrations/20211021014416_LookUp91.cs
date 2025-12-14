using Microsoft.EntityFrameworkCore.Migrations;

namespace AUDANEPAD_Integrated.Migrations
{
    public partial class LookUp91 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WPFinalizationStatus",
                table: "WP_Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WPSendBackToWho",
                table: "WP_Tasks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WPFinalizationStatus",
                table: "WP_Tasks");

            migrationBuilder.DropColumn(
                name: "WPSendBackToWho",
                table: "WP_Tasks");
        }
    }
}
