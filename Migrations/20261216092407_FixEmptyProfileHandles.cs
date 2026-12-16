using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PUPalit.Migrations
{
    /// <inheritdoc />
    public partial class FixEmptyProfileHandles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
