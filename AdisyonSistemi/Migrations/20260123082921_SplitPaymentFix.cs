using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdisyonSistemi.Migrations
{
    /// <inheritdoc />
    public partial class SplitPaymentFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PaymentMethod",
                table: "Orders",
                newName: "PaidCashAmount");

            migrationBuilder.AddColumn<decimal>(
                name: "PaidCardAmount",
                table: "Orders",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaidCardAmount",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "PaidCashAmount",
                table: "Orders",
                newName: "PaymentMethod");
        }
    }
}
