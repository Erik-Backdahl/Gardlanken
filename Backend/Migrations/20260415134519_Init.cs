using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MapElements",
                columns: table => new
                {
                    MapElementGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlaceOfBusinessGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Coordinates_Latitude = table.Column<double>(type: "float", nullable: false),
                    Coordinates_Longitude = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapElements", x => x.MapElementGuid);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ContactEmails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumbers = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Addresses = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserGuid);
                });

            migrationBuilder.CreateTable(
                name: "PlaceOfBusinesses",
                columns: table => new
                {
                    BusinessGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MapElementGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Coordinates_Latitude = table.Column<double>(type: "float", nullable: false),
                    Coordinates_Longitude = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlaceOfBusinesses", x => x.BusinessGuid);
                    table.ForeignKey(
                        name: "FK_PlaceOfBusinesses_MapElements_MapElementGuid",
                        column: x => x.MapElementGuid,
                        principalTable: "MapElements",
                        principalColumn: "MapElementGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Follows",
                columns: table => new
                {
                    FollowGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OriginGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FollowedId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Follows", x => x.FollowGuid);
                    table.ForeignKey(
                        name: "FK_Follows_Users_FollowedId",
                        column: x => x.FollowedId,
                        principalTable: "Users",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Follows_Users_OriginGuid",
                        column: x => x.OriginGuid,
                        principalTable: "Users",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Producers",
                columns: table => new
                {
                    UserGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Producers", x => x.UserGuid);
                    table.ForeignKey(
                        name: "FK_Producers_Users_UserGuid",
                        column: x => x.UserGuid,
                        principalTable: "Users",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FollowPlaceOfBusiness",
                columns: table => new
                {
                    FollowGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OriginGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FollowedId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FollowPlaceOfBusiness", x => x.FollowGuid);
                    table.ForeignKey(
                        name: "FK_FollowPlaceOfBusiness_PlaceOfBusinesses_FollowedId",
                        column: x => x.FollowedId,
                        principalTable: "PlaceOfBusinesses",
                        principalColumn: "BusinessGuid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FollowPlaceOfBusiness_Users_OriginGuid",
                        column: x => x.OriginGuid,
                        principalTable: "Users",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RekoRings",
                columns: table => new
                {
                    BusinessGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NextPickup = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RekoRings", x => x.BusinessGuid);
                    table.ForeignKey(
                        name: "FK_RekoRings_PlaceOfBusinesses_BusinessGuid",
                        column: x => x.BusinessGuid,
                        principalTable: "PlaceOfBusinesses",
                        principalColumn: "BusinessGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                    PriceSek = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    InStock = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductGuid);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Producers_OwnerGuid",
                        column: x => x.OwnerGuid,
                        principalTable: "Producers",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    ReviewGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProducerGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OriginGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.ReviewGuid);
                    table.ForeignKey(
                        name: "FK_Reviews_Producers_ProducerGuid",
                        column: x => x.ProducerGuid,
                        principalTable: "Producers",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_OriginGuid",
                        column: x => x.OriginGuid,
                        principalTable: "Users",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RekoRingAdmins",
                columns: table => new
                {
                    AdminsUserGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RekoRingBusinessGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RekoRingAdmins", x => new { x.AdminsUserGuid, x.RekoRingBusinessGuid });
                    table.ForeignKey(
                        name: "FK_RekoRingAdmins_RekoRings_RekoRingBusinessGuid",
                        column: x => x.RekoRingBusinessGuid,
                        principalTable: "RekoRings",
                        principalColumn: "BusinessGuid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RekoRingAdmins_Users_AdminsUserGuid",
                        column: x => x.AdminsUserGuid,
                        principalTable: "Users",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RekoRingProducers",
                columns: table => new
                {
                    ProducersUserGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RekoRing1BusinessGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RekoRingProducers", x => new { x.ProducersUserGuid, x.RekoRing1BusinessGuid });
                    table.ForeignKey(
                        name: "FK_RekoRingProducers_Producers_ProducersUserGuid",
                        column: x => x.ProducersUserGuid,
                        principalTable: "Producers",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RekoRingProducers_RekoRings_RekoRing1BusinessGuid",
                        column: x => x.RekoRing1BusinessGuid,
                        principalTable: "RekoRings",
                        principalColumn: "BusinessGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FollowPlaceOfBusiness_FollowedId",
                table: "FollowPlaceOfBusiness",
                column: "FollowedId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowPlaceOfBusiness_OriginGuid",
                table: "FollowPlaceOfBusiness",
                column: "OriginGuid");

            migrationBuilder.CreateIndex(
                name: "IX_Follows_FollowedId",
                table: "Follows",
                column: "FollowedId");

            migrationBuilder.CreateIndex(
                name: "IX_Follows_OriginGuid",
                table: "Follows",
                column: "OriginGuid");

            migrationBuilder.CreateIndex(
                name: "IX_PlaceOfBusinesses_MapElementGuid",
                table: "PlaceOfBusinesses",
                column: "MapElementGuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_OwnerGuid",
                table: "Products",
                column: "OwnerGuid");

            migrationBuilder.CreateIndex(
                name: "IX_RekoRingAdmins_RekoRingBusinessGuid",
                table: "RekoRingAdmins",
                column: "RekoRingBusinessGuid");

            migrationBuilder.CreateIndex(
                name: "IX_RekoRingProducers_RekoRing1BusinessGuid",
                table: "RekoRingProducers",
                column: "RekoRing1BusinessGuid");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_OriginGuid",
                table: "Reviews",
                column: "OriginGuid");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ProducerGuid",
                table: "Reviews",
                column: "ProducerGuid");

            migrationBuilder.CreateIndex(
                name: "IX_Users_SubjectId",
                table: "Users",
                column: "SubjectId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FollowPlaceOfBusiness");

            migrationBuilder.DropTable(
                name: "Follows");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "RekoRingAdmins");

            migrationBuilder.DropTable(
                name: "RekoRingProducers");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "RekoRings");

            migrationBuilder.DropTable(
                name: "Producers");

            migrationBuilder.DropTable(
                name: "PlaceOfBusinesses");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "MapElements");
        }
    }
}
