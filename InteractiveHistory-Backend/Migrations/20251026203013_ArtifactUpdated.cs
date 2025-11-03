using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class ArtifactUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Artifacts_Beacons_BeaconId",
                table: "Artifacts");

            migrationBuilder.DropTable(
                name: "Artifacts_ShortArtifactDescription");

            migrationBuilder.DropIndex(
                name: "IX_Artifacts_BeaconId",
                table: "Artifacts");

            migrationBuilder.DropColumn(
                name: "BeaconId",
                table: "Artifacts");

            migrationBuilder.AddColumn<double>(
                name: "CoordinateX",
                table: "Artifacts",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "CoordinateY",
                table: "Artifacts",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoordinateX",
                table: "Artifacts");

            migrationBuilder.DropColumn(
                name: "CoordinateY",
                table: "Artifacts");

            migrationBuilder.AddColumn<int>(
                name: "BeaconId",
                table: "Artifacts",
                type: "integer",
                nullable: true);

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

            migrationBuilder.AddForeignKey(
                name: "FK_Artifacts_Beacons_BeaconId",
                table: "Artifacts",
                column: "BeaconId",
                principalTable: "Beacons",
                principalColumn: "Id");
        }
    }
}
