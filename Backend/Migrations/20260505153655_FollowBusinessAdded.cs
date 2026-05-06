using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class FollowBusinessAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FollowPlaceOfBusinesses_PlaceOfBusinesses_FollowedId",
                table: "FollowPlaceOfBusinesses");

            migrationBuilder.DropIndex(
                name: "IX_FollowPlaceOfBusinesses_FollowedId",
                table: "FollowPlaceOfBusinesses");

            migrationBuilder.DropIndex(
                name: "IX_FollowPlaceOfBusinesses_OriginGuid",
                table: "FollowPlaceOfBusinesses");

            migrationBuilder.CreateIndex(
                name: "IX_FollowPlaceOfBusinesses_OriginGuid_FollowGuid",
                table: "FollowPlaceOfBusinesses",
                columns: new[] { "OriginGuid", "FollowGuid" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_FollowPlaceOfBusinesses_PlaceOfBusinesses_FollowGuid",
                table: "FollowPlaceOfBusinesses",
                column: "FollowGuid",
                principalTable: "PlaceOfBusinesses",
                principalColumn: "PlaceOfBusinessGuid",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FollowPlaceOfBusinesses_PlaceOfBusinesses_FollowGuid",
                table: "FollowPlaceOfBusinesses");

            migrationBuilder.DropIndex(
                name: "IX_FollowPlaceOfBusinesses_OriginGuid_FollowGuid",
                table: "FollowPlaceOfBusinesses");

            migrationBuilder.CreateIndex(
                name: "IX_FollowPlaceOfBusinesses_FollowedId",
                table: "FollowPlaceOfBusinesses",
                column: "FollowedId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowPlaceOfBusinesses_OriginGuid",
                table: "FollowPlaceOfBusinesses",
                column: "OriginGuid");

            migrationBuilder.AddForeignKey(
                name: "FK_FollowPlaceOfBusinesses_PlaceOfBusinesses_FollowedId",
                table: "FollowPlaceOfBusinesses",
                column: "FollowedId",
                principalTable: "PlaceOfBusinesses",
                principalColumn: "PlaceOfBusinessGuid",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
