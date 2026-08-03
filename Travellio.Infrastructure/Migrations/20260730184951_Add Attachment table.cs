using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Travellio.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAttachmenttable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "attachments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    accommodation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    transportation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    activity_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_attachments", x => x.id);
                    table.CheckConstraint("ck_attachment_exactly_one_owner", "(accommodation_id IS NOT NULL)::int + (transportation_id IS NOT NULL)::int + (activity_id IS NOT NULL)::int = 1");
                    table.ForeignKey(
                        name: "fk_attachments_accommodations_accommodation_id",
                        column: x => x.accommodation_id,
                        principalTable: "accommodations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_attachments_activities_activity_id",
                        column: x => x.activity_id,
                        principalTable: "activities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_attachments_transportations_transportation_id",
                        column: x => x.transportation_id,
                        principalTable: "transportations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_attachments_accommodation_id",
                table: "attachments",
                column: "accommodation_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_attachments_activity_id",
                table: "attachments",
                column: "activity_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_attachments_transportation_id",
                table: "attachments",
                column: "transportation_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "attachments");
        }
    }
}
