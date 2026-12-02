using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookDatabaseAPI.Migrations
{
    /// <inheritdoc />
    public partial class deploy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6fab5ace-22ff-4617-b425-5732833bec8e");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "97ac113e-cdab-493b-b074-9f7951d062b6");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "2e402ba9-7bbf-4d94-abbc-d41370b4dead", null, "Admin", "ADMIN" },
                    { "fd70b54f-d1da-49f7-a4d3-3403407db069", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2e402ba9-7bbf-4d94-abbc-d41370b4dead");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "fd70b54f-d1da-49f7-a4d3-3403407db069");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "6fab5ace-22ff-4617-b425-5732833bec8e", null, "User", "USER" },
                    { "97ac113e-cdab-493b-b074-9f7951d062b6", null, "Admin", "ADMIN" }
                });
        }
    }
}
