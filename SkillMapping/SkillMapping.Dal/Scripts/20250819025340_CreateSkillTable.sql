

CREATE TABLE "Skills" (
    "SkillId" uuid NOT NULL,
    "SkillName" character varying(200) NOT NULL,
    "CategoryId" uuid NOT NULL,
    "DeletedBy" text,
    "DeletedDate" timestamp with time zone,
    "IsDeleted" boolean,
    "CreatedBy" uuid NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "ModifiedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_Skills" PRIMARY KEY ("SkillId"),
    CONSTRAINT "FK_Skills_MasterData_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "MasterData" ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_Skills_CategoryId" ON "Skills" ("CategoryId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250819025340_CreateSkillTable', '9.0.8');


