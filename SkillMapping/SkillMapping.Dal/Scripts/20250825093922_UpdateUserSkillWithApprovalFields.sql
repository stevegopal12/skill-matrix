ALTER TABLE "UserProfile" DROP CONSTRAINT "FK_UserProfile_MasterData_DepartmentId";

ALTER TABLE "UserProfile" DROP CONSTRAINT "FK_UserProfile_Job_JobId";

ALTER TABLE "UserSkill" DROP CONSTRAINT "FK_UserSkill_MasterData_SkillLevelId";

DROP INDEX "IX_UserSkill_UserProfileId_SkillId";

UPDATE "UserSkill" SET "SkillLevelId" = '00000000-0000-0000-0000-000000000000' WHERE "SkillLevelId" IS NULL;
ALTER TABLE "UserSkill" ALTER COLUMN "SkillLevelId" SET NOT NULL;
ALTER TABLE "UserSkill" ALTER COLUMN "SkillLevelId" SET DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE "UserSkill" ALTER COLUMN "Id" DROP DEFAULT;

ALTER TABLE "UserSkill" ADD "ApprovedById" uuid;

ALTER TABLE "UserSkill" ADD "ApprovedDate" timestamp with time zone;

ALTER TABLE "UserSkill" ADD "RejectionReason" text;

ALTER TABLE "UserSkill" ADD "Status" integer NOT NULL DEFAULT 0;

ALTER TABLE "UserProfile" ALTER COLUMN "Id" DROP DEFAULT;

CREATE INDEX "IX_UserSkill_ApprovedById" ON "UserSkill" ("ApprovedById");

CREATE INDEX "IX_UserSkill_UserProfileId" ON "UserSkill" ("UserProfileId");

ALTER TABLE "UserProfile" ADD CONSTRAINT "FK_UserProfile_MasterData_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES "MasterData" ("Id");

ALTER TABLE "UserProfile" ADD CONSTRAINT "FK_UserProfile_Job_JobId" FOREIGN KEY ("JobId") REFERENCES "Job" ("Id");

ALTER TABLE "UserSkill" ADD CONSTRAINT "FK_UserSkill_MasterData_SkillLevelId" FOREIGN KEY ("SkillLevelId") REFERENCES "MasterData" ("Id") ON DELETE CASCADE;

ALTER TABLE "UserSkill" ADD CONSTRAINT "FK_UserSkill_The_Users_ApprovedById" FOREIGN KEY ("ApprovedById") REFERENCES "The_Users" ("Id");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250825093922_UpdateUserSkillWithApprovalFields', '9.0.8');