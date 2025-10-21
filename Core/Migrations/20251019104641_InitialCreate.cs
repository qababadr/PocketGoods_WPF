using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "app_settings_table",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false),
                    is_dark_mode = table.Column<bool>(type: "INTEGER", nullable: false),
                    latest_route = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_app_settings_table", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "products_table",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false),
                    title = table.Column<string>(type: "TEXT", nullable: false),
                    category = table.Column<string>(type: "TEXT", nullable: false),
                    price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products_table", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users_table",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false),
                    name = table.Column<string>(type: "varchar(200)", nullable: false),
                    email = table.Column<string>(type: "varchar(200)", nullable: false),
                    email_verified_at = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users_table", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "images_table",
                columns: table => new
                {
                    uuid = table.Column<string>(type: "varchar(200)", nullable: false),
                    file_name = table.Column<string>(type: "varchar(200)", nullable: false),
                    preview = table.Column<string>(type: "text", nullable: false),
                    original = table.Column<string>(type: "text", nullable: false),
                    model_id = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_images_table", x => x.uuid);
                    table.ForeignKey(
                        name: "FK_images_table_products_table_model_id",
                        column: x => x.model_id,
                        principalTable: "products_table",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "wishlist_table",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false),
                    product_id = table.Column<long>(type: "INTEGER", nullable: false),
                    user_id = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wishlist_table", x => x.id);
                    table.ForeignKey(
                        name: "FK_wishlist_table_products_table_product_id",
                        column: x => x.product_id,
                        principalTable: "products_table",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_wishlist_table_users_table_user_id",
                        column: x => x.user_id,
                        principalTable: "users_table",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_images_table_model_id",
                table: "images_table",
                column: "model_id");

            migrationBuilder.CreateIndex(
                name: "IX_products_table_category",
                table: "products_table",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "IX_products_table_title",
                table: "products_table",
                column: "title");

            migrationBuilder.CreateIndex(
                name: "IX_users_table_email",
                table: "users_table",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_wishlist_table_product_id",
                table: "wishlist_table",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_wishlist_table_user_id",
                table: "wishlist_table",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "app_settings_table");

            migrationBuilder.DropTable(
                name: "images_table");

            migrationBuilder.DropTable(
                name: "wishlist_table");

            migrationBuilder.DropTable(
                name: "products_table");

            migrationBuilder.DropTable(
                name: "users_table");
        }
    }
}
