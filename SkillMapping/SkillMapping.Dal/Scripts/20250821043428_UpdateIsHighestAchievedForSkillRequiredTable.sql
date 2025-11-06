
ALTER TABLE "SkillRequired" ADD "IsHighestAchieved" boolean NOT NULL DEFAULT FALSE;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250821043428_UpdateIsHighestAchievedForSkillRequiredTable', '9.0.8');