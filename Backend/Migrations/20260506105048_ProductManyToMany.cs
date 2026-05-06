using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class ProductManyToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FollowPlaceOfBusinesses_PlaceOfBusinesses_FollowGuid",
                table: "FollowPlaceOfBusinesses");

            migrationBuilder.DropForeignKey(
                name: "FK_Follows_Users_FollowedId",
                table: "Follows");

            migrationBuilder.DropForeignKey(
                name: "FK_Follows_Users_OriginGuid",
                table: "Follows");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_CategoryId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_FollowPlaceOfBusinesses_OriginGuid_FollowGuid",
                table: "FollowPlaceOfBusinesses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Follows",
                table: "Follows");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Products");

            migrationBuilder.RenameTable(
                name: "Follows",
                newName: "FollowProducers");

            migrationBuilder.RenameIndex(
                name: "IX_Follows_OriginGuid",
                table: "FollowProducers",
                newName: "IX_FollowProducers_OriginGuid");

            migrationBuilder.RenameIndex(
                name: "IX_Follows_FollowedId",
                table: "FollowProducers",
                newName: "IX_FollowProducers_FollowedId");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "Products",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FollowProducers",
                table: "FollowProducers",
                column: "FollowGuid");

            migrationBuilder.CreateTable(
                name: "CategoryProduct",
                columns: table => new
                {
                    CategoriesId = table.Column<int>(type: "int", nullable: false),
                    ProductsProductGuid = table.Column<string>(type: "nvarchar(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryProduct", x => new { x.CategoriesId, x.ProductsProductGuid });
                    table.ForeignKey(
                        name: "FK_CategoryProduct_Categories_CategoriesId",
                        column: x => x.CategoriesId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CategoryProduct_Products_ProductsProductGuid",
                        column: x => x.ProductsProductGuid,
                        principalTable: "Products",
                        principalColumn: "ProductGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FollowPlaceOfBusinesses_FollowedId",
                table: "FollowPlaceOfBusinesses",
                column: "FollowedId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowPlaceOfBusinesses_OriginGuid_FollowedId",
                table: "FollowPlaceOfBusinesses",
                columns: new[] { "OriginGuid", "FollowedId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoryProduct_ProductsProductGuid",
                table: "CategoryProduct",
                column: "ProductsProductGuid");

            migrationBuilder.AddForeignKey(
                name: "FK_FollowPlaceOfBusinesses_PlaceOfBusinesses_FollowedId",
                table: "FollowPlaceOfBusinesses",
                column: "FollowedId",
                principalTable: "PlaceOfBusinesses",
                principalColumn: "PlaceOfBusinessGuid",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FollowProducers_Users_FollowedId",
                table: "FollowProducers",
                column: "FollowedId",
                principalTable: "Users",
                principalColumn: "UserGuid",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FollowProducers_Users_OriginGuid",
                table: "FollowProducers",
                column: "OriginGuid",
                principalTable: "Users",
                principalColumn: "UserGuid",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FollowPlaceOfBusinesses_PlaceOfBusinesses_FollowedId",
                table: "FollowPlaceOfBusinesses");

            migrationBuilder.DropForeignKey(
                name: "FK_FollowProducers_Users_FollowedId",
                table: "FollowProducers");

            migrationBuilder.DropForeignKey(
                name: "FK_FollowProducers_Users_OriginGuid",
                table: "FollowProducers");

            migrationBuilder.DropTable(
                name: "CategoryProduct");

            migrationBuilder.DropIndex(
                name: "IX_FollowPlaceOfBusinesses_FollowedId",
                table: "FollowPlaceOfBusinesses");

            migrationBuilder.DropIndex(
                name: "IX_FollowPlaceOfBusinesses_OriginGuid_FollowedId",
                table: "FollowPlaceOfBusinesses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FollowProducers",
                table: "FollowProducers");

            migrationBuilder.RenameTable(
                name: "FollowProducers",
                newName: "Follows");

            migrationBuilder.RenameIndex(
                name: "IX_FollowProducers_OriginGuid",
                table: "Follows",
                newName: "IX_Follows_OriginGuid");

            migrationBuilder.RenameIndex(
                name: "IX_FollowProducers_FollowedId",
                table: "Follows",
                newName: "IX_Follows_FollowedId");

            migrationBuilder.AlterColumn<string>(
                name: "Quantity",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Follows",
                table: "Follows",
                column: "FollowGuid");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Follows_Users_FollowedId",
                table: "Follows",
                column: "FollowedId",
                principalTable: "Users",
                principalColumn: "UserGuid",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Follows_Users_OriginGuid",
                table: "Follows",
                column: "OriginGuid",
                principalTable: "Users",
                principalColumn: "UserGuid",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
