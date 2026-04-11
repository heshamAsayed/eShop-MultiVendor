using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwiftCart.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LastUpdateDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Review_Products_ProductId",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_User_UserId",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReply_ReviewReply_ParentReplyId",
                table: "ReviewReply");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReply_Review_ReviewId",
                table: "ReviewReply");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReply_User_UserId",
                table: "ReviewReply");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReviewReply",
                table: "ReviewReply");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Review",
                table: "Review");

            migrationBuilder.RenameTable(
                name: "ReviewReply",
                newName: "ReviewReplies");

            migrationBuilder.RenameTable(
                name: "Review",
                newName: "Reviews");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewReply_UserId",
                table: "ReviewReplies",
                newName: "IX_ReviewReplies_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewReply_ReviewId",
                table: "ReviewReplies",
                newName: "IX_ReviewReplies_ReviewId");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewReply_ParentReplyId",
                table: "ReviewReplies",
                newName: "IX_ReviewReplies_ParentReplyId");

            migrationBuilder.RenameIndex(
                name: "IX_Review_UserId",
                table: "Reviews",
                newName: "IX_Reviews_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Review_ProductId",
                table: "Reviews",
                newName: "IX_Reviews_ProductId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReviewReplies",
                table: "ReviewReplies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reviews",
                table: "Reviews",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReplies_ReviewReplies_ParentReplyId",
                table: "ReviewReplies",
                column: "ParentReplyId",
                principalTable: "ReviewReplies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReplies_Reviews_ReviewId",
                table: "ReviewReplies",
                column: "ReviewId",
                principalTable: "Reviews",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReplies_User_UserId",
                table: "ReviewReplies",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Products_ProductId",
                table: "Reviews",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_User_UserId",
                table: "Reviews",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReplies_ReviewReplies_ParentReplyId",
                table: "ReviewReplies");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReplies_Reviews_ReviewId",
                table: "ReviewReplies");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReplies_User_UserId",
                table: "ReviewReplies");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Products_ProductId",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_User_UserId",
                table: "Reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reviews",
                table: "Reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReviewReplies",
                table: "ReviewReplies");

            migrationBuilder.RenameTable(
                name: "Reviews",
                newName: "Review");

            migrationBuilder.RenameTable(
                name: "ReviewReplies",
                newName: "ReviewReply");

            migrationBuilder.RenameIndex(
                name: "IX_Reviews_UserId",
                table: "Review",
                newName: "IX_Review_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Reviews_ProductId",
                table: "Review",
                newName: "IX_Review_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewReplies_UserId",
                table: "ReviewReply",
                newName: "IX_ReviewReply_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewReplies_ReviewId",
                table: "ReviewReply",
                newName: "IX_ReviewReply_ReviewId");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewReplies_ParentReplyId",
                table: "ReviewReply",
                newName: "IX_ReviewReply_ParentReplyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Review",
                table: "Review",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReviewReply",
                table: "ReviewReply",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Products_ProductId",
                table: "Review",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_User_UserId",
                table: "Review",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReply_ReviewReply_ParentReplyId",
                table: "ReviewReply",
                column: "ParentReplyId",
                principalTable: "ReviewReply",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReply_Review_ReviewId",
                table: "ReviewReply",
                column: "ReviewId",
                principalTable: "Review",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReply_User_UserId",
                table: "ReviewReply",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
