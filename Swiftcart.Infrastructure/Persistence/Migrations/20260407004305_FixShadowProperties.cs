using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwiftCart.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixShadowProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Specifications_Battery",
                table: "ProductsItems");

            migrationBuilder.DropColumn(
                name: "Specifications_CPU",
                table: "ProductsItems");

            migrationBuilder.DropColumn(
                name: "Specifications_Display",
                table: "ProductsItems");

            migrationBuilder.DropColumn(
                name: "Specifications_Id",
                table: "ProductsItems");

            migrationBuilder.DropColumn(
                name: "Specifications_OperatingSystem",
                table: "ProductsItems");

            migrationBuilder.DropColumn(
                name: "Specifications_RAM",
                table: "ProductsItems");

            migrationBuilder.DropColumn(
                name: "Specifications_Storage",
                table: "ProductsItems");

            migrationBuilder.AddColumn<string>(
                name: "Id",
                table: "VendorProfiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ShippingAddress",
                table: "Orders",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "OrderNumber",
                table: "Orders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "Specifications",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProductItemId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    SpecKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SpecValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductItemId1 = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Specifications_ProductsItems_ProductItemId",
                        column: x => x.ProductItemId,
                        principalTable: "ProductsItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Specifications_ProductsItems_ProductItemId1",
                        column: x => x.ProductItemId1,
                        principalTable: "ProductsItems",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Specifications_ProductItemId",
                table: "Specifications",
                column: "ProductItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Specifications_ProductItemId1",
                table: "Specifications",
                column: "ProductItemId1",
                unique: true,
                filter: "[ProductItemId1] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Specifications");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "VendorProfiles");

            migrationBuilder.AddColumn<string>(
                name: "Specifications_Battery",
                table: "ProductsItems",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specifications_CPU",
                table: "ProductsItems",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specifications_Display",
                table: "ProductsItems",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specifications_Id",
                table: "ProductsItems",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specifications_OperatingSystem",
                table: "ProductsItems",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specifications_RAM",
                table: "ProductsItems",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specifications_Storage",
                table: "ProductsItems",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ShippingAddress",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "OrderNumber",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }
    }
}
