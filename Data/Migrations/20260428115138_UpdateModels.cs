using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Spring2026_Final_SkyPark.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_ParkingListings_ListingId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_ListingId",
                table: "Reservations");
        }
    }
}
