
ALTER TABLE "Job" ADD "DecDescription" text NOT NULL DEFAULT '';

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250908063425_AddDecriptionForJobTable', '9.0.8');
