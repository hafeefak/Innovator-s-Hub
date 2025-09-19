using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnovatorsHub.Migrations
{
    /// <inheritdoc />
    public partial class Investor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Likes_Users_InvestorId",
                table: "Likes");

            migrationBuilder.DropForeignKey(
                name: "FK_Saves_Users_InvestorId",
                table: "Saves");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_Likes_Users_InvestorId",
                table: "Likes",
                column: "InvestorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Saves_Users_InvestorId",
                table: "Saves",
                column: "InvestorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Likes_Users_InvestorId",
                table: "Likes");

            migrationBuilder.DropForeignKey(
                name: "FK_Saves_Users_InvestorId",
                table: "Saves");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddForeignKey(
                name: "FK_Likes_Users_InvestorId",
                table: "Likes",
                column: "InvestorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Saves_Users_InvestorId",
                table: "Saves",
                column: "InvestorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
