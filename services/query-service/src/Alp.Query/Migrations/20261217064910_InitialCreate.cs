using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Alp.Query.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "audit_event_projection",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Environment = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ActorId = table.Column<string>(type: "text", nullable: true),
                    Action = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ResourceType = table.Column<string>(type: "text", nullable: true),
                    ResourceId = table.Column<string>(type: "text", nullable: true),
                    Outcome = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CorrelationId = table.Column<string>(type: "text", nullable: true),
                    PayloadJson = table.Column<string>(type: "jsonb", nullable: false),
                    ProjectedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_audit_event_projection", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "projection_offsets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ConsumerName = table.Column<string>(type: "text", nullable: false),
                    LastMessageId = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_projection_offsets", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_audit_event_projection_Action",
                table: "audit_event_projection",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_audit_event_projection_ActorId",
                table: "audit_event_projection",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_audit_event_projection_CorrelationId",
                table: "audit_event_projection",
                column: "CorrelationId");

            migrationBuilder.CreateIndex(
                name: "IX_audit_event_projection_ProjectId_OccurredAt",
                table: "audit_event_projection",
                columns: new[] { "ProjectId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_audit_event_projection_ResourceType_ResourceId",
                table: "audit_event_projection",
                columns: new[] { "ResourceType", "ResourceId" });

            migrationBuilder.CreateIndex(
                name: "IX_projection_offsets_ConsumerName",
                table: "projection_offsets",
                column: "ConsumerName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "audit_event_projection");

            migrationBuilder.DropTable(
                name: "projection_offsets");
        }
    }
}
