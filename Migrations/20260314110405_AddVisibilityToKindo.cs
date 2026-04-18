using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kindo_.Migrations
{
    /// <inheritdoc />
    public partial class AddVisibilityToKindo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Visibility",
                table: "Kindos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Visibility",
                table: "Kindos");
        }
    }
}
