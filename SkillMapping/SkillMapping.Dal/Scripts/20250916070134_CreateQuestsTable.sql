CREATE TABLE "Quest" (
    "Id" uuid NOT NULL,
    "BadgeId" uuid NOT NULL,
    "SkillId" uuid NOT NULL,
    "SkillLevelId" uuid NOT NULL,
    "CreatedBy" uuid NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "ModifiedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone NOT NULL,
    "DeletedBy" text,
    "DeletedDate" timestamp with time zone,
    "IsDeleted" boolean,
    CONSTRAINT "PK_Quest" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Quest_MasterData_SkillLevelId" FOREIGN KEY ("SkillLevelId") REFERENCES "MasterData" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_Quest_Badge_BadgeId" FOREIGN KEY ("BadgeId") REFERENCES "Badge" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_Quest_Skills_SkillId" FOREIGN KEY ("SkillId") REFERENCES "Skills" ("SkillId") ON DELETE CASCADE
);

CREATE INDEX "IX_Quest_BadgeId" ON "Quest" ("BadgeId");

CREATE INDEX "IX_Quest_SkillId" ON "Quest" ("SkillId");

CREATE INDEX "IX_Quest_SkillLevelId" ON "Quest" ("SkillLevelId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250916070134_CreateQuestsTable', '9.0.8');