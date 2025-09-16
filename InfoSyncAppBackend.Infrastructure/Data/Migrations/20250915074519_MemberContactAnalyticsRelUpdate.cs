using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfoSyncAppBackend.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MemberContactAnalyticsRelUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MemberContactUpdates_MemberContactAnalytics_MemberContactAn~",
                table: "MemberContactUpdates");

            migrationBuilder.DropIndex(
                name: "IX_MemberContactUpdates_MemberContactAnalyticsId",
                table: "MemberContactUpdates");

            migrationBuilder.DropColumn(
                name: "MemberContactAnalyticsId",
                table: "MemberContactUpdates");

            migrationBuilder.AddColumn<Guid>(
                name: "MemberContactUpdateId",
                table: "MemberContactAnalytics",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_MemberContactAnalytics_MemberContactUpdateId",
                table: "MemberContactAnalytics",
                column: "MemberContactUpdateId");

            migrationBuilder.AddForeignKey(
                name: "FK_MemberContactAnalytics_MemberContactUpdates_MemberContactUp~",
                table: "MemberContactAnalytics",
                column: "MemberContactUpdateId",
                principalTable: "MemberContactUpdates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MemberContactAnalytics_MemberContactUpdates_MemberContactUp~",
                table: "MemberContactAnalytics");

            migrationBuilder.DropIndex(
                name: "IX_MemberContactAnalytics_MemberContactUpdateId",
                table: "MemberContactAnalytics");

            migrationBuilder.DropColumn(
                name: "MemberContactUpdateId",
                table: "MemberContactAnalytics");

            migrationBuilder.AddColumn<Guid>(
                name: "MemberContactAnalyticsId",
                table: "MemberContactUpdates",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_MemberContactUpdates_MemberContactAnalyticsId",
                table: "MemberContactUpdates",
                column: "MemberContactAnalyticsId");

            migrationBuilder.AddForeignKey(
                name: "FK_MemberContactUpdates_MemberContactAnalytics_MemberContactAn~",
                table: "MemberContactUpdates",
                column: "MemberContactAnalyticsId",
                principalTable: "MemberContactAnalytics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
