using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class ImagesColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.RenameColumn(
                name: "ImagePath",
                table: "Products",
                newName: "PathToDisplayImage");

            migrationBuilder.AddColumn<string>(
                name: "PathToBackgroundPicture",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PathToProfilePicture",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PathToBackgroundPicture",
                table: "RekoRings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IntroText",
                table: "Producers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PathToBackgroundPicture",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PathToProfilePicture",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PathToBackgroundPicture",
                table: "RekoRings");

            migrationBuilder.DropColumn(
                name: "IntroText",
                table: "Producers");

            migrationBuilder.RenameColumn(
                name: "PathToDisplayImage",
                table: "Products",
                newName: "ImagePath");


        }
    }
}
