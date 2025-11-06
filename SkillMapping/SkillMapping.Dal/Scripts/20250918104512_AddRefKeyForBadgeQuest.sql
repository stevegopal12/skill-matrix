

ALTER TABLE "BadgeQuest" ADD "BadgeId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

CREATE INDEX "IX_BadgeQuest_BadgeId" ON "BadgeQuest" ("BadgeId");

ALTER TABLE "BadgeQuest" ADD CONSTRAINT "FK_BadgeQuest_Badge_BadgeId" FOREIGN KEY ("BadgeId") REFERENCES "Badge" ("Id") ON DELETE CASCADE;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250918104512_AddRefKeyForBadgeQuest', '9.0.8');

