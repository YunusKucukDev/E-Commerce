using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StoreApp.Migrations
{
    /// <inheritdoc />
    public partial class IdentityRoleSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "01f72d28-bcac-4052-8fa4-474cd39b489e", null, "User", "USER" },
                    { "5d9e63a6-6b6d-4673-a0dd-9fcc58068bfd", null, "Admin", "ADMIN" },
                    { "fa6e0502-7a7a-45ef-bb92-96ca87bd6f2f", null, "Editor", "EDITOR" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "01f72d28-bcac-4052-8fa4-474cd39b489e");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5d9e63a6-6b6d-4673-a0dd-9fcc58068bfd");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "fa6e0502-7a7a-45ef-bb92-96ca87bd6f2f");
        }
    }
}
