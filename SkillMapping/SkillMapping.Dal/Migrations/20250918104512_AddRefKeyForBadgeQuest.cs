using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillMapping.Dal.Migrations
{
    /// <inheritdoc />
    public partial class AddRefKeyForBadgeQuest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BadgeId",
                table: "BadgeQuest",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_BadgeQuest_BadgeId",
                table: "BadgeQuest",
                column: "BadgeId");

            migrationBuilder.AddForeignKey(
                name: "FK_BadgeQuest_Badge_BadgeId",
                table: "BadgeQuest",
                column: "BadgeId",
                principalTable: "Badge",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BadgeQuest_Badge_BadgeId",
                table: "BadgeQuest");

            migrationBuilder.DropIndex(
                name: "IX_BadgeQuest_BadgeId",
                table: "BadgeQuest");

            migrationBuilder.DropColumn(
                name: "BadgeId",
                table: "BadgeQuest");
        }
    }
}
