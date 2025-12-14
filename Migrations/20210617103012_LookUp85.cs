using Microsoft.EntityFrameworkCore.Migrations;

namespace AUDANEPAD_Integrated.Migrations
{
    public partial class LookUp85 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AUDAAdmin",
                table: "WP_Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Director",
                table: "WP_Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Division",
                table: "WP_Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DivisionHead",
                table: "WP_Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ERP",
                table: "WP_Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Finance",
                table: "WP_Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NEPADStaff",
                table: "WP_Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OCEO",
                table: "WP_Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PIPD",
                table: "WP_Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Procurement",
                table: "WP_Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SysAdmin",
                table: "WP_Tasks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AUDAAdmin",
                table: "WP_Tasks");

            migrationBuilder.DropColumn(
                name: "Director",
                table: "WP_Tasks");

            migrationBuilder.DropColumn(
                name: "Division",
                table: "WP_Tasks");

            migrationBuilder.DropColumn(
                name: "DivisionHead",
                table: "WP_Tasks");

            migrationBuilder.DropColumn(
                name: "ERP",
                table: "WP_Tasks");

            migrationBuilder.DropColumn(
                name: "Finance",
                table: "WP_Tasks");

            migrationBuilder.DropColumn(
                name: "NEPADStaff",
                table: "WP_Tasks");

            migrationBuilder.DropColumn(
                name: "OCEO",
                table: "WP_Tasks");

            migrationBuilder.DropColumn(
                name: "PIPD",
                table: "WP_Tasks");

            migrationBuilder.DropColumn(
                name: "Procurement",
                table: "WP_Tasks");

            migrationBuilder.DropColumn(
                name: "SysAdmin",
                table: "WP_Tasks");
        }
    }
}
