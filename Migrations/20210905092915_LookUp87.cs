using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AUDANEPAD_Integrated.Migrations
{
    public partial class LookUp87 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WP_DispatchCycleStrategyMTP",
                columns: table => new
                {
                    Transaction_Id = table.Column<string>(nullable: false),
                    WPCycle_id = table.Column<string>(nullable: true),
                    Institutional_Id = table.Column<int>(nullable: false),
                    Directorate_Id = table.Column<int>(nullable: false),
                    FiscalYear_Id = table.Column<int>(nullable: false),
                    Period_Id = table.Column<int>(nullable: false),
                    PeriodStartDate = table.Column<DateTime>(nullable: false),
                    PeriodEndDate = table.Column<DateTime>(nullable: false),
                    StrategicMTP_Id = table.Column<int>(nullable: false),
                    TransactionDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WP_DispatchCycleStrategyMTP", x => x.Transaction_Id);
                });

            migrationBuilder.CreateTable(
                name: "WP_DispatchCycleStrategyPriority",
                columns: table => new
                {
                    Transaction_Id = table.Column<string>(nullable: false),
                    WPCycle_id = table.Column<string>(nullable: true),
                    Institutional_Id = table.Column<int>(nullable: false),
                    Directorate_Id = table.Column<int>(nullable: false),
                    FiscalYear_Id = table.Column<int>(nullable: false),
                    Period_Id = table.Column<int>(nullable: false),
                    PeriodStartDate = table.Column<DateTime>(nullable: false),
                    PeriodEndDate = table.Column<DateTime>(nullable: false),
                    StrategicPriority_Id = table.Column<int>(nullable: false),
                    TransactionDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WP_DispatchCycleStrategyPriority", x => x.Transaction_Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WP_DispatchCycleStrategyMTP");

            migrationBuilder.DropTable(
                name: "WP_DispatchCycleStrategyPriority");
        }
    }
}
