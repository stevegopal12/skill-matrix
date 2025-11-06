

ALTER TABLE "BadgeQuest" ADD "Passed" boolean NOT NULL DEFAULT FALSE;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250917023037_AddMissingFeildIntoBadgeQuestTable', '9.0.8');


