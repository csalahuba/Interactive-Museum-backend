using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class ThirdMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FloorPlanCoordinateY",
                table: "Museums",
                newName: "FloorPlanWidthSvg");

            migrationBuilder.RenameColumn(
                name: "FloorPlanCoordinateX",
                table: "Museums",
                newName: "FloorPlanWidth");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FloorPlanHeight",
                table: "Museums");

            migrationBuilder.DropColumn(
                name: "FloorPlanHeightSvg",
                table: "Museums");

            migrationBuilder.RenameColumn(
                name: "FloorPlanWidthSvg",
                table: "Museums",
                newName: "FloorPlanCoordinateY");

            migrationBuilder.RenameColumn(
                name: "FloorPlanWidth",
                table: "Museums",
                newName: "FloorPlanCoordinateX");
        }
    }
}
