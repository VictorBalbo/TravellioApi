using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Travellio.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAirporttimezone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "time_zone",
                table: "airports",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "time_zone",
                table: "airports");
        }
    }
}
