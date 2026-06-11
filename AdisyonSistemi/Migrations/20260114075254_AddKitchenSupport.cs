using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdisyonSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddKitchenSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReady",
                table: "OrderDetails",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReady",
                table: "OrderDetails");
        }
    }
}
