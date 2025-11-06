
ALTER TABLE "Skills" ADD "SkillDescription" character varying(5000) NOT NULL DEFAULT '';

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250819041308_UpdateSkillDescriptionForSkillTable', '9.0.8');