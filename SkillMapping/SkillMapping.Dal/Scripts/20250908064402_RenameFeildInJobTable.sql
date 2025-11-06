ALTER TABLE "Job" RENAME COLUMN "DecDescription" TO "Description";

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250908064402_RenameFeildInJobTable', '9.0.8');
