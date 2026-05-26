using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelBookingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeRoomBookingRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BookingOrders_RoomId",
                table: "BookingOrders");

            migrationBuilder.CreateIndex(
                name: "IX_BookingOrders_RoomId",
                table: "BookingOrders",
                column: "RoomId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BookingOrders_RoomId",
                table: "BookingOrders");

            migrationBuilder.CreateIndex(
                name: "IX_BookingOrders_RoomId",
                table: "BookingOrders",
                column: "RoomId",
                unique: true);
        }
    }
}
