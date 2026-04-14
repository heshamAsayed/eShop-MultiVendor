using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using eShop.Infrastructure.Persistence;

#nullable disable

namespace eShop.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(AppDBContext))]
    [Migration("20260413023000_AddOrderPaymentReferenceFields")]
    public partial class AddOrderPaymentReferenceFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PaymentInvoiceId",
                table: "Orders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentInvoiceKey",
                table: "Orders",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentInvoiceNumber",
                table: "Orders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentMethodName",
                table: "Orders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentReferenceCode",
                table: "Orders",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaymentReferenceExpiresAt",
                table: "Orders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentReferenceQrCode",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentInvoiceId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentInvoiceKey",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentInvoiceNumber",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentMethodName",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentReferenceCode",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentReferenceExpiresAt",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentReferenceQrCode",
                table: "Orders");
        }
    }
}
