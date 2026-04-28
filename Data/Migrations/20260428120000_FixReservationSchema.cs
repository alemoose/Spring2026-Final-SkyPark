using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Spring2026_Final_SkyPark.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixReservationSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // UserId was int — Identity requires string
            migrationBuilder.DropColumn(name: "UserId", table: "Reservations");
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Reservations",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            // TotalPrice was float — use decimal for money
            migrationBuilder.AlterColumn<decimal>(
                name: "TotalPrice",
                table: "Reservations",
                type: "decimal(8,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldColumnType: "float");

            // VehicleInfo — add max length
            migrationBuilder.AlterColumn<string>(
                name: "VehicleInfo",
                table: "Reservations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldColumnType: "nvarchar(max)");

            // Add FK from ListingId to ParkingListings
            migrationBuilder.CreateIndex(
                name: "IX_Reservations_ListingId",
                table: "Reservations",
                column: "ListingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_ParkingListings_ListingId",
                table: "Reservations",
                column: "ListingId",
                principalTable: "ParkingListings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_Reservations_ParkingListings_ListingId", table: "Reservations");
            migrationBuilder.DropIndex(name: "IX_Reservations_ListingId", table: "Reservations");

            migrationBuilder.DropColumn(name: "UserId", table: "Reservations");
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Reservations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<double>(
                name: "TotalPrice",
                table: "Reservations",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldColumnType: "decimal(8,2)");

            migrationBuilder.AlterColumn<string>(
                name: "VehicleInfo",
                table: "Reservations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldColumnType: "nvarchar(500)",
                oldMaxLength: 500);
        }
    }
}
