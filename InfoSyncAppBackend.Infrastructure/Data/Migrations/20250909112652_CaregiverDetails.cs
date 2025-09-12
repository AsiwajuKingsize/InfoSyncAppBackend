using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfoSyncAppBackend.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class CaregiverDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CaregiverEmail",
                table: "MemberContactUpdates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaregiverFirstName",
                table: "MemberContactUpdates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaregiverLastName",
                table: "MemberContactUpdates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaregiverPhoneNumber",
                table: "MemberContactUpdates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaregiverPhoneType",
                table: "MemberContactUpdates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaregiverSuffix",
                table: "MemberContactUpdates",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CaregiverEmail",
                table: "MemberContactUpdates");

            migrationBuilder.DropColumn(
                name: "CaregiverFirstName",
                table: "MemberContactUpdates");

            migrationBuilder.DropColumn(
                name: "CaregiverLastName",
                table: "MemberContactUpdates");

            migrationBuilder.DropColumn(
                name: "CaregiverPhoneNumber",
                table: "MemberContactUpdates");

            migrationBuilder.DropColumn(
                name: "CaregiverPhoneType",
                table: "MemberContactUpdates");

            migrationBuilder.DropColumn(
                name: "CaregiverSuffix",
                table: "MemberContactUpdates");
        }
    }
}
