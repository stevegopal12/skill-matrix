ALTER TABLE "Badge" ADD "SubDescription" text;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250918094258_AddSubDescriptionForBadge', '9.0.8');