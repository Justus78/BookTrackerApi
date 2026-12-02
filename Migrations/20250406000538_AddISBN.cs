using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookDatabaseAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddISBN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "aac9f3cd-d6df-4769-86c2-5a916bf3d505");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "dc412cdf-99c9-4b0b-b9f8-b39f4747e8b6");

            migrationBuilder.AddColumn<string>(
                name: "ISBN",
                table: "Books",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "6fab5ace-22ff-4617-b425-5732833bec8e", null, "User", "USER" },
                    { "97ac113e-cdab-493b-b074-9f7951d062b6", null, "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6fab5ace-22ff-4617-b425-5732833bec8e");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "97ac113e-cdab-493b-b074-9f7951d062b6");

            migrationBuilder.DropColumn(
                name: "ISBN",
                table: "Books");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "aac9f3cd-d6df-4769-86c2-5a916bf3d505", null, "User", "USER" },
                    { "dc412cdf-99c9-4b0b-b9f8-b39f4747e8b6", null, "Admin", "ADMIN" }
                });
        }
    }
}
