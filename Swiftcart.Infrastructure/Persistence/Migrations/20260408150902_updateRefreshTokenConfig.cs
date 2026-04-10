using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwiftCart.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class updateRefreshTokenConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Review_User_ApplicationUserId",
                table: "Review");

            migrationBuilder.DropIndex(
                name: "IX_Review_ApplicationUserId",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Review");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Review",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Review_ApplicationUserId",
                table: "Review",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Review_User_ApplicationUserId",
                table: "Review",
                column: "ApplicationUserId",
                principalTable: "User",
                principalColumn: "Id");
        }
    }
}
