using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Spring2026_Final_SkyPark.Data.Migrations
{
    /// <inheritdoc />
    public partial class EnsureReservationUserIdString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Guard: only alter if UserId is still int (previous migration may have been
            // recorded in history without actually executing the column change)
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_NAME = 'Reservations'
                      AND COLUMN_NAME = 'UserId'
                      AND DATA_TYPE = 'int'
                )
                BEGIN
                    ALTER TABLE Reservations ALTER COLUMN UserId nvarchar(450) NOT NULL
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) { }
    }
}
