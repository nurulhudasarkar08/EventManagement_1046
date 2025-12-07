using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EventManagement_1046.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate_1046_mdl_add : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Attendees_1046",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    IsCheckedIn = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendees_1046", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Events_1046",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsCanceled = table.Column<bool>(type: "bit", nullable: false),
                    VenueId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events_1046", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Venues_1046",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    HasParking = table.Column<bool>(type: "bit", nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Venues_1046", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Attendees_1046",
                columns: new[] { "Id", "Email", "EventId", "FullName", "IsCheckedIn" },
                values: new object[,]
                {
                    { 1, "ayesha@example.com", 1, "Ayesha Rahman", false },
                    { 2, null, 2, "Kamrul Hasan", false },
                    { 3, "nadia@example.com", 3, "Nadia Akter", true },
                    { 4, "rafiul@example.com", 4, "Rafiul Islam", false },
                    { 5, null, 5, "Shamim Hossain", false }
                });

            migrationBuilder.InsertData(
                table: "Events_1046",
                columns: new[] { "Id", "Date", "IsCanceled", "Notes", "Title", "VenueId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 13, 19, 50, 42, 425, DateTimeKind.Utc).AddTicks(3783), false, "Bring ID", "Tech Expo", 1 },
                    { 2, new DateTime(2025, 12, 16, 19, 50, 42, 425, DateTimeKind.Utc).AddTicks(4624), false, null, "Startup Meetup", 2 },
                    { 3, new DateTime(2025, 12, 21, 19, 50, 42, 425, DateTimeKind.Utc).AddTicks(4628), false, "Limited seats", "AI Workshop", 3 },
                    { 4, new DateTime(2025, 12, 26, 19, 50, 42, 425, DateTimeKind.Utc).AddTicks(4630), false, null, "Career Fair", 4 },
                    { 5, new DateTime(2025, 12, 31, 19, 50, 42, 425, DateTimeKind.Utc).AddTicks(4631), false, "Family friendly", "Community Day", 5 }
                });

            migrationBuilder.InsertData(
                table: "Venues_1046",
                columns: new[] { "Id", "Capacity", "ContactEmail", "HasParking", "Name" },
                values: new object[,]
                {
                    { 1, 500, "contact@dhakaconv.com", true, "Dhaka Convention" },
                    { 2, 300, null, false, "Chittagong Hall" },
                    { 3, 200, "info@sylhetcenter.com", true, "Sylhet Center" },
                    { 4, 700, null, true, "Rajshahi Arena" },
                    { 5, 150, "team@khulnaplaza.com", false, "Khulna Plaza" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendees_1046");

            migrationBuilder.DropTable(
                name: "Events_1046");

            migrationBuilder.DropTable(
                name: "Venues_1046");
        }
    }
}
