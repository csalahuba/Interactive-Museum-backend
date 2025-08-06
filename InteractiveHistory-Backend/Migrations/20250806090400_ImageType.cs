using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class ImageType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<List<string>>(
                name: "MuseumImages",
                table: "Museums",
                type: "text[]",
                nullable: true,
                oldClrType: typeof(List<byte[]>),
                oldType: "bytea[]",
                oldNullable: true);

            migrationBuilder.AlterColumn<List<string>>(
                name: "ArtifactImages",
                table: "Artifacts",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(List<byte[]>),
                oldType: "bytea[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<List<byte[]>>(
                name: "MuseumImages",
                table: "Museums",
                type: "bytea[]",
                nullable: true,
                oldClrType: typeof(List<string>),
                oldType: "text[]",
                oldNullable: true);

            migrationBuilder.AlterColumn<List<byte[]>>(
                name: "ArtifactImages",
                table: "Artifacts",
                type: "bytea[]",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]");
        }
    }
}
