ALTER TABLE "UserSkill" ADD "Certification" text;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250904090417_AddCertificationToSkillRequest', '9.0.8');