ALTER TABLE "MasterData" ALTER COLUMN "Value" TYPE text;

ALTER TABLE "MasterData" ALTER COLUMN "TypeEnum" TYPE text;

ALTER TABLE "MasterData" ALTER COLUMN "Title" TYPE text;

ALTER TABLE "MasterData" ALTER COLUMN "DisplayValue" TYPE text;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250815034006_UpdateMasterToNvarcharMax', '9.0.8');