CREATE TABLE "MasterData" (
    "Id" uuid NOT NULL,
    "Type" integer NOT NULL,
    "TypeEnum" character varying(100) NOT NULL,
    "Value" character varying(200) NOT NULL,
    "DisplayValue" character varying(200) NOT NULL,
    "IsActive" boolean NOT NULL,
    "Title" character varying(200) NOT NULL,
    "DisplayOrder" integer NOT NULL,
    "DeletedBy" text,
    "DeletedDate" timestamp with time zone,
    "IsDeleted" boolean,
    "CreatedBy" uuid NOT NULL,
    "CreatedDate" timestamp with time zone NOT NULL,
    "ModifiedBy" uuid NOT NULL,
    "ModifiedDate" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_MasterData" PRIMARY KEY ("Id")
);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250814053743_CreateMasterDataTable', '9.0.8');
