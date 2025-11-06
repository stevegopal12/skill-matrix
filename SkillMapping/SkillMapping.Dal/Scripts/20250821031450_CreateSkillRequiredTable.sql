
CREATE TABLE "SkillRequired" (
    "Id" uuid NOT NULL,
    "JobId" uuid NOT NULL,
    "SkillId" uuid NOT NULL,
    "RequiredLevelId" uuid NOT NULL,
    "DeletedBy" text,
    "DeletedDate" timestamp with time zone,
    "IsDeleted" boolean,
    "CreatedBy" uuid NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "ModifiedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_SkillRequired" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_SkillRequired_MasterData_RequiredLevelId" FOREIGN KEY ("RequiredLevelId") REFERENCES "MasterData" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_SkillRequired_Job_JobId" FOREIGN KEY ("JobId") REFERENCES "Job" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_SkillRequired_Skills_SkillId" FOREIGN KEY ("SkillId") REFERENCES "Skills" ("SkillId") ON DELETE CASCADE
);

CREATE INDEX "IX_SkillRequired_JobId" ON "SkillRequired" ("JobId");

CREATE INDEX "IX_SkillRequired_RequiredLevelId" ON "SkillRequired" ("RequiredLevelId");

CREATE INDEX "IX_SkillRequired_SkillId" ON "SkillRequired" ("SkillId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250821031450_CreateSkillRequiredTable', '9.0.8');


