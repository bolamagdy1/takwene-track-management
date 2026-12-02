using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Takwene.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Artists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    Country = table.Column<string>(type: "nchar(2)", fixedLength: true, maxLength: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dsps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dsps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tracks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ArtistId = table.Column<int>(type: "int", nullable: false),
                    Isrc = table.Column<string>(type: "nchar(12)", fixedLength: true, maxLength: 12, nullable: false),
                    ReleaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tracks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tracks_Artists_ArtistId",
                        column: x => x.ArtistId,
                        principalTable: "Artists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrackDistributions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrackId = table.Column<int>(type: "int", nullable: false),
                    DspId = table.Column<int>(type: "int", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackDistributions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrackDistributions_Dsps_DspId",
                        column: x => x.DspId,
                        principalTable: "Dsps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrackDistributions_Tracks_TrackId",
                        column: x => x.TrackId,
                        principalTable: "Tracks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Artists",
                columns: new[] { "Id", "Country", "Email", "Name" },
                values: new object[,]
                {
                    { 1, "EG", "nour.elsayed@example.com", "Nour El Sayed" },
                    { 2, "LB", "rami.haddad@example.com", "Rami Haddad" },
                    { 3, "AE", "layla.almansouri@example.com", "Layla Al Mansouri" },
                    { 4, "MA", "youssef.benali@example.com", "Youssef Benali" },
                    { 5, "EG", "zaki.elmasry@example.com", "Zaki El Masry" }
                });

            migrationBuilder.InsertData(
                table: "Dsps",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Spotify" },
                    { 2, "Apple Music" },
                    { 3, "YouTube Music" },
                    { 4, "Anghami" }
                });

            migrationBuilder.InsertData(
                table: "Tracks",
                columns: new[] { "Id", "ArtistId", "Genre", "Isrc", "ReleaseDate", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Arabic Pop", "EGA012400001", new DateOnly(2024, 3, 14), "Distributed", "Leil El Qahera" },
                    { 2, 1, "Arabic Pop", "EGA012500002", new DateOnly(2025, 6, 1), "Submitted", "Ya Habibi Ta'ala" },
                    { 3, 2, "Indie", "LBB022400011", new DateOnly(2024, 9, 20), "Distributed", "Beirut Rooftops" },
                    { 4, 2, "Indie", "LBB022600012", new DateOnly(2026, 1, 10), "Draft", "Ma Fi Shi" },
                    { 5, 3, "Khaleeji", "AEC032400021", new DateOnly(2024, 11, 5), "Distributed", "Rimal" },
                    { 6, 3, "Khaleeji", "AEC032500022", new DateOnly(2025, 12, 12), "Submitted", "Sahra Ma'ak" },
                    { 7, 4, "Rai", "MAD042500031", new DateOnly(2025, 4, 18), "Submitted", "Wahran Nights" },
                    { 8, 4, "Hip-Hop", "MAD042600032", new DateOnly(2026, 2, 27), "Draft", "Casablanca Flow" },
                    { 9, 5, "Mahraganat", "EGE052500041", new DateOnly(2025, 8, 8), "Distributed", "Mahragan El Shaware'" },
                    { 10, 5, "Mahraganat", "EGE052600042", new DateOnly(2026, 3, 3), "Draft", "Bassita" }
                });

            migrationBuilder.InsertData(
                table: "TrackDistributions",
                columns: new[] { "Id", "DspId", "Status", "SubmittedAt", "TrackId" },
                values: new object[,]
                {
                    { 1, 1, "Live", new DateTime(2024, 3, 1, 9, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 2, 2, "Live", new DateTime(2024, 3, 1, 9, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 3, 4, "Live", new DateTime(2024, 3, 1, 9, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 4, 1, "Live", new DateTime(2024, 9, 5, 9, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 5, 3, "Rejected", new DateTime(2024, 9, 5, 9, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 6, 1, "Live", new DateTime(2024, 10, 20, 9, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 7, 2, "Live", new DateTime(2024, 10, 20, 9, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 8, 3, "Live", new DateTime(2024, 10, 20, 9, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 9, 4, "Live", new DateTime(2024, 10, 20, 9, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 10, 3, "Live", new DateTime(2025, 7, 25, 9, 0, 0, 0, DateTimeKind.Utc), 9 },
                    { 11, 4, "Live", new DateTime(2025, 7, 25, 9, 0, 0, 0, DateTimeKind.Utc), 9 },
                    { 12, 1, "Pending", new DateTime(2025, 5, 15, 9, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 13, 4, "Pending", new DateTime(2025, 5, 15, 9, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 14, 2, "Pending", new DateTime(2025, 11, 28, 9, 0, 0, 0, DateTimeKind.Utc), 6 },
                    { 15, 1, "Rejected", new DateTime(2025, 4, 2, 9, 0, 0, 0, DateTimeKind.Utc), 7 },
                    { 16, 3, "Pending", new DateTime(2025, 4, 2, 9, 0, 0, 0, DateTimeKind.Utc), 7 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Artists_Email",
                table: "Artists",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dsps_Name",
                table: "Dsps",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrackDistributions_DspId",
                table: "TrackDistributions",
                column: "DspId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackDistributions_TrackId_DspId",
                table: "TrackDistributions",
                columns: new[] { "TrackId", "DspId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_ArtistId",
                table: "Tracks",
                column: "ArtistId");

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_Genre",
                table: "Tracks",
                column: "Genre");

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_Isrc",
                table: "Tracks",
                column: "Isrc",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_Status",
                table: "Tracks",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrackDistributions");

            migrationBuilder.DropTable(
                name: "Dsps");

            migrationBuilder.DropTable(
                name: "Tracks");

            migrationBuilder.DropTable(
                name: "Artists");
        }
    }
}
