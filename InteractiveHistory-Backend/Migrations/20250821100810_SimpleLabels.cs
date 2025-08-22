using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class SimpleLabels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Label_Texts");

            migrationBuilder.DropTable(
                name: "Label");

            migrationBuilder.AddColumn<List<string>>(
                name: "Labels",
                table: "Artifacts",
                type: "text[]",
                nullable: false,
                defaultValue: new List<string>());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Labels",
                table: "Artifacts");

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
    }
}
