using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PUPalit.Migrations
{
    /// <inheritdoc />
    public partial class AddSellerSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "SellingTodayDate",
                table: "SellerProfiles",
                type: "date",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SellerSchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    SellerProfileId = table.Column<int>(type: "int", nullable: false),
                    Day = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time(6)", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time(6)", nullable: false),
                    LagoonZoneId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellerSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SellerSchedules_LagoonZones_LagoonZoneId",
                        column: x => x.LagoonZoneId,
                        principalTable: "LagoonZones",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SellerSchedules_SellerProfiles_SellerProfileId",
                        column: x => x.SellerProfileId,
                        principalTable: "SellerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSchedules_LagoonZoneId",
                table: "SellerSchedules",
                column: "LagoonZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSchedules_SellerProfileId",
                table: "SellerSchedules",
                column: "SellerProfileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SellerSchedules");

            migrationBuilder.DropColumn(
                name: "SellingTodayDate",
                table: "SellerProfiles");
        }
    }
}
