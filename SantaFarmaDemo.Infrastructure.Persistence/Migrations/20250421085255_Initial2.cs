using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SantaFarmaDemo.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { new Guid("55929733-870b-4895-b62b-b9249fa86a06"), "a402bce3-0369-4604-bdcc-0c8a8d2b5613", "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedDate", "CreatedIp", "Email", "EmailConfirmed", "IsActive", "IsLDAP", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RegistrationNumber", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("037ffd4d-e033-4220-b044-c4c6eddad883"), 0, "7297ed14-6b62-4636-b22b-77a2bef6d7b2", new DateTime(2025, 4, 21, 11, 52, 54, 351, DateTimeKind.Local).AddTicks(6276), "::1", "atazegul@santafarma.com.tr", true, true, false, false, null, "ATAZEGUL@SANTAFARMA.COM.TR", "ATAZEGUL@SANTAFARMA.COM.TR", "AQAAAAIAAYagAAAAEF5RtqH+fJKmVDZRdXXcl+ALFRkHQveU1Knb+Q4avMGiMJs9RLvyq6y9xKIQxxbVeQ==", "", true, 103100, "000bc88b-9263-4c64-b110-df39a3fc06d0", false, "atazegul@santafarma.com.tr" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { new Guid("55929733-870b-4895-b62b-b9249fa86a06"), new Guid("037ffd4d-e033-4220-b044-c4c6eddad883") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("55929733-870b-4895-b62b-b9249fa86a06"), new Guid("037ffd4d-e033-4220-b044-c4c6eddad883") });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("55929733-870b-4895-b62b-b9249fa86a06"));

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("037ffd4d-e033-4220-b044-c4c6eddad883"));
        }
    }
}
