using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyShop.Migrations
{
    /// <inheritdoc />
    public partial class FixPurchase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Perchases_Bicycles_BicycleId1",
                table: "Perchases");

            migrationBuilder.DropIndex(
                name: "IX_Perchases_BicycleId1",
                table: "Perchases");

            migrationBuilder.DropColumn(
                name: "BicycleId1",
                table: "Perchases");

            migrationBuilder.AlterColumn<int>(
                name: "BicycleId",
                table: "Perchases",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Perchases_BicycleId",
                table: "Perchases",
                column: "BicycleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Perchases_Bicycles_BicycleId",
                table: "Perchases",
                column: "BicycleId",
                principalTable: "Bicycles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Perchases_Bicycles_BicycleId",
                table: "Perchases");

            migrationBuilder.DropIndex(
                name: "IX_Perchases_BicycleId",
                table: "Perchases");

            migrationBuilder.AlterColumn<string>(
                name: "BicycleId",
                table: "Perchases",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "BicycleId1",
                table: "Perchases",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Perchases_BicycleId1",
                table: "Perchases",
                column: "BicycleId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Perchases_Bicycles_BicycleId1",
                table: "Perchases",
                column: "BicycleId1",
                principalTable: "Bicycles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
