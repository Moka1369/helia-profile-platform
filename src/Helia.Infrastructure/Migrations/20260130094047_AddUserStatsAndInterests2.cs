using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Helia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserStatsAndInterests2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserInterest_Users_UserId",
                table: "UserInterest");

            migrationBuilder.DropForeignKey(
                name: "FK_UserStat_Users_UserId",
                table: "UserStat");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserStat",
                table: "UserStat");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserInterest",
                table: "UserInterest");

            migrationBuilder.RenameTable(
                name: "UserStat",
                newName: "UserStats");

            migrationBuilder.RenameTable(
                name: "UserInterest",
                newName: "UserInterests");

            migrationBuilder.RenameIndex(
                name: "IX_UserStat_UserId",
                table: "UserStats",
                newName: "IX_UserStats_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserInterest_UserId",
                table: "UserInterests",
                newName: "IX_UserInterests_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserStats",
                table: "UserStats",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserInterests",
                table: "UserInterests",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserInterests_Users_UserId",
                table: "UserInterests",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserStats_Users_UserId",
                table: "UserStats",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserInterests_Users_UserId",
                table: "UserInterests");

            migrationBuilder.DropForeignKey(
                name: "FK_UserStats_Users_UserId",
                table: "UserStats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserStats",
                table: "UserStats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserInterests",
                table: "UserInterests");

            migrationBuilder.RenameTable(
                name: "UserStats",
                newName: "UserStat");

            migrationBuilder.RenameTable(
                name: "UserInterests",
                newName: "UserInterest");

            migrationBuilder.RenameIndex(
                name: "IX_UserStats_UserId",
                table: "UserStat",
                newName: "IX_UserStat_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserInterests_UserId",
                table: "UserInterest",
                newName: "IX_UserInterest_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserStat",
                table: "UserStat",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserInterest",
                table: "UserInterest",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserInterest_Users_UserId",
                table: "UserInterest",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserStat_Users_UserId",
                table: "UserStat",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
