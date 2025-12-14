using Microsoft.EntityFrameworkCore.Migrations;

namespace AUDANEPAD_Integrated.Migrations
{
    public partial class LookUp86 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PartnerFunding",
                table: "WP_Outputs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartnerFundingDescr",
                table: "WP_Outputs",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PartnerFunding",
                table: "WP_Outputs");

            migrationBuilder.DropColumn(
                name: "PartnerFundingDescr",
                table: "WP_Outputs");
        }
    }
}
