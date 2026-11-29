using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scantry.Data.Migrations
{
    /// <inheritdoc />
    public partial class TicketStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Tickets",
                newName: "TicketStatus");

            migrationBuilder.AlterColumn<int>(
                name: "Category",
                table: "HouseholdProducts",
                type: "int",
                nullable: false,
                comment: "Category of the product - user-defined.",
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20,
                oldComment: "Category of the product - user-defined.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TicketStatus",
                table: "Tickets",
                newName: "Status");

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "HouseholdProducts",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                comment: "Category of the product - user-defined.",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "Category of the product - user-defined.");
        }
    }
}
