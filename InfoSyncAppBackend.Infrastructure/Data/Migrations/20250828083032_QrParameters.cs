using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfoSyncAppBackend.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class QrParameters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfBirth",
                table: "MemberContactUpdates",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddColumn<string>(
                name: "QRParameter1",
                table: "MemberContactUpdates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QRParameter2",
                table: "MemberContactUpdates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QRParameter3",
                table: "MemberContactUpdates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QRParameter4",
                table: "MemberContactUpdates",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QRParameter1",
                table: "MemberContactUpdates");

            migrationBuilder.DropColumn(
                name: "QRParameter2",
                table: "MemberContactUpdates");

            migrationBuilder.DropColumn(
                name: "QRParameter3",
                table: "MemberContactUpdates");

            migrationBuilder.DropColumn(
                name: "QRParameter4",
                table: "MemberContactUpdates");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DateOfBirth",
                table: "MemberContactUpdates",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");
        }
    }
}
