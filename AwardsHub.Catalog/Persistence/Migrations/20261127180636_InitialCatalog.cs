using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AwardsHub.Catalog.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261127180636_InitialCatalog : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "catalog");

        migrationBuilder.CreateTable(
            name: "ceremony",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                slug = table.Column<string>(type: "text", nullable: false),
                domain = table.Column<string>(type: "text", nullable: true),
                venue = table.Column<string>(type: "text", nullable: true),
                official_site = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ceremony", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "external_link",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                entity_type = table.Column<string>(type: "text", nullable: false),
                entity_id = table.Column<Guid>(type: "uuid", nullable: false),
                source = table.Column<string>(type: "text", nullable: false),
                external_id = table.Column<string>(type: "text", nullable: false),
                url = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_external_link", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "person",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                type = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_person", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "work",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "text", nullable: false),
                title = table.Column<string>(type: "text", nullable: false),
                year = table.Column<int>(type: "integer", nullable: true),
                original_title = table.Column<string>(type: "text", nullable: true),
                short_description = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_work", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "edition",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                ceremony_id = table.Column<Guid>(type: "uuid", nullable: false),
                year = table.Column<int>(type: "integer", nullable: false),
                starts_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                status = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_edition", x => x.id);
                table.ForeignKey(
                    name: "FK_edition_ceremony_ceremony_id",
                    column: x => x.ceremony_id,
                    principalSchema: "catalog",
                    principalTable: "ceremony",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "category",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                edition_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                expected_nominee_type = table.Column<string>(type: "text", nullable: false),
                sort_order = table.Column<int>(type: "integer", nullable: false),
                canonical_category_id = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_category", x => x.id);
                table.ForeignKey(
                    name: "FK_category_edition_edition_id",
                    column: x => x.edition_id,
                    principalSchema: "catalog",
                    principalTable: "edition",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "nomination",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                category_id = table.Column<Guid>(type: "uuid", nullable: false),
                is_winner = table.Column<bool>(type: "boolean", nullable: false),
                status = table.Column<string>(type: "text", nullable: false),
                note = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_nomination", x => x.id);
                table.ForeignKey(
                    name: "FK_nomination_category_category_id",
                    column: x => x.category_id,
                    principalSchema: "catalog",
                    principalTable: "category",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "nomination_participant",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                nomination_id = table.Column<Guid>(type: "uuid", nullable: false),
                person_id = table.Column<Guid>(type: "uuid", nullable: true),
                work_id = table.Column<Guid>(type: "uuid", nullable: true),
                role = table.Column<string>(type: "text", nullable: false),
                sort_order = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_nomination_participant", x => x.id);
                table.CheckConstraint("ck_nomination_participant_person_or_work", "(person_id IS NOT NULL AND work_id IS NULL) OR (person_id IS NULL AND work_id IS NOT NULL)");
                table.ForeignKey(
                    name: "FK_nomination_participant_nomination_nomination_id",
                    column: x => x.nomination_id,
                    principalSchema: "catalog",
                    principalTable: "nomination",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_nomination_participant_person_person_id",
                    column: x => x.person_id,
                    principalSchema: "catalog",
                    principalTable: "person",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "FK_nomination_participant_work_work_id",
                    column: x => x.work_id,
                    principalSchema: "catalog",
                    principalTable: "work",
                    principalColumn: "id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_category_edition_id",
            schema: "catalog",
            table: "category",
            column: "edition_id");

        migrationBuilder.CreateIndex(
            name: "IX_ceremony_slug",
            schema: "catalog",
            table: "ceremony",
            column: "slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_edition_ceremony_id_year",
            schema: "catalog",
            table: "edition",
            columns: new[] { "ceremony_id", "year" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_external_link_source_external_id",
            schema: "catalog",
            table: "external_link",
            columns: new[] { "source", "external_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_nomination_category_id",
            schema: "catalog",
            table: "nomination",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "IX_nomination_participant_nomination_id",
            schema: "catalog",
            table: "nomination_participant",
            column: "nomination_id");

        migrationBuilder.CreateIndex(
            name: "IX_nomination_participant_person_id",
            schema: "catalog",
            table: "nomination_participant",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "IX_nomination_participant_work_id",
            schema: "catalog",
            table: "nomination_participant",
            column: "work_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "external_link",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "nomination_participant",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "nomination",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "person",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "work",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "category",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "edition",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "ceremony",
            schema: "catalog");
    }
}
