using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class CardinalDir : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "FloorPlanRotation",
                table: "Museums",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "isInteractive",
                table: "Museums",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FloorPlanRotation",
                table: "Museums");

            migrationBuilder.DropColumn(
                name: "isInteractive",
                table: "Museums");
        }
    }
}
