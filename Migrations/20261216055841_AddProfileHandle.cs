using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PUPalit.Migrations
{
    /// <inheritdoc />
    public partial class AddProfileHandle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProfileHandle",
                table: "AspNetUsers",
                type: "varchar(140)",
                maxLength: 140,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.Sql(@"
                UPDATE AspNetUsers
                SET ProfileHandle = LOWER(CONCAT(
                    REPLACE(REPLACE(REPLACE(REPLACE(FirstName, ' ', ''), '.', ''), '-', ''), '_', ''),
                    '.',
                    REPLACE(REPLACE(REPLACE(REPLACE(LastName, ' ', ''), '.', ''), '-', ''), '_', ''),
                    FLOOR(1000 + (RAND() * 9000))
                ))
                WHERE ProfileHandle IS NULL OR ProfileHandle = '';
            ");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ProfileHandle",
                table: "AspNetUsers",
                column: "ProfileHandle",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_ProfileHandle",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ProfileHandle",
                table: "AspNetUsers");
        }
    }
}
