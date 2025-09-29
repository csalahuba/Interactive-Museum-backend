using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class Questionaire : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Beacons_Museums_MuseumsId",
                table: "Beacons");

            migrationBuilder.DropIndex(
                name: "IX_Beacons_MuseumsId",
                table: "Beacons");

            migrationBuilder.DropColumn(
                name: "MuseumsId",
                table: "Beacons");

            migrationBuilder.DropColumn(
                name: "Labels",
                table: "Artifacts");

            migrationBuilder.AddColumn<int>(
                name: "MuseumId",
                table: "Beacons",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Artifacts_Labels",
                columns: table => new
                {
                    ArtifactsId = table.Column<int>(type: "integer", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Label = table.Column<string>(type: "text", nullable: false),
                    Weight = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artifacts_Labels", x => new { x.ArtifactsId, x.Id });
                    table.ForeignKey(
                        name: "FK_Artifacts_Labels_Artifacts_ArtifactsId",
                        column: x => x.ArtifactsId,
                        principalTable: "Artifacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MuseumId = table.Column<int>(type: "integer", nullable: false),
                    Question = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Museums_MuseumId",
                        column: x => x.MuseumId,
                        principalTable: "Museums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions_Labels",
                columns: table => new
                {
                    QuestionsId = table.Column<int>(type: "integer", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Label = table.Column<string>(type: "text", nullable: false),
                    Weight = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions_Labels", x => new { x.QuestionsId, x.Id });
                    table.ForeignKey(
                        name: "FK_Questions_Labels_Questions_QuestionsId",
                        column: x => x.QuestionsId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Beacons_MuseumId",
                table: "Beacons",
                column: "MuseumId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_MuseumId",
                table: "Questions",
                column: "MuseumId");

            migrationBuilder.AddForeignKey(
                name: "FK_Beacons_Museums_MuseumId",
                table: "Beacons",
                column: "MuseumId",
                principalTable: "Museums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Beacons_Museums_MuseumId",
                table: "Beacons");

            migrationBuilder.DropTable(
                name: "Artifacts_Labels");

            migrationBuilder.DropTable(
                name: "Questions_Labels");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropIndex(
                name: "IX_Beacons_MuseumId",
                table: "Beacons");

            migrationBuilder.DropColumn(
                name: "MuseumId",
                table: "Beacons");

            migrationBuilder.AddColumn<int>(
                name: "MuseumsId",
                table: "Beacons",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<List<string>>(
                name: "Labels",
                table: "Artifacts",
                type: "text[]",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_Beacons_MuseumsId",
                table: "Beacons",
                column: "MuseumsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Beacons_Museums_MuseumsId",
                table: "Beacons",
                column: "MuseumsId",
                principalTable: "Museums",
                principalColumn: "Id");
        }
    }
}
