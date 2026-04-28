using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Spring2026_Final_SkyPark.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixReservationColumnTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Guard: only alter TotalPrice if it is still float
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_NAME = 'Reservations'
                      AND COLUMN_NAME = 'TotalPrice'
                      AND DATA_TYPE = 'float'
                )
                BEGIN
                    ALTER TABLE Reservations ALTER COLUMN TotalPrice decimal(8,2) NOT NULL
                END
            ");

            // Guard: only shrink VehicleInfo if it is still nvarchar(max)
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_NAME = 'Reservations'
                      AND COLUMN_NAME = 'VehicleInfo'
                      AND CHARACTER_MAXIMUM_LENGTH = -1
                )
                BEGIN
                    ALTER TABLE Reservations ALTER COLUMN VehicleInfo nvarchar(500) NOT NULL
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) { }
    }
}
