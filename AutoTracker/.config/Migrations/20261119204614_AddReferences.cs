using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoTracker.Migrations
{
    /// <inheritdoc />
    public partial class AddReferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CarCategoryId",
                table: "CarLogEntries",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleId",
                table: "CarLogEntries",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CarCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarLogEntries_CarCategoryId",
                table: "CarLogEntries",
                column: "CarCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CarLogEntries_VehicleId",
                table: "CarLogEntries",
                column: "VehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_CarLogEntries_CarCategories_CarCategoryId",
                table: "CarLogEntries",
                column: "CarCategoryId",
                principalTable: "CarCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CarLogEntries_Vehicles_VehicleId",
                table: "CarLogEntries",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CarLogEntries_CarCategories_CarCategoryId",
                table: "CarLogEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_CarLogEntries_Vehicles_VehicleId",
                table: "CarLogEntries");

            migrationBuilder.DropTable(
                name: "CarCategories");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_CarLogEntries_CarCategoryId",
                table: "CarLogEntries");

            migrationBuilder.DropIndex(
                name: "IX_CarLogEntries_VehicleId",
                table: "CarLogEntries");

            migrationBuilder.DropColumn(
                name: "CarCategoryId",
                table: "CarLogEntries");

            migrationBuilder.DropColumn(
                name: "VehicleId",
                table: "CarLogEntries");
        }
    }
}
