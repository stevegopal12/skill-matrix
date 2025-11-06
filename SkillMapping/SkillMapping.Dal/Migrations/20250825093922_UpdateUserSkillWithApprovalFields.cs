using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillMapping.Dal.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserSkillWithApprovalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProfile_MasterData_DepartmentId",
                table: "UserProfile");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProfile_Job_JobId",
                table: "UserProfile");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSkill_MasterData_SkillLevelId",
                table: "UserSkill");

            migrationBuilder.DropIndex(
                name: "IX_UserSkill_UserProfileId_SkillId",
                table: "UserSkill");

            migrationBuilder.AlterColumn<Guid>(
                name: "SkillLevelId",
                table: "UserSkill",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "UserSkill",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldDefaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<Guid>(
                name: "ApprovedById",
                table: "UserSkill",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "UserSkill",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "UserSkill",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "UserSkill",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "UserProfile",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldDefaultValueSql: "gen_random_uuid()");

            migrationBuilder.CreateIndex(
                name: "IX_UserSkill_ApprovedById",
                table: "UserSkill",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_UserSkill_UserProfileId",
                table: "UserSkill",
                column: "UserProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProfile_MasterData_DepartmentId",
                table: "UserProfile",
                column: "DepartmentId",
                principalTable: "MasterData",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProfile_Job_JobId",
                table: "UserProfile",
                column: "JobId",
                principalTable: "Job",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserSkill_MasterData_SkillLevelId",
                table: "UserSkill",
                column: "SkillLevelId",
                principalTable: "MasterData",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserSkill_The_Users_ApprovedById",
                table: "UserSkill",
                column: "ApprovedById",
                principalTable: "The_Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProfile_MasterData_DepartmentId",
                table: "UserProfile");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProfile_Job_JobId",
                table: "UserProfile");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSkill_MasterData_SkillLevelId",
                table: "UserSkill");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSkill_The_Users_ApprovedById",
                table: "UserSkill");

            migrationBuilder.DropIndex(
                name: "IX_UserSkill_ApprovedById",
                table: "UserSkill");

            migrationBuilder.DropIndex(
                name: "IX_UserSkill_UserProfileId",
                table: "UserSkill");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "UserSkill");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "UserSkill");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "UserSkill");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "UserSkill");

            migrationBuilder.AlterColumn<Guid>(
                name: "SkillLevelId",
                table: "UserSkill",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "UserSkill",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "UserProfile",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.CreateIndex(
                name: "IX_UserSkill_UserProfileId_SkillId",
                table: "UserSkill",
                columns: new[] { "UserProfileId", "SkillId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProfile_MasterData_DepartmentId",
                table: "UserProfile",
                column: "DepartmentId",
                principalTable: "MasterData",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProfile_Job_JobId",
                table: "UserProfile",
                column: "JobId",
                principalTable: "Job",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_UserSkill_MasterData_SkillLevelId",
                table: "UserSkill",
                column: "SkillLevelId",
                principalTable: "MasterData",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
