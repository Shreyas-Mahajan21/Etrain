using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainService.Migrations
{
    /// <inheritdoc />
    public partial class AddRunningDaysToTrain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RunningDays",
                table: "Trainss",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RunningDays",
                table: "Trainss");
        }
    }
}
