using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bloggie.Web.Migrations.AuthDb
{
    /// <inheritdoc />
    public partial class Addingnormalizednameandemail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9319ee67-73fc-4478-b417-ecb7c6391bcd",
                columns: new[] { "ConcurrencyStamp", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "SecurityStamp" },
                values: new object[] { "0cf4c54d-d059-44f9-89b2-157c5b5255b7", "SUPERADMIN@BLOGGIE.COM", "SUPERADMIN@BLOGGIE.COM", "AQAAAAIAAYagAAAAEHa+65vij6wD+Iaqc89i3ilsumzv144HVnKizawR6ziXGFfM/CmXKImD9HfHLQZC1g==", "6cbe7e3a-df5a-4770-9f1b-c7dfab5b2ad7" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9319ee67-73fc-4478-b417-ecb7c6391bcd",
                columns: new[] { "ConcurrencyStamp", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1b80d706-708b-458a-a85f-01df49cfc277", null, null, "AQAAAAIAAYagAAAAEPi2kAtR59WbiJKwH1ooYL/xNO78iOt6gvSUzE/V8cU2U6KA7skPzIL5NzUSGjAkWQ==", "2d58bac4-a1dd-4cb3-84aa-7029d772dbef" });
        }
    }
}
