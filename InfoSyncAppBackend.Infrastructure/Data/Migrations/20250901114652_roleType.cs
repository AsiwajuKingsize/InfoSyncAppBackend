using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfoSyncAppBackend.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class roleType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "MemberContactUpdates",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                table: "MemberContactUpdates");
        }
    }
}
