using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PUPalit.Migrations
{
    /// <inheritdoc />
    public partial class SetLagoonZoneNullOnDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SellerSchedules_LagoonZones_LagoonZoneId",
                table: "SellerSchedules");

            migrationBuilder.AddForeignKey(
                name: "FK_SellerSchedules_LagoonZones_LagoonZoneId",
                table: "SellerSchedules",
                column: "LagoonZoneId",
                principalTable: "LagoonZones",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SellerSchedules_LagoonZones_LagoonZoneId",
                table: "SellerSchedules");

            migrationBuilder.AddForeignKey(
                name: "FK_SellerSchedules_LagoonZones_LagoonZoneId",
                table: "SellerSchedules",
                column: "LagoonZoneId",
                principalTable: "LagoonZones",
                principalColumn: "Id");
        }
    }
}
