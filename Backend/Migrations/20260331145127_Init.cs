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
                name: "FollowableEntities",
                columns: table => new
                {
                    EntityGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Coordinates_Latitude = table.Column<double>(type: "float", nullable: false),
                    Coordinates_Longitude = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FollowableEntities", x => x.EntityGuid);
                });

            migrationBuilder.CreateTable(
                name: "MapElements",
                columns: table => new
                {
                    MapElementGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlaceOfBusinessGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Location_Latitude = table.Column<double>(type: "float", nullable: false),
                    Location_Longitude = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapElements", x => x.MapElementGuid);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    EntityGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.EntityGuid);
                    table.ForeignKey(
                        name: "FK_Customers_FollowableEntities_EntityGuid",
                        column: x => x.EntityGuid,
                        principalTable: "FollowableEntities",
                        principalColumn: "EntityGuid",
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
                        name: "FK_Follows_FollowableEntities_FollowedId",
                        column: x => x.FollowedId,
                        principalTable: "FollowableEntities",
                        principalColumn: "EntityGuid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Follows_FollowableEntities_OriginGuid",
                        column: x => x.OriginGuid,
                        principalTable: "FollowableEntities",
                        principalColumn: "EntityGuid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlaceOfBusinesses",
                columns: table => new
                {
                    EntityGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MapElementGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlaceOfBusinesses", x => x.EntityGuid);
                    table.ForeignKey(
                        name: "FK_PlaceOfBusinesses_FollowableEntities_EntityGuid",
                        column: x => x.EntityGuid,
                        principalTable: "FollowableEntities",
                        principalColumn: "EntityGuid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlaceOfBusinesses_MapElements_MapElementGuid",
                        column: x => x.MapElementGuid,
                        principalTable: "MapElements",
                        principalColumn: "MapElementGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Producers",
                columns: table => new
                {
                    EntityGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Producers", x => x.EntityGuid);
                    table.ForeignKey(
                        name: "FK_Producers_Customers_EntityGuid",
                        column: x => x.EntityGuid,
                        principalTable: "Customers",
                        principalColumn: "EntityGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RekoRings",
                columns: table => new
                {
                    EntityGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NextPickup = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RekoRings", x => x.EntityGuid);
                    table.ForeignKey(
                        name: "FK_RekoRings_PlaceOfBusinesses_EntityGuid",
                        column: x => x.EntityGuid,
                        principalTable: "PlaceOfBusinesses",
                        principalColumn: "EntityGuid",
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
                    PriceSek = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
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
                        principalColumn: "EntityGuid",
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
                        name: "FK_Reviews_Customers_OriginGuid",
                        column: x => x.OriginGuid,
                        principalTable: "Customers",
                        principalColumn: "EntityGuid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Producers_ProducerGuid",
                        column: x => x.ProducerGuid,
                        principalTable: "Producers",
                        principalColumn: "EntityGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomerRekoRing",
                columns: table => new
                {
                    AdminsEntityGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RekoRingEntityGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerRekoRing", x => new { x.AdminsEntityGuid, x.RekoRingEntityGuid });
                    table.ForeignKey(
                        name: "FK_CustomerRekoRing_Customers_AdminsEntityGuid",
                        column: x => x.AdminsEntityGuid,
                        principalTable: "Customers",
                        principalColumn: "EntityGuid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerRekoRing_RekoRings_RekoRingEntityGuid",
                        column: x => x.RekoRingEntityGuid,
                        principalTable: "RekoRings",
                        principalColumn: "EntityGuid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RekoRingProducer",
                columns: table => new
                {
                    ProducerEntityGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RekoRingEntityGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RekoRingProducer", x => new { x.ProducerEntityGuid, x.RekoRingEntityGuid });
                    table.ForeignKey(
                        name: "FK_RekoRingProducer_Producers_ProducerEntityGuid",
                        column: x => x.ProducerEntityGuid,
                        principalTable: "Producers",
                        principalColumn: "EntityGuid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RekoRingProducer_RekoRings_RekoRingEntityGuid",
                        column: x => x.RekoRingEntityGuid,
                        principalTable: "RekoRings",
                        principalColumn: "EntityGuid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerRekoRing_RekoRingEntityGuid",
                table: "CustomerRekoRing",
                column: "RekoRingEntityGuid");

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
                unique: true,
                filter: "[MapElementGuid] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_OwnerGuid",
                table: "Products",
                column: "OwnerGuid");

            migrationBuilder.CreateIndex(
                name: "IX_RekoRingProducer_RekoRingEntityGuid",
                table: "RekoRingProducer",
                column: "RekoRingEntityGuid");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_OriginGuid",
                table: "Reviews",
                column: "OriginGuid");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ProducerGuid",
                table: "Reviews",
                column: "ProducerGuid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerRekoRing");

            migrationBuilder.DropTable(
                name: "Follows");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "RekoRingProducer");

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
                name: "Customers");

            migrationBuilder.DropTable(
                name: "MapElements");

            migrationBuilder.DropTable(
                name: "FollowableEntities");
        }
    }
}
