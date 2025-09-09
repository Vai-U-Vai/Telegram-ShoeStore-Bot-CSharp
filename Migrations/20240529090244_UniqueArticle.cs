using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shoes_Telegram_bot_WpfApp.Migrations
{
    /// <inheritdoc />
    public partial class UniqueArticle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Article",
                table: "Shoes",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Shoes_Article",
                table: "Shoes",
                column: "Article",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Shoes_Article",
                table: "Shoes");

            migrationBuilder.AlterColumn<string>(
                name: "Article",
                table: "Shoes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
