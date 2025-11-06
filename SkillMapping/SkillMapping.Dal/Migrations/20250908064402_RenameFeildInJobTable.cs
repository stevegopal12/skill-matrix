using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillMapping.Dal.Migrations
{
    /// <inheritdoc />
    public partial class RenameFeildInJobTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DecDescription",
                table: "Job",
                newName: "Description");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Job",
                newName: "DecDescription");
        }
    }
}
