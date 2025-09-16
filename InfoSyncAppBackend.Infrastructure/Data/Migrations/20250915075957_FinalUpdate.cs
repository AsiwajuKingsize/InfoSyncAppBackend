using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfoSyncAppBackend.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class FinalUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MemberContactAnalytics_MemberContactUpdateId",
                table: "MemberContactAnalytics");

            migrationBuilder.CreateIndex(
                name: "IX_MemberContactAnalytics_MemberContactUpdateId",
                table: "MemberContactAnalytics",
                column: "MemberContactUpdateId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MemberContactAnalytics_MemberContactUpdateId",
                table: "MemberContactAnalytics");

            migrationBuilder.CreateIndex(
                name: "IX_MemberContactAnalytics_MemberContactUpdateId",
                table: "MemberContactAnalytics",
                column: "MemberContactUpdateId");
        }
    }
}
