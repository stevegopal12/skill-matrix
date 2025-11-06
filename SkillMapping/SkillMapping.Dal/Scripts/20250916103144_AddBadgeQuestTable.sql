CREATE TABLE "BadgeQuest" (
    "Id" uuid NOT NULL,
    "QuestId" uuid NOT NULL,
    "UserProfileId" uuid NOT NULL,
    "CreatedBy" uuid NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "ModifiedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone NOT NULL,
    "DeletedBy" text,
    "DeletedDate" timestamp with time zone,
    "IsDeleted" boolean,
    CONSTRAINT "PK_BadgeQuest" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_BadgeQuest_Quest_QuestId" FOREIGN KEY ("QuestId") REFERENCES "Quest" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_BadgeQuest_UserProfile_UserProfileId" FOREIGN KEY ("UserProfileId") REFERENCES "UserProfile" ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_BadgeQuest_QuestId" ON "BadgeQuest" ("QuestId");

CREATE INDEX "IX_BadgeQuest_UserProfileId" ON "BadgeQuest" ("UserProfileId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250916103144_AddBadgeQuestTable', '9.0.8');