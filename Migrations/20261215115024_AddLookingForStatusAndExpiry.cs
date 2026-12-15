using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PUPalit.Migrations
{
    /// <inheritdoc />
    public partial class AddLookingForStatusAndExpiry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFound",
                table: "LookingForPosts");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAt",
                table: "LookingForPosts",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "LookingForPosts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpiresAt",
                table: "LookingForPosts");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "LookingForPosts");

            migrationBuilder.AddColumn<bool>(
                name: "IsFound",
                table: "LookingForPosts",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }
    }
}
