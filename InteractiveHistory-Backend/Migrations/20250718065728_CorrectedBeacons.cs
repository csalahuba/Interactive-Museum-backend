using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class CorrectedBeacons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PowerFromOneMeter",
                table: "Beacons",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TxPower",
                table: "Beacons",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UUID",
                table: "Beacons",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PowerFromOneMeter",
                table: "Beacons");

            migrationBuilder.DropColumn(
                name: "TxPower",
                table: "Beacons");

            migrationBuilder.DropColumn(
                name: "UUID",
                table: "Beacons");
        }
    }
}
