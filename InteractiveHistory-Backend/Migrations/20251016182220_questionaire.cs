using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class questionaire : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Museums",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MuseumImages = table.Column<List<string>>(type: "text[]", nullable: true),
                    RoomNumbers = table.Column<List<int>>(type: "integer[]", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false),
                    FloorPlan = table.Column<string>(type: "text", nullable: false),
                    FloorPlanWidth = table.Column<double>(type: "double precision", nullable: false),
                    FloorPlanHeight = table.Column<double>(type: "double precision", nullable: false),
                    FloorPlanWidthSvg = table.Column<double>(type: "double precision", nullable: false),
                    FloorPlanHeightSvg = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Museums", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Beacons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MuseumId = table.Column<int>(type: "integer", nullable: false),
                    UUID = table.Column<string>(type: "text", nullable: false),
                    Major = table.Column<int>(type: "integer", nullable: false),
                    Minor = table.Column<int>(type: "integer", nullable: false),
                    TxPower = table.Column<int>(type: "integer", nullable: true),
                    PowerFromOneMeter = table.Column<int>(type: "integer", nullable: true),
                    Label = table.Column<string>(type: "text", nullable: false),
                    CoordinateX = table.Column<double>(type: "double precision", nullable: false),
                    CoordinateY = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beacons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Beacons_Museums_MuseumId",
                        column: x => x.MuseumId,
                        principalTable: "Museums",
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
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MuseumId = table.Column<int>(type: "integer", nullable: false)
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
                name: "Artifacts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Floor = table.Column<int>(type: "integer", nullable: false),
                    Room = table.Column<int>(type: "integer", nullable: false),
                    ArtifactImages = table.Column<List<string>>(type: "text[]", nullable: false),
                    MuseumId = table.Column<int>(type: "integer", nullable: true),
                    BeaconId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artifacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Artifacts_Beacons_BeaconId",
                        column: x => x.BeaconId,
                        principalTable: "Beacons",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Artifacts_Museums_MuseumId",
                        column: x => x.MuseumId,
                        principalTable: "Museums",
                        principalColumn: "Id");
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

            migrationBuilder.CreateTable(
                name: "Questions_Question",
                columns: table => new
                {
                    QuestionsId = table.Column<int>(type: "integer", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Lang = table.Column<string>(type: "text", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions_Question", x => new { x.QuestionsId, x.Id });
                    table.ForeignKey(
                        name: "FK_Questions_Question_Questions_QuestionsId",
                        column: x => x.QuestionsId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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
                name: "Artifacts_ShortArtifactDescription",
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
                    table.PrimaryKey("PK_Artifacts_ShortArtifactDescription", x => new { x.ArtifactsId, x.Id });
                    table.ForeignKey(
                        name: "FK_Artifacts_ShortArtifactDescription_Artifacts_ArtifactsId",
                        column: x => x.ArtifactsId,
                        principalTable: "Artifacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Artifacts_BeaconId",
                table: "Artifacts",
                column: "BeaconId");

            migrationBuilder.CreateIndex(
                name: "IX_Artifacts_MuseumId",
                table: "Artifacts",
                column: "MuseumId");

            migrationBuilder.CreateIndex(
                name: "IX_Beacons_MuseumId",
                table: "Beacons",
                column: "MuseumId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_MuseumId",
                table: "Questions",
                column: "MuseumId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Artifacts_ArtifactDescription");

            migrationBuilder.DropTable(
                name: "Artifacts_ArtifactName");

            migrationBuilder.DropTable(
                name: "Artifacts_Labels");

            migrationBuilder.DropTable(
                name: "Artifacts_ShortArtifactDescription");

            migrationBuilder.DropTable(
                name: "Museums_MuseumDescription");

            migrationBuilder.DropTable(
                name: "Museums_MuseumName");

            migrationBuilder.DropTable(
                name: "Questions_Labels");

            migrationBuilder.DropTable(
                name: "Questions_Question");

            migrationBuilder.DropTable(
                name: "Artifacts");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Beacons");

            migrationBuilder.DropTable(
                name: "Museums");
        }
    }
}
