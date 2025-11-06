ALTER TABLE "Job" ADD "IsProject" boolean;

CREATE TABLE "UserProject" (
    "Id" uuid NOT NULL,
    "UserProfileId" uuid NOT NULL,
    "ProjectId" uuid NOT NULL,
    "DeletedBy" text,
    "DeletedDate" timestamp with time zone,
    "IsDeleted" boolean,
    "CreatedBy" uuid NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "ModifiedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_UserProject" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_UserProject_Job_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Job" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_UserProject_UserProfile_UserProfileId" FOREIGN KEY ("UserProfileId") REFERENCES "UserProfile" ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_UserProject_ProjectId" ON "UserProject" ("ProjectId");

CREATE INDEX "IX_UserProject_UserProfileId" ON "UserProject" ("UserProfileId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250908042757_AddUserProjectTable', '9.0.8');