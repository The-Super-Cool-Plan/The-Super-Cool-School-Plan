using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TSCSP.Core.Migrations
{
    /// <inheritdoc />
    public partial class AppContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Types_Users_TestModelid",
                table: "Types");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Users",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "TestModelid",
                table: "Types",
                newName: "TestModelId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Types",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Types_TestModelid",
                table: "Types",
                newName: "IX_Types_TestModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Types_Users_TestModelId",
                table: "Types",
                column: "TestModelId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Types_Users_TestModelId",
                table: "Types");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Users",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TestModelId",
                table: "Types",
                newName: "TestModelid");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Types",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_Types_TestModelId",
                table: "Types",
                newName: "IX_Types_TestModelid");

            migrationBuilder.AddForeignKey(
                name: "FK_Types_Users_TestModelid",
                table: "Types",
                column: "TestModelid",
                principalTable: "Users",
                principalColumn: "id");
        }
    }
}
