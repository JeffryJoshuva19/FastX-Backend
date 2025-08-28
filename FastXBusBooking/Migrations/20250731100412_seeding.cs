using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FastXBusBooking.Migrations
{
    /// <inheritdoc />
    public partial class seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AmenityMasters",
                columns: new[] { "AmenityId", "AmenityName", "IsActive" },
                values: new object[,]
                {
                    { 1, "WiFi", true },
                    { 2, "Charging Point", true },
                    { 3, "Blanket", true },
                    { 4, "Water Bottle", true },
                    { 5, "Pillow", true },
                    { 6, "TV/Entertainment", true }
                });

            migrationBuilder.InsertData(
                table: "BookingStatusMasters",
                columns: new[] { "StatusId", "StatusName" },
                values: new object[,]
                {
                    { 1, "Booked" },
                    { 2, "Cancelled" }
                });

            migrationBuilder.InsertData(
                table: "BusTypeMasters",
                columns: new[] { "BusTypeId", "TypeName" },
                values: new object[,]
                {
                    { 1, "Seater" },
                    { 2, "Sleeper" },
                    { 3, "AC Seater" },
                    { 4, "AC Sleeper" }
                });

            migrationBuilder.InsertData(
                table: "LocationMasters",
                columns: new[] { "LocationId", "CityName", "Pincode", "State" },
                values: new object[,]
                {
                    { 1, "Chennai", "600001", "Tamil Nadu" },
                    { 2, "Bangalore", "560001", "Karnataka" },
                    { 3, "Hyderabad", "500001", "Telangana" }
                });

            migrationBuilder.InsertData(
                table: "PaymentMethodMasters",
                columns: new[] { "PaymentMethodId", "MethodName" },
                values: new object[,]
                {
                    { 1, "UPI" },
                    { 2, "Credit Card" },
                    { 3, "Debit Card" },
                    { 4, "Net Banking" }
                });

            migrationBuilder.InsertData(
                table: "PaymentStatusMasters",
                columns: new[] { "PaymentStatusId", "StatusName" },
                values: new object[,]
                {
                    { 1, "Pending" },
                    { 2, "Paid" },
                    { 3, "Failed" }
                });

            migrationBuilder.InsertData(
                table: "UserRoleMasters",
                columns: new[] { "RoleId", "RoleName" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "BusOperator" },
                    { 3, "Customer" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AmenityMasters",
                keyColumn: "AmenityId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AmenityMasters",
                keyColumn: "AmenityId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AmenityMasters",
                keyColumn: "AmenityId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AmenityMasters",
                keyColumn: "AmenityId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AmenityMasters",
                keyColumn: "AmenityId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AmenityMasters",
                keyColumn: "AmenityId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "BookingStatusMasters",
                keyColumn: "StatusId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BookingStatusMasters",
                keyColumn: "StatusId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "BusTypeMasters",
                keyColumn: "BusTypeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BusTypeMasters",
                keyColumn: "BusTypeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "BusTypeMasters",
                keyColumn: "BusTypeId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "BusTypeMasters",
                keyColumn: "BusTypeId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "LocationMasters",
                keyColumn: "LocationId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LocationMasters",
                keyColumn: "LocationId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LocationMasters",
                keyColumn: "LocationId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PaymentMethodMasters",
                keyColumn: "PaymentMethodId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PaymentMethodMasters",
                keyColumn: "PaymentMethodId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PaymentMethodMasters",
                keyColumn: "PaymentMethodId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PaymentMethodMasters",
                keyColumn: "PaymentMethodId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "PaymentStatusMasters",
                keyColumn: "PaymentStatusId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PaymentStatusMasters",
                keyColumn: "PaymentStatusId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PaymentStatusMasters",
                keyColumn: "PaymentStatusId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "UserRoleMasters",
                keyColumn: "RoleId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "UserRoleMasters",
                keyColumn: "RoleId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "UserRoleMasters",
                keyColumn: "RoleId",
                keyValue: 3);
        }
    }
}
