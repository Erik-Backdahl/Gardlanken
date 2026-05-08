using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceCoordinate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Coordinates_Latitude",
                table: "PlaceOfBusinesses");

            migrationBuilder.DropColumn(
                name: "Coordinates_Longitude",
                table: "PlaceOfBusinesses");

            migrationBuilder.DropColumn(
                name: "Location_Latitude",
                table: "MapElements");

            migrationBuilder.DropColumn(
                name: "Location_Longitude",
                table: "MapElements");

            migrationBuilder.AddColumn<Point>(
                name: "Coordinates",
                table: "PlaceOfBusinesses",
                type: "geography",
                nullable: true);

            migrationBuilder.AddColumn<Point>(
                name: "Location",
                table: "MapElements",
                type: "geography",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Coordinates",
                table: "PlaceOfBusinesses");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "MapElements");

            migrationBuilder.AddColumn<double>(
                name: "Coordinates_Latitude",
                table: "PlaceOfBusinesses",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Coordinates_Longitude",
                table: "PlaceOfBusinesses",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Location_Latitude",
                table: "MapElements",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Location_Longitude",
                table: "MapElements",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
