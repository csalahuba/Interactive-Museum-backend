using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddArtifactCoordinates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Artifacts_Beacons_BeaconId",
                table: "Artifacts");

            migrationBuilder.DropIndex(
                name: "IX_Artifacts_BeaconId",
                table: "Artifacts");

            migrationBuilder.RenameColumn(
                name: "BeaconId",
                table: "Artifacts",
                newName: "CoordinateY");

            migrationBuilder.AddColumn<int>(
                name: "CoordinateX",
                table: "Artifacts",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoordinateX",
                table: "Artifacts");

            migrationBuilder.RenameColumn(
                name: "CoordinateY",
                table: "Artifacts",
                newName: "BeaconId");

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
