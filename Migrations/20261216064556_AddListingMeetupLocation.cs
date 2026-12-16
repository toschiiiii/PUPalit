using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PUPalit.Migrations
{
    /// <inheritdoc />
    public partial class AddListingMeetupLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MeetupLocationId",
                table: "Listings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Listings_MeetupLocationId",
                table: "Listings",
                column: "MeetupLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Listings_MeetupLocations_MeetupLocationId",
                table: "Listings",
                column: "MeetupLocationId",
                principalTable: "MeetupLocations",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Listings_MeetupLocations_MeetupLocationId",
                table: "Listings");

            migrationBuilder.DropIndex(
                name: "IX_Listings_MeetupLocationId",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "MeetupLocationId",
                table: "Listings");
        }
    }
}
