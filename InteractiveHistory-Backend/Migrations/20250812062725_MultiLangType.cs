using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class MultiLangType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MuseumDescription",
                table: "Museums");

            migrationBuilder.DropColumn(
                name: "MuseumName",
                table: "Museums");

            migrationBuilder.DropColumn(
                name: "ArtifactDescription",
                table: "Artifacts");

            migrationBuilder.DropColumn(
                name: "ArtifactName",
                table: "Artifacts");

            migrationBuilder.DropColumn(
                name: "Labels",
                table: "Artifacts");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:hstore", ",,");

            migrationBuilder.CreateTable(
                name: "Artifacts_ArtifactDescription",
                columns: table => new
                {
                    ArtifactsId = table.Column<int>(type: "integer", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Lang = table.Column<string>(type: "text", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artifacts_ArtifactDescription", x => new { x.ArtifactsId, x.Id });
                    table.ForeignKey(
                        name: "FK_Artifacts_ArtifactDescription_Artifacts_ArtifactsId",
                        column: x => x.ArtifactsId,
                        principalTable: "Artifacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Artifacts_ArtifactName",
                columns: table => new
                {
                    ArtifactsId = table.Column<int>(type: "integer", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Lang = table.Column<string>(type: "text", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artifacts_ArtifactName", x => new { x.ArtifactsId, x.Id });
                    table.ForeignKey(
                        name: "FK_Artifacts_ArtifactName_Artifacts_ArtifactsId",
                        column: x => x.ArtifactsId,
                        principalTable: "Artifacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Label",
                columns: table => new
                {
                    ArtifactsId = table.Column<int>(type: "integer", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Label", x => new { x.ArtifactsId, x.Id });
                    table.ForeignKey(
                        name: "FK_Label_Artifacts_ArtifactsId",
                        column: x => x.ArtifactsId,
                        principalTable: "Artifacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Museums_MuseumDescription",
                columns: table => new
                {
                    MuseumsId = table.Column<int>(type: "integer", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Lang = table.Column<string>(type: "text", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Museums_MuseumDescription", x => new { x.MuseumsId, x.Id });
                    table.ForeignKey(
                        name: "FK_Museums_MuseumDescription_Museums_MuseumsId",
                        column: x => x.MuseumsId,
                        principalTable: "Museums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Museums_MuseumName",
                columns: table => new
                {
                    MuseumsId = table.Column<int>(type: "integer", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Lang = table.Column<string>(type: "text", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Museums_MuseumName", x => new { x.MuseumsId, x.Id });
                    table.ForeignKey(
                        name: "FK_Museums_MuseumName_Museums_MuseumsId",
                        column: x => x.MuseumsId,
                        principalTable: "Museums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Label_Texts",
                columns: table => new
                {
                    LabelArtifactsId = table.Column<int>(type: "integer", nullable: false),
                    LabelId = table.Column<int>(type: "integer", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Lang = table.Column<string>(type: "text", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Label_Texts", x => new { x.LabelArtifactsId, x.LabelId, x.Id });
                    table.ForeignKey(
                        name: "FK_Label_Texts_Label_LabelArtifactsId_LabelId",
                        columns: x => new { x.LabelArtifactsId, x.LabelId },
                        principalTable: "Label",
                        principalColumns: new[] { "ArtifactsId", "Id" },
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Artifacts_ArtifactDescription");

            migrationBuilder.DropTable(
                name: "Artifacts_ArtifactName");

            migrationBuilder.DropTable(
                name: "Label_Texts");

            migrationBuilder.DropTable(
                name: "Museums_MuseumDescription");

            migrationBuilder.DropTable(
                name: "Museums_MuseumName");

            migrationBuilder.DropTable(
                name: "Label");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:hstore", ",,");

            migrationBuilder.AddColumn<Dictionary<string, string>>(
                name: "MuseumDescription",
                table: "Museums",
                type: "hstore",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "MuseumName",
                table: "Museums",
                type: "jsonb",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Dictionary<string, string>>(
                name: "ArtifactDescription",
                table: "Artifacts",
                type: "hstore",
                nullable: false);

            migrationBuilder.AddColumn<Dictionary<string, string>>(
                name: "ArtifactName",
                table: "Artifacts",
                type: "hstore",
                nullable: false);

            migrationBuilder.AddColumn<List<Dictionary<string, string>>>(
                name: "Labels",
                table: "Artifacts",
                type: "hstore[]",
                nullable: false);
        }
    }
}
