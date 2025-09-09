using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shoes_Telegram_bot_WpfApp.Migrations
{
    /// <inheritdoc />
    public partial class AddSizes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ShoesId",
                table: "Sizes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sizes_ShoesId",
                table: "Sizes",
                column: "ShoesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sizes_Shoes_ShoesId",
                table: "Sizes",
                column: "ShoesId",
                principalTable: "Shoes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sizes_Shoes_ShoesId",
                table: "Sizes");

            migrationBuilder.DropIndex(
                name: "IX_Sizes_ShoesId",
                table: "Sizes");

            migrationBuilder.DropColumn(
                name: "ShoesId",
                table: "Sizes");
        }
    }
}
