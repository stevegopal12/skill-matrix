CREATE TABLE "Rank" (
    "Id" uuid NOT NULL,
    "UserProfileId" uuid NOT NULL,
    "TotalPoint" integer NOT NULL,
    "TotalBadgePassed" integer NOT NULL,
    "CreatedBy" uuid NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "ModifiedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone NOT NULL,
    "DeletedBy" text,
    "DeletedDate" timestamp with time zone,
    "IsDeleted" boolean,
    CONSTRAINT "PK_Rank" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Rank_UserProfile_UserProfileId" FOREIGN KEY ("UserProfileId") REFERENCES "UserProfile" ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_Rank_UserProfileId" ON "Rank" ("UserProfileId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250918094059_AddRankTable', '9.0.8');
