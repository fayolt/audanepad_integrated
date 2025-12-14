using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AUDANEPAD_Integrated.Migrations
{
    public partial class LookUp94 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WP_ProcurementConcept",
                columns: table => new
                {
                    Transaction_Id = table.Column<string>(nullable: false),
                    WPMainRecord_id = table.Column<string>(nullable: true),
                    WPProcurement_Id = table.Column<string>(nullable: true),
                    WPProcurement_Background = table.Column<string>(nullable: true),
                    WPProcurement_ProjectDesign = table.Column<string>(nullable: true),
                    WPProcurement_Justification = table.Column<string>(nullable: true),
                    WPProcurement_Objectives = table.Column<string>(nullable: true),
                    WPProcurement_Deliverables = table.Column<string>(nullable: true),
                    WPProcurement_ImplementationPlan = table.Column<string>(nullable: true),
                    TransactionDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WP_ProcurementConcept", x => x.Transaction_Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WP_ProcurementConcept");
        }
    }
}
