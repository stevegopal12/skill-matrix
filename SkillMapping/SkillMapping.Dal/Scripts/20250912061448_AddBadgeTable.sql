
CREATE TABLE "Badge" (
    "Id" uuid NOT NULL,
    "Name" text NOT NULL,
    "Description" text NOT NULL,
    "ImgPath" text NOT NULL,
    "Point" integer NOT NULL,
    "CreatedBy" uuid NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "ModifiedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone NOT NULL,
    "DeletedBy" text,
    "DeletedDate" timestamp with time zone,
    "IsDeleted" boolean,
    CONSTRAINT "PK_Badge" PRIMARY KEY ("Id")
);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250912061448_AddBadgeTable', '9.0.8');



