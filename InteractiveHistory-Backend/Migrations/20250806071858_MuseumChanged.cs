using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InteractiveHistory_Backend.Migrations
{
    /// <inheritdoc />
    public partial class MuseumChanged : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Language",
                table: "Museums");

            migrationBuilder.DropColumn(
                name: "Language",
                table: "Artifacts");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:hstore", ",,");

            migrationBuilder.Sql(
                @"ALTER TABLE ""Museums"" 
          ALTER COLUMN ""MuseumName"" TYPE jsonb USING ""MuseumName""::jsonb;");

            migrationBuilder.Sql(
                @"ALTER TABLE ""Museums"" 
          ALTER COLUMN ""MuseumDescription"" TYPE hstore USING ""MuseumDescription""::hstore;");

            migrationBuilder.Sql(
                @"ALTER TABLE ""Artifacts"" 
          ALTER COLUMN ""Labels"" TYPE hstore[] USING ""Labels""::hstore[];");

            migrationBuilder.Sql(
                @"ALTER TABLE ""Artifacts"" 
          ALTER COLUMN ""ArtifactName"" TYPE hstore USING ""ArtifactName""::hstore;");

            migrationBuilder.Sql(
                @"ALTER TABLE ""Artifacts"" 
          ALTER COLUMN ""ArtifactDescription"" TYPE hstore USING ""ArtifactDescription""::hstore;");
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:hstore", ",,");

            migrationBuilder.Sql(
                @"ALTER TABLE ""Museums"" 
          ALTER COLUMN ""MuseumName"" TYPE text USING ""MuseumName""::text;");

            migrationBuilder.Sql(
                @"ALTER TABLE ""Museums"" 
          ALTER COLUMN ""MuseumDescription"" TYPE text USING ""MuseumDescription""::text;");

            migrationBuilder.Sql(
                @"ALTER TABLE ""Artifacts"" 
          ALTER COLUMN ""Labels"" TYPE text[] USING ""Labels""::text[];");

            migrationBuilder.Sql(
                @"ALTER TABLE ""Artifacts"" 
          ALTER COLUMN ""ArtifactName"" TYPE text USING ""ArtifactName""::text;");

            migrationBuilder.Sql(
                @"ALTER TABLE ""Artifacts"" 
          ALTER COLUMN ""ArtifactDescription"" TYPE text USING ""ArtifactDescription""::text;");

            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "Museums",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "Artifacts",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

    }
}
