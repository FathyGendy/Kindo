using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kindo_.Migrations
{
    /// <inheritdoc />
    public partial class AddUserLastSeenAtUtc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastSeenAtUtc",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastSeenAtUtc",
                table: "AspNetUsers");
        }
    }
}
