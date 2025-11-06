using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillMapping.Dal.Migrations
{
    /// <inheritdoc />
    public partial class AddSubDescriptionForBadge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SubDescription",
                table: "Badge",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SubDescription",
                table: "Badge");
        }
    }
}
