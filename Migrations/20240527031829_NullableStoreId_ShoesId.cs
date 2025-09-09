using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shoes_Telegram_bot_WpfApp.Migrations
{
    /// <inheritdoc />
    public partial class NullableStoreId_ShoesId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stores_Shoes_ShoesId",
                table: "Stores");

            migrationBuilder.AlterColumn<int>(
                name: "ShoesId",
                table: "Stores",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Stores_Shoes_ShoesId",
                table: "Stores",
                column: "ShoesId",
                principalTable: "Shoes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stores_Shoes_ShoesId",
                table: "Stores");

            migrationBuilder.AlterColumn<int>(
                name: "ShoesId",
                table: "Stores",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Stores_Shoes_ShoesId",
                table: "Stores",
                column: "ShoesId",
                principalTable: "Shoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
