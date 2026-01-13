using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpeedtestVisualizer.Misc.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SpeedtestResults",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeasuringTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DownstreamBps = table.Column<long>(type: "bigint", nullable: false),
                    UpstreamBps = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeedtestResults", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SpeedtestResults");
        }
    }
}
