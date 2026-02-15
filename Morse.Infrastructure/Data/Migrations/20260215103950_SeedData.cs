using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Morse.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PasTenants",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "IsActive", "IsDeleted", "LicenseExpiry", "LicenseKey", "Name", "SyncStatus", "SyncedAt", "SyncedBy", "UpdatedAt" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", true, false, new DateTime(2027, 12, 31, 0, 0, 0, 0, DateTimeKind.Utc), "PAS-LICENSE-001", "Prevention At Sea", 1, null, null, null });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Action", "AvailableOffline", "CreatedAt", "CreatedBy", "IsDeleted", "MinimumLevel", "Module", "SyncStatus", "SyncedAt", "SyncedBy", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000010"), "read", true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", false, 2, "vessel", 1, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000011"), "write", true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", false, 2, "vessel", 1, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000012"), "read", true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", false, 1, "company", 1, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000013"), "write", false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", false, 1, "company", 1, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000014"), "read", false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", false, 0, "pas", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Companies",
                columns: new[] { "Id", "Country", "CreatedAt", "CreatedBy", "IMOCompanyNumber", "IsActive", "IsDeleted", "Name", "PasTenantId", "SyncStatus", "SyncedAt", "SyncedBy", "UpdatedAt" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000002"), "Greece", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", "IMO1234567", true, false, "Olympus Maritime Corp", new Guid("00000000-0000-0000-0000-000000000001"), 1, null, null, null });

            migrationBuilder.InsertData(
                table: "Vessels",
                columns: new[] { "Id", "CallSign", "CompanyId", "CreatedAt", "CreatedBy", "Flag", "GrossTonnage", "HasOfflineInstall", "IMONumber", "IsActive", "IsDeleted", "LastSyncAt", "Name", "OfflineInstallVersion", "SyncStatus", "SyncedAt", "SyncedBy", "UpdatedAt", "VesselType" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000003"), "SV1POS", new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", "Greece", 45000.0, true, "VESSEL_TEST_001", true, false, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "MV Poseidon", "1.0.0", 1, null, null, null, "Bulk Carrier" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Vessels",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "PasTenants",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"));
        }
    }
}
