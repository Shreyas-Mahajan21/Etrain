using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingService.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationBookingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CoachType",
                table: "Reservationss",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FromStation",
                table: "Reservationss",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ToStation",
                table: "Reservationss",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserEmail",
                table: "Reservationss",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoachType",
                table: "Reservationss");

            migrationBuilder.DropColumn(
                name: "FromStation",
                table: "Reservationss");

            migrationBuilder.DropColumn(
                name: "ToStation",
                table: "Reservationss");

            migrationBuilder.DropColumn(
                name: "UserEmail",
                table: "Reservationss");
        }
    }
}
