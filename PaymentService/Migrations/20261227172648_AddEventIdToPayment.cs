using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaymentService.Migrations
{
    /// <inheritdoc />
    public partial class AddEventIdToPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Step 1: Add EventId as nullable temporarily.
            migrationBuilder.AddColumn<Guid>(
                name: "EventId",
                table: "Payments",
                type: "uniqueidentifier",
                nullable: true);

            // Step 2: Assign a different GUID to every existing record.
            migrationBuilder.Sql(
                "UPDATE Payments SET EventId = NEWID()");

            // Step 3: Make EventId mandatory.
            migrationBuilder.AlterColumn<Guid>(
                name: "EventId",
                table: "Payments",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            // Step 4: Create a unique index.
            migrationBuilder.CreateIndex(
                name: "IX_Payments_EventId",
                table: "Payments",
                column: "EventId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payments_EventId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "EventId",
                table: "Payments");
        }
    }
}
