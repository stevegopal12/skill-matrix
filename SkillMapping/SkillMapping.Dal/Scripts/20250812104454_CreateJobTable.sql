
CREATE TABLE "Job" (
    "Id" uuid NOT NULL,
    "Name" text NOT NULL,
    "DeletedBy" text,
    "DeletedDate" timestamp with time zone,
    "IsDeleted" boolean,
    "CreatedBy" uuid NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "ModifiedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_Job" PRIMARY KEY ("Id")
);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250812104454_CreateJobTable', '9.0.8');
