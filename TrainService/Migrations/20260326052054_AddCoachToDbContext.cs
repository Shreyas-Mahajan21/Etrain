using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainService.Migrations
{
    /// <inheritdoc />
    public partial class AddCoachToDbContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Coach_Trainss_TrainId",
                table: "Coach");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Coach",
                table: "Coach");

            migrationBuilder.RenameTable(
                name: "Coach",
                newName: "Coaches");

            migrationBuilder.RenameIndex(
                name: "IX_Coach_TrainId",
                table: "Coaches",
                newName: "IX_Coaches_TrainId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Coaches",
                table: "Coaches",
                column: "CoachId");

            migrationBuilder.AddForeignKey(
                name: "FK_Coaches_Trainss_TrainId",
                table: "Coaches",
                column: "TrainId",
                principalTable: "Trainss",
                principalColumn: "TrainId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Coaches_Trainss_TrainId",
                table: "Coaches");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Coaches",
                table: "Coaches");

            migrationBuilder.RenameTable(
                name: "Coaches",
                newName: "Coach");

            migrationBuilder.RenameIndex(
                name: "IX_Coaches_TrainId",
                table: "Coach",
                newName: "IX_Coach_TrainId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Coach",
                table: "Coach",
                column: "CoachId");

            migrationBuilder.AddForeignKey(
                name: "FK_Coach_Trainss_TrainId",
                table: "Coach",
                column: "TrainId",
                principalTable: "Trainss",
                principalColumn: "TrainId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
