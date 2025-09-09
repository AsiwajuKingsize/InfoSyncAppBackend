using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfoSyncAppBackend.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MembershipAnaytics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AgreedToCall",
                table: "MemberContactUpdates",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "LocationLatitude",
                table: "MemberContactUpdates",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LocationLongitude",
                table: "MemberContactUpdates",
                type: "numeric",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MemberContactAnalytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LocationLatitude = table.Column<decimal>(type: "numeric", nullable: true),
                    LocationLongitude = table.Column<decimal>(type: "numeric", nullable: true),
                    IPAddress = table.Column<string>(type: "text", nullable: true),
                    OSAndBrowser = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberContactAnalytics", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MemberContactAnalytics");

            migrationBuilder.DropColumn(
                name: "AgreedToCall",
                table: "MemberContactUpdates");

            migrationBuilder.DropColumn(
                name: "LocationLatitude",
                table: "MemberContactUpdates");

            migrationBuilder.DropColumn(
                name: "LocationLongitude",
                table: "MemberContactUpdates");
        }
    }
}
