CREATE TABLE "UserProfile" (
    "Id" uuid NOT NULL DEFAULT (gen_random_uuid()),
    "UserId" uuid NOT NULL,
    "JobId" uuid,
    "DepartmentId" uuid,
    "DeletedBy" text,
    "DeletedDate" timestamp with time zone,
    "IsDeleted" boolean,
    "CreatedBy" uuid NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "ModifiedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_UserProfile" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_UserProfile_MasterData_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES "MasterData" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_UserProfile_The_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "The_Users" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_UserProfile_Job_JobId" FOREIGN KEY ("JobId") REFERENCES "Job" ("Id") ON DELETE SET NULL
);

CREATE TABLE "UserSkill" (
    "Id" uuid NOT NULL DEFAULT (gen_random_uuid()),
    "UserProfileId" uuid NOT NULL,
    "SkillId" uuid NOT NULL,
    "SkillLevelId" uuid,
    "DeletedBy" text,
    "DeletedDate" timestamp with time zone,
    "IsDeleted" boolean,
    "CreatedBy" uuid NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "ModifiedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_UserSkill" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_UserSkill_MasterData_SkillLevelId" FOREIGN KEY ("SkillLevelId") REFERENCES "MasterData" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_UserSkill_Skills_SkillId" FOREIGN KEY ("SkillId") REFERENCES "Skills" ("SkillId") ON DELETE CASCADE,
    CONSTRAINT "FK_UserSkill_UserProfile_UserProfileId" FOREIGN KEY ("UserProfileId") REFERENCES "UserProfile" ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_UserProfile_DepartmentId" ON "UserProfile" ("DepartmentId");

CREATE INDEX "IX_UserProfile_JobId" ON "UserProfile" ("JobId");

CREATE UNIQUE INDEX "IX_UserProfile_UserId" ON "UserProfile" ("UserId");

CREATE INDEX "IX_UserSkill_SkillId" ON "UserSkill" ("SkillId");

CREATE INDEX "IX_UserSkill_SkillLevelId" ON "UserSkill" ("SkillLevelId");

CREATE UNIQUE INDEX "IX_UserSkill_UserProfileId_SkillId" ON "UserSkill" ("UserProfileId", "SkillId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250819163744_CreateEmployeeTable', '9.0.8');