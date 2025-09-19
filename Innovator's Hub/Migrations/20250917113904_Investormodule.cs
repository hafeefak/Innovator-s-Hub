using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnovatorsHub.Migrations
{
    /// <inheritdoc />
    public partial class Investormodule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ideas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ideas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ideas_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromUserId = table.Column<int>(type: "int", nullable: false),
                    ToUserId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Users_FromUserId",
                        column: x => x.FromUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Messages_Users_ToUserId",
                        column: x => x.ToUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
    name: "Likes",
    columns: table => new
    {
        Id = table.Column<int>(type: "int", nullable: false)
            .Annotation("SqlServer:Identity", "1, 1"),
        IdeaId = table.Column<int>(type: "int", nullable: false),
        InvestorId = table.Column<int>(type: "int", nullable: false)
    },
    constraints: table =>
    {
        table.PrimaryKey("PK_Likes", x => x.Id);
        table.ForeignKey(
            name: "FK_Likes_Ideas_IdeaId",
            column: x => x.IdeaId,
            principalTable: "Ideas",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade); // keep cascade here
        table.ForeignKey(
            name: "FK_Likes_Users_InvestorId",
            column: x => x.InvestorId,
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.NoAction); // IMPORTANT: change to NoAction
    });


            migrationBuilder.CreateTable(
     name: "Saves",
     columns: table => new
     {
         Id = table.Column<int>(type: "int", nullable: false)
             .Annotation("SqlServer:Identity", "1, 1"),
         IdeaId = table.Column<int>(type: "int", nullable: false),
         InvestorId = table.Column<int>(type: "int", nullable: false)
     },
     constraints: table =>
     {
         table.PrimaryKey("PK_Saves", x => x.Id);
         table.ForeignKey(
             name: "FK_Saves_Ideas_IdeaId",
             column: x => x.IdeaId,
             principalTable: "Ideas",
             principalColumn: "Id",
             onDelete: ReferentialAction.Cascade); // keep cascade here
         table.ForeignKey(
             name: "FK_Saves_Users_InvestorId",
             column: x => x.InvestorId,
             principalTable: "Users",
             principalColumn: "Id",
             onDelete: ReferentialAction.NoAction); // IMPORTANT: change to NoAction
     });


            migrationBuilder.CreateIndex(
                name: "IX_Ideas_UserId",
                table: "Ideas",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Likes_IdeaId",
                table: "Likes",
                column: "IdeaId");

            migrationBuilder.CreateIndex(
                name: "IX_Likes_InvestorId",
                table: "Likes",
                column: "InvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_FromUserId",
                table: "Messages",
                column: "FromUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ToUserId",
                table: "Messages",
                column: "ToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Saves_IdeaId",
                table: "Saves",
                column: "IdeaId");

            migrationBuilder.CreateIndex(
                name: "IX_Saves_InvestorId",
                table: "Saves",
                column: "InvestorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Likes");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Saves");

            migrationBuilder.DropTable(
                name: "Ideas");
        }
    }
}
