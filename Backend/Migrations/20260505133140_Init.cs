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
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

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
                name: "PlaceOfBusinesses",
                columns: table => new
                {
                    PlaceOfBusinessGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    MapElementGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Coordinates_Latitude = table.Column<double>(type: "float", nullable: true),
                    Coordinates_Longitude = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlaceOfBusinesses", x => x.PlaceOfBusinessGuid);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: ""),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OptionalUserParameters_ContactEmail = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    OptionalUserParameters_PhoneNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OptionalUserParameters_Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserGuid);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MapElements",
                columns: table => new
                {
                    MapElementGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PlaceOfBusinessGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Location_Latitude = table.Column<double>(type: "float", nullable: false),
                    Location_Longitude = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapElements", x => x.MapElementGuid);
                    table.ForeignKey(
                        name: "FK_MapElements_PlaceOfBusinesses_PlaceOfBusinessGuid",
                        column: x => x.PlaceOfBusinessGuid,
                        principalTable: "PlaceOfBusinesses",
                        principalColumn: "PlaceOfBusinessGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RekoRings",
                columns: table => new
                {
                    PlaceOfBusinessGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    NextPickup = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RekoRings", x => x.PlaceOfBusinessGuid);
                    table.ForeignKey(
                        name: "FK_RekoRings_PlaceOfBusinesses_PlaceOfBusinessGuid",
                        column: x => x.PlaceOfBusinessGuid,
                        principalTable: "PlaceOfBusinesses",
                        principalColumn: "PlaceOfBusinessGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DomainUserGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    DomainUserUserGuid = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Users_DomainUserUserGuid",
                        column: x => x.DomainUserUserGuid,
                        principalTable: "Users",
                        principalColumn: "UserGuid");
                });

            migrationBuilder.CreateTable(
                name: "Checkouts",
                columns: table => new
                {
                    CheckoutGuid = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserGuid = table.Column<string>(type: "nvarchar(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Checkouts", x => x.CheckoutGuid);
                    table.ForeignKey(
                        name: "FK_Checkouts_Users_UserGuid",
                        column: x => x.UserGuid,
                        principalTable: "Users",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FollowPlaceOfBusinesses",
                columns: table => new
                {
                    FollowGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    OriginGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    FollowedId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FollowPlaceOfBusinesses", x => x.FollowGuid);
                    table.ForeignKey(
                        name: "FK_FollowPlaceOfBusinesses_PlaceOfBusinesses_FollowedId",
                        column: x => x.FollowedId,
                        principalTable: "PlaceOfBusinesses",
                        principalColumn: "PlaceOfBusinessGuid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FollowPlaceOfBusinesses_Users_OriginGuid",
                        column: x => x.OriginGuid,
                        principalTable: "Users",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Follows",
                columns: table => new
                {
                    FollowGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    OriginGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    FollowedId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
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
                    UserGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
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
                name: "DomainUserRekoRing",
                columns: table => new
                {
                    AdminsUserGuid = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    CurrentAdminPlaceOfBusinessGuid = table.Column<string>(type: "nvarchar(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DomainUserRekoRing", x => new { x.AdminsUserGuid, x.CurrentAdminPlaceOfBusinessGuid });
                    table.ForeignKey(
                        name: "FK_DomainUserRekoRing_RekoRings_CurrentAdminPlaceOfBusinessGuid",
                        column: x => x.CurrentAdminPlaceOfBusinessGuid,
                        principalTable: "RekoRings",
                        principalColumn: "PlaceOfBusinessGuid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DomainUserRekoRing_Users_AdminsUserGuid",
                        column: x => x.AdminsUserGuid,
                        principalTable: "Users",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProducerRekoRing",
                columns: table => new
                {
                    ProducersUserGuid = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    RekoRingsPlaceOfBusinessGuid = table.Column<string>(type: "nvarchar(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProducerRekoRing", x => new { x.ProducersUserGuid, x.RekoRingsPlaceOfBusinessGuid });
                    table.ForeignKey(
                        name: "FK_ProducerRekoRing_Producers_ProducersUserGuid",
                        column: x => x.ProducersUserGuid,
                        principalTable: "Producers",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProducerRekoRing_RekoRings_RekoRingsPlaceOfBusinessGuid",
                        column: x => x.RekoRingsPlaceOfBusinessGuid,
                        principalTable: "RekoRings",
                        principalColumn: "PlaceOfBusinessGuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    OwnerGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PriceSek = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    InStock = table.Column<bool>(type: "bit", nullable: false),
                    Quantity = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    ReviewGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ProducerGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    OriginGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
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
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_OriginGuid",
                        column: x => x.OriginGuid,
                        principalTable: "Users",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CheckoutItems",
                columns: table => new
                {
                    CheckoutItemGuid = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CheckoutGuid = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProductGuid = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CheckoutItems", x => x.CheckoutItemGuid);
                    table.ForeignKey(
                        name: "FK_CheckoutItems_Checkouts_CheckoutGuid",
                        column: x => x.CheckoutGuid,
                        principalTable: "Checkouts",
                        principalColumn: "CheckoutGuid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CheckoutItems_Products_ProductGuid",
                        column: x => x.ProductGuid,
                        principalTable: "Products",
                        principalColumn: "ProductGuid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OngoingOrders",
                columns: table => new
                {
                    OngoingOrderGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    UserGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ProducerGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ProductGuid = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    CollectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OngoingOrders", x => x.OngoingOrderGuid);
                    table.ForeignKey(
                        name: "FK_OngoingOrders_Producers_ProducerGuid",
                        column: x => x.ProducerGuid,
                        principalTable: "Producers",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OngoingOrders_Products_ProductGuid",
                        column: x => x.ProductGuid,
                        principalTable: "Products",
                        principalColumn: "ProductGuid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OngoingOrders_Users_UserGuid",
                        column: x => x.UserGuid,
                        principalTable: "Users",
                        principalColumn: "UserGuid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_DomainUserUserGuid",
                table: "AspNetUsers",
                column: "DomainUserUserGuid");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CheckoutItems_CheckoutGuid_ProductGuid",
                table: "CheckoutItems",
                columns: new[] { "CheckoutGuid", "ProductGuid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CheckoutItems_ProductGuid",
                table: "CheckoutItems",
                column: "ProductGuid");

            migrationBuilder.CreateIndex(
                name: "IX_Checkouts_UserGuid",
                table: "Checkouts",
                column: "UserGuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DomainUserRekoRing_CurrentAdminPlaceOfBusinessGuid",
                table: "DomainUserRekoRing",
                column: "CurrentAdminPlaceOfBusinessGuid");

            migrationBuilder.CreateIndex(
                name: "IX_FollowPlaceOfBusinesses_FollowedId",
                table: "FollowPlaceOfBusinesses",
                column: "FollowedId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowPlaceOfBusinesses_OriginGuid",
                table: "FollowPlaceOfBusinesses",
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
                name: "IX_MapElements_PlaceOfBusinessGuid",
                table: "MapElements",
                column: "PlaceOfBusinessGuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OngoingOrders_ProducerGuid",
                table: "OngoingOrders",
                column: "ProducerGuid");

            migrationBuilder.CreateIndex(
                name: "IX_OngoingOrders_ProductGuid",
                table: "OngoingOrders",
                column: "ProductGuid");

            migrationBuilder.CreateIndex(
                name: "IX_OngoingOrders_UserGuid",
                table: "OngoingOrders",
                column: "UserGuid");

            migrationBuilder.CreateIndex(
                name: "IX_ProducerRekoRing_RekoRingsPlaceOfBusinessGuid",
                table: "ProducerRekoRing",
                column: "RekoRingsPlaceOfBusinessGuid");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_OwnerGuid",
                table: "Products",
                column: "OwnerGuid");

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
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CheckoutItems");

            migrationBuilder.DropTable(
                name: "DomainUserRekoRing");

            migrationBuilder.DropTable(
                name: "FollowPlaceOfBusinesses");

            migrationBuilder.DropTable(
                name: "Follows");

            migrationBuilder.DropTable(
                name: "MapElements");

            migrationBuilder.DropTable(
                name: "OngoingOrders");

            migrationBuilder.DropTable(
                name: "ProducerRekoRing");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Checkouts");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "RekoRings");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Producers");

            migrationBuilder.DropTable(
                name: "PlaceOfBusinesses");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
