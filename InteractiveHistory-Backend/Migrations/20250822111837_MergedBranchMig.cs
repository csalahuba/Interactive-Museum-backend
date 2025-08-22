using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class MergedBranchMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FloorPlan",
                table: "Museums",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "FloorPlanHeight",
                table: "Museums",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "FloorPlanHeightSvg",
                table: "Museums",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "FloorPlanWidth",
                table: "Museums",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "FloorPlanWidthSvg",
                table: "Museums",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "CoordinateX",
                table: "Beacons",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "CoordinateY",
                table: "Beacons",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FloorPlan",
                table: "Museums");

            migrationBuilder.DropColumn(
                name: "FloorPlanHeight",
                table: "Museums");

            migrationBuilder.DropColumn(
                name: "FloorPlanHeightSvg",
                table: "Museums");

            migrationBuilder.DropColumn(
                name: "FloorPlanWidth",
                table: "Museums");

            migrationBuilder.DropColumn(
                name: "FloorPlanWidthSvg",
                table: "Museums");

            migrationBuilder.DropColumn(
                name: "CoordinateX",
                table: "Beacons");

            migrationBuilder.DropColumn(
                name: "CoordinateY",
                table: "Beacons");
        }
    }
}
