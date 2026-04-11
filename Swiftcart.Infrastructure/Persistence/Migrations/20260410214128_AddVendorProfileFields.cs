using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwiftCart.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddVendorProfileFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "VendorProfiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "VendorProfiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "VendorProfiles",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "VendorProfiles");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "VendorProfiles");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "VendorProfiles");
        }
    }
}
