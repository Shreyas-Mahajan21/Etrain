using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingService.Migrations
{
    /// <inheritdoc />
    public partial class AddCoachTypeToPassengerSeat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PassengerSeats_PassengerId",
                table: "PassengerSeats");

            migrationBuilder.AddColumn<string>(
                name: "CoachType",
                table: "PassengerSeats",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PassengerSeats_PassengerId",
                table: "PassengerSeats",
                column: "PassengerId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PassengerSeats_PassengerId",
                table: "PassengerSeats");

            migrationBuilder.DropColumn(
                name: "CoachType",
                table: "PassengerSeats");

            migrationBuilder.CreateIndex(
                name: "IX_PassengerSeats_PassengerId",
                table: "PassengerSeats",
                column: "PassengerId");
        }
    }
}
