using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kindo_.Migrations
{
    /// <inheritdoc />
    public partial class FixSavedKindoCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SavedKindos_Kindos_KindoActId",
                table: "SavedKindos");

            migrationBuilder.AddForeignKey(
                name: "FK_SavedKindos_Kindos_KindoActId",
                table: "SavedKindos",
                column: "KindoActId",
                principalTable: "Kindos",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SavedKindos_Kindos_KindoActId",
                table: "SavedKindos");

            migrationBuilder.AddForeignKey(
                name: "FK_SavedKindos_Kindos_KindoActId",
                table: "SavedKindos",
                column: "KindoActId",
                principalTable: "Kindos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
