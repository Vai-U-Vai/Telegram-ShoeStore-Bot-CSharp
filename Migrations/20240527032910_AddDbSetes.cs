using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shoes_Telegram_bot_WpfApp.Migrations
{
    /// <inheritdoc />
    public partial class AddDbSetes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShoeSize_Shoes_ShoesId",
                table: "ShoeSize");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoeSize_Size_SizeId",
                table: "ShoeSize");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoeSize_Stores_StoreId",
                table: "ShoeSize");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Size",
                table: "Size");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ShoeSize",
                table: "ShoeSize");

            migrationBuilder.RenameTable(
                name: "Size",
                newName: "Sizes");

            migrationBuilder.RenameTable(
                name: "ShoeSize",
                newName: "ShoeSizes");

            migrationBuilder.RenameIndex(
                name: "IX_ShoeSize_StoreId",
                table: "ShoeSizes",
                newName: "IX_ShoeSizes_StoreId");

            migrationBuilder.RenameIndex(
                name: "IX_ShoeSize_SizeId",
                table: "ShoeSizes",
                newName: "IX_ShoeSizes_SizeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Sizes",
                table: "Sizes",
                column: "SizeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ShoeSizes",
                table: "ShoeSizes",
                columns: new[] { "ShoesId", "SizeId", "StoreId" });

            migrationBuilder.AddForeignKey(
                name: "FK_ShoeSizes_Shoes_ShoesId",
                table: "ShoeSizes",
                column: "ShoesId",
                principalTable: "Shoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoeSizes_Sizes_SizeId",
                table: "ShoeSizes",
                column: "SizeId",
                principalTable: "Sizes",
                principalColumn: "SizeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoeSizes_Stores_StoreId",
                table: "ShoeSizes",
                column: "StoreId",
                principalTable: "Stores",
                principalColumn: "StoreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShoeSizes_Shoes_ShoesId",
                table: "ShoeSizes");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoeSizes_Sizes_SizeId",
                table: "ShoeSizes");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoeSizes_Stores_StoreId",
                table: "ShoeSizes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Sizes",
                table: "Sizes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ShoeSizes",
                table: "ShoeSizes");

            migrationBuilder.RenameTable(
                name: "Sizes",
                newName: "Size");

            migrationBuilder.RenameTable(
                name: "ShoeSizes",
                newName: "ShoeSize");

            migrationBuilder.RenameIndex(
                name: "IX_ShoeSizes_StoreId",
                table: "ShoeSize",
                newName: "IX_ShoeSize_StoreId");

            migrationBuilder.RenameIndex(
                name: "IX_ShoeSizes_SizeId",
                table: "ShoeSize",
                newName: "IX_ShoeSize_SizeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Size",
                table: "Size",
                column: "SizeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ShoeSize",
                table: "ShoeSize",
                columns: new[] { "ShoesId", "SizeId", "StoreId" });

            migrationBuilder.AddForeignKey(
                name: "FK_ShoeSize_Shoes_ShoesId",
                table: "ShoeSize",
                column: "ShoesId",
                principalTable: "Shoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoeSize_Size_SizeId",
                table: "ShoeSize",
                column: "SizeId",
                principalTable: "Size",
                principalColumn: "SizeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoeSize_Stores_StoreId",
                table: "ShoeSize",
                column: "StoreId",
                principalTable: "Stores",
                principalColumn: "StoreId");
        }
    }
}
