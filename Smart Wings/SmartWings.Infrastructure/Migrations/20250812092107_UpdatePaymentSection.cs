using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartWings.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePaymentSection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Amount",
                table: "Payments",
                newName: "AmountToPay");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AmountToPay",
                table: "Payments",
                newName: "Amount");
        }
    }
}
