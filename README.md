# Skill Mapping System

[![.NET](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/9.0)

[![Blazor](https://img.shields.io/badge/Blazor-Server%20%7C%20WASM-blue.svg)](https://blazor.net/)

[![MudBlazor](https://img.shields.io/badge/MudBlazor-8.10.0-blue.svg)](https://mudblazor.com/)

[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

**Built with using .NET 9.0 and Blazor**

## Overview

**Skill Mapping System** is a modern .NET 9.0 Blazor application that provides [describe your application purpose and main features]. Built with a clean architecture approach, it offers a robust foundation for enterprise-level applications.

### Key Features

- **Azure AD Integration** - Enterprise-grade authentication and authorization

- **Modern UI** - Built with MudBlazor for beautiful, responsive interfaces

- **Entity Framework Core** - Robust data access with postgresql

- **Real-time Updates** - Blazor Server and WebAssembly support

- **Responsive Design** - Currently focused on desktop functionality and UI; mobile web interface not yet prepared.

- **High Performance** - Optimized for production workloads

- **Comprehensive Logging** - NLog integration for monitoring

- **Testing Ready** - Built with testing best practices in mind

## Architecture

```

SkillMapping/

├── SkillMapping/ # Main API Project (Server)

│ ├── APIs/ # Minimal API endpoints

│ ├── Components/ # Blazor Server components

│ ├── Configuration/ # App configuration

│ ├── Services/ # Business logic services

│ └── Program.cs # Application entry point

├── SkillMapping.Client/ # Blazor WebAssembly (Client)

│ ├── Components/ # Reusable UI components

│ ├── Pages/ # Application pages

│ ├── Services/ # Client-side services (contains HTTP methods to call APIs from the server)

│ └── SharedState/ # State management (recommended to use state management classes instead of passing callback      actions between components)

├── SkillMapping.Dal/ # Data Access Layer (currently using Code First approach)

│ ├── Entities/ # Database entities

│ ├── Repositories/ # Data access patterns

│ ├── Migrations/ # Database migrations

│ └── ApplicationDbContext.cs # EF Core context

└── SkillMapping.Shared/ # Shared components

├── DTOs/ # Data transfer objects

├── Enums/ # Enumerations

└── Utilities/ # Common utilities (recommended to review existing helper functions to avoid code duplication)

```

### Design Patterns

- **Clean Architecture** - Separation of concerns with clear layers

- **Repository Pattern** - Abstracted data access

- **Dependency Injection** - IoC container for service management

- **Unit of Work** - Transaction management

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

- [PostgresSQL](https://www.postgresql.org) (Local or Azure)

- [Azure AD App Registration](https://docs.microsoft.com/en-us/azure/active-directory/develop/quickstart-register-app) `PENDING`

### Installation

1. **Clone the repository**

```bash

git clone https://github.com/stevegopal12/skill-matrix.git

cd TechnicalSkillMapSystem

```

2. **Restore dependencies**

```bash

dotnet restore

```

3. **Configure environment**

- Manage `appsettings.json`, you may separate it for the Development by creating `appsettings.Development.json`

- Update connection strings and Azure AD settings

- Set up user secrets for sensitive data

- Update the lunch configurations in `launchSettings.json`

- You may config the environment variables in `launchSettings.json` or use bash.

```bash

# Development

ASPNETCORE_ENVIRONMENT=Development



# Production

ASPNETCORE_ENVIRONMENT=Production

```

- You may config the User Secrets (Development) in `launchSettings.json` or use bash.

```bash

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your-connection-string"

dotnet user-secrets set "AzureAd:ClientSecret" "your-client-secret"

```

4. **Run database migrations**

```bash

dotnet ef database update --project SkillMapSystem.Dal

```

5. **Start the application**

- Choose Build Configuration (Debug / Release)

- You may use IIS Express or host it in IIS

_Use the Visual Studio or execute the command in terminal_

```bash

# Run the main application

dotnet run --project SkillMapSystem



# Or run client only

dotnet run --project SkillMapSystem.Client

```

6. **Access the application**

**Local Machine**: `Development`

- http://localhost:5140
- https://localhost:7076

**Remote Machine**: `Development`

Manage the `Development` & `Production` in **Environment Variables**.

## Build and Test

### Building the Application

_Use the Visual Studio or execute the command in terminal_

```bash

# Build all projects

dotnet build



# Build specific project

dotnet build SkillMapping

dotnet build SkillMapping.Client

dotnet build SkillMapping.Dal

dotnet build SkillMapping.Shared

```

### Publishing

- First of all set the Build Configuration to `Release`.

_Use the Visual Studio or execute the command in terminal_

#### Wizard

```
Right-click on SkillMapping project in the Solution Explorer and select "Publish". Choose a Publish Target "Folder".
```

#### Bash

```bash

# Publish for production

dotnet publish SkillMapping --configuration Release --output ./publish


# Publish client

dotnet publish SkillMapping.Client --configuration Release --output ./publish-client

```

- Then verify connection string in `appsettings.json`.

- At the end share the compressed publish file with the **Team Lead** to upload it on the server.

## Deployment

- Server: YOUR_SERVER_IP
- Port: YOUR_APPLICATION_PORT
- Username: hold by **Team**
- Password: hold by **Team**

As it built with using .NET 9.0, make sure the following are installed onm the server:

- dotnet-sdk
- aspnetcore-runtime
- webdeploy
- windowsdesktop-runtime
- dotnet-hosting
- postgresql-16

Notes

- Make sure IP is public
- Port must be white listed in the Network
- Create inbound & outbound roles in the Firewall

## API Documentation

The application includes comprehensive API documentation:

- **API Endpoints**: RESTful APIs following REST conventions

- **Authentication**: Microsoft Identity framework with cookie authentication (currently being implemented)

- **Authorization**: Role-based and permission-based access control

- **Minimal APIs**: The application uses **Minimal APIs**. All endpoints are declared and registered in `APIs/index.cs` for centralized management. Each API group (internal, external, upload, etc.) is initialized in this file for clarity and maintainability.

### API Response Format

All endpoints return a unified response format using the `BaseResponse` class:

```csharp
public class BaseResponse
{
    public int StatusCode { get; set; } = 200;
    public object Message { get; set; } = "";
    public object? Data { get; set; }
}
```

**Response fields:**

- `statusCode` (`int`): HTTP-like status code (e.g., 200, 400, 404, 500)
- `message` (`string|object`): Message or error description
- `data` (`object|null`): Response data (if any)

**Sample Success Response:**

```json
{
  "statusCode": 200,
  "message": "success",
  "data": {
    "id": "b1e7c1e2-8c2e-4f3a-9e2a-123456789abc",
    "name": "Backend Developer"
  }
}
```

**Sample Error Responses:**

```json
{
  "statusCode": 400,
  "message": "Invalid request data",
  "data": null
}
```

```json
{
  "statusCode": 404,
  "message": "Data not found",
  "data": null
}
```

```json
{
  "statusCode": 500,
  "message": "An unexpected error occurred",
  "data": "Exception details here"
}
```

**Response Helper Methods:**

- `DefineResponse(int statusCode, string message, object? data = null)`
- `SuccessResponse(object? data = null, string message = "success")`
- `DataNullResponse()` (404)
- `BadRequestResponse(string message)` (400)
- `NotFoundResponse(string message)` (404)
- `CatchErrorResponse(Exception e)` (500)

> All API endpoints in this system will return responses in this format for consistency and easier client integration.

### API Structure

The API is organized into several main groups, each serving a specific purpose. All endpoints are registered centrally in `APIs/index.cs` using Minimal APIs for clarity and maintainability.

```
/api/
├── /internal/   # Internal APIs (authenticated, for core business logic)
│   ├── /user            # User management (CRUD users, profile, roles, permissions)
│   ├── /mail            # Email sending and notifications
│   ├── /userSetting     # User-specific settings and preferences
│   ├── /job             # Job and position management
│   ├── /project         # Project management endpoints
│   ├── /masterdata      # Master data (reference data for dropdowns, etc.)
│   ├── /employee        # Employee records and HR data
│   ├── /skill           # Skill definitions and catalog
│   ├── /skillRequired   # Required skills for jobs/projects
│   ├── /userSkill       # User skill mapping and proficiency
│   ├── /trainingType    # Training type definitions
│   ├── /certificationType # Certification type definitions
│   ├── /userProject     # Mapping users to projects
│   ├── /badge           # Badge management (achievements, gamification)
│   ├── /quest           # Quest/task management
│   ├── /badgeQuest      # Mapping badges to quests
│   └── /rank            # Ranking and leaderboard endpoints

├── /external/   # External APIs (public, no authentication required)
│   ├── /ping            # Health check endpoint
│   └── /noauth          # Public endpoints (if any)
└──  /upload/     # File upload endpoints (documents, images, etc.)
```

**Note:**

- All endpoints are initialized in `APIs/index.cs` for centralized management.
- Internal endpoints require authentication and are protected by role/permission-based access control.
- External endpoints are public and mainly used for health checks or open data.
- Upload endpoints handle file uploads securely.
- Auth endpoints manage authentication and session lifecycle.

For more details on each endpoint's request/response structure, see the Swagger UI or refer to the API documentation.

**Detail for each endpoint:**

#### `/internal/api/file` Endpoints

| Endpoint                                        | Method | Description                                                          | Request Body / Params             |
| ----------------------------------------------- | ------ | -------------------------------------------------------------------- | --------------------------------- |
| `/internal/api/file/upload-file`                | POST   | Upload a single file (whole file, not chunked)                       | `IFormFile file`                  |
| `/internal/api/file/upload-chunk`               | POST   | Upload a file in chunks (supports resumable uploads for large files) | `IFormFile file`, `UploadFileDTO` |
| `/internal/api/file/upload-template`            | POST   | Upload a template file (special handling for templates)              | `IFormFile file`, `UploadFileDTO` |
| `/internal/api/file/upload-recently`            | GET    | Check for recently uploaded files                                    |                                   |
| `/internal/api/file/{fileUID}`                  | DELETE | Delete a file by its unique identifier                               | `Guid fileUID`                    |
| `/internal/api/file/get-newest-voyage-template` | GET    | Get the newest voyage template file                                  |                                   |
| `/internal/api/file/get-file-infor-by-path`     | GET    | Get file information by file path                                    | `string path` (query param)       |

---

##### Example: `/internal/api/file/upload-chunk` (POST)

**Description:**  
Upload a file in chunks (for large files, supports resumable uploads).

**Request:**

- Content-Type: `multipart/form-data`
- Form fields:
  - `file`: (binary file data)
  - `fileDTO`: JSON string with file metadata

**Sample Request (form-data):**

- file: _(binary file)_
- fileDTO:
  ```json
  {
    "fileName": "document.pdf",
    "totalSize": 1048576,
    "chunkIndex": 0,
    "totalChunks": 4,
    "fileCategory": "Default"
  }
  ```

**Sample Response:**

```json
{
  "statusCode": 200,
  "message": "Upload successful",
  "data": {
    "fileUID": "b1e7c1e2-8c2e-4f3a-9e2a-123456789abc",
    "fileName": "document.pdf",
    "filePath": "/uploads/2024/09/document.pdf"
  }
}
```

**UploadFileDTO structure:**

```json
{
  "fileName": "string",
  "totalSize": 0,
  "chunkIndex": 0,
  "totalChunks": 0,
  "fileCategory": "string"
}
```

---

#### `/internal/api/user` Endpoints

| Endpoint                                                | Method | Description                                        | Request Body / Params                              |
| ------------------------------------------------------- | ------ | -------------------------------------------------- | -------------------------------------------------- |
| `/internal/api/user/user/{userId}`                      | GET    | Get user profile and roles by user ID              | `Guid userId` (route param)                        |
| `/internal/api/user/paging`                             | GET    | Get paginated list of users (with optional search) | `search`, `pageNumber`, `pageSize` (query params)  |
| `/internal/api/user`                                    | GET    | Get user by email                                  | `email` (query param)                              |
| `/internal/api/user/CreatePasswordTokenWithoutSendMail` | GET    | Create password token for user (no email sent)     | `userId` (query param)                             |
| `/internal/api/user/renewPassword`                      | POST   | Renew password using token and new password        | `code` (query param), `CreatePasswordInput` (body) |
| `/internal/api/user/login`                              | POST   | User login                                         | `LoginInput` (body)                                |
| `/internal/api/user/register`                           | POST   | Register new user                                  | `AddUserInput` (body)                              |

---

##### Example: `/internal/api/user/login` (POST)

**Description:**  
Authenticate user and return login result.

**Request:**

- Content-Type: `application/json`
- Body:
  `json
{
  "email": "user@example.com",
  "password": "YourPassword123!",
  "rememberMe": true,
  "authType": 2
}
`
  **Field details:**
- `email` (`string`): User's email address.
- `password` (`string`): User's password.
- `rememberMe` (`boolean`): Whether to keep the user logged in.
- `authType` (`number`): Type of authentication.
  - `1`: Username
  - `2`: Email
  - `3`: Phone
  - `4`: Microsoft

**Sample Response:**

```json
{
  "statusCode": 200,
  "message": "Login successful",
  "data": {
    "userId": "b1e7c1e2-8c2e-4f3a-9e2a-123456789abc",
    "email": "user@example.com",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "roles": ["User", "Admin"]
  }
}
```

**LoginInput structure:**

```json
{
  "email": "string",
  "password": "string",
  "rememberMe": false,
  "authType": 1
}
```

> **authType** enum values:
>
> - `1`: Username
> - `2`: Email
> - `3`: Phone
> - `4`: Microsoft

---

##### Other DTOs

**AddUserInput:**

```json
{
  "firstName": "string",
  "lastName": "string",
  "username": "string",
  "email": "string",
  "password": "string",
  "confirmPassword": "string"
}
```

**CreatePasswordInput:**

```json
{
  "userId": "b1e7c1e2-8c2e-4f3a-9e2a-123456789abc",
  "password": "string",
  "confirmPassword": "string"
}
```

---

#### `/internal/api/mail` Endpoints

| Endpoint                            | Method | Description                               | Request Body / Params              |
| ----------------------------------- | ------ | ----------------------------------------- | ---------------------------------- |
| `/internal/api/mail`                | GET    | Send verification email to user           | `email`, `provider` (query params) |
| `/internal/api/mail/verify`         | GET    | Handle email verification link            | `userId`, `code` (query params)    |
| `/internal/api/mail/checkUserToken` | GET    | Check validity of user verification token | `code` (query param)               |
| `/internal/api/mail/sendError`      | POST   | Send error report email to technical team | `ErrorRequest` (body)              |

---

##### Example: `/internal/api/mail/sendError` (POST)

**Description:**  
Send an error report email to the technical team.

**Request:**

- Content-Type: `application/json`
- Body:
  ```json
  {
    "error": "System exception: NullReferenceException at line 42"
  }
  ```

**Sample Response:**

```json
{
  "statusCode": 200,
  "message": "Error email sent successfully",
  "data": null
}
```

**ErrorRequest structure:**

```json
{
  "error": "string"
}
```

#### `/internal/api/job` Endpoints

| Endpoint                                  | Method | Description                                                   | Request Body / Params                                          |
| ----------------------------------------- | ------ | ------------------------------------------------------------- | -------------------------------------------------------------- |
| `/internal/api/job/`                      | GET    | Get all jobs                                                  |                                                                |
| `/internal/api/job/{id}`                  | GET    | Get job by ID                                                 | `id` (route param, Guid)                                       |
| `/internal/api/job/`                      | POST   | Create a new job                                              | `JobDTO` (body)                                                |
| `/internal/api/job/{id}`                  | PUT    | Update a job by ID                                            | `id` (route param, Guid), `JobDTO` (body)                      |
| `/internal/api/job/{id}`                  | DELETE | Hard delete a job by ID                                       | `id` (route param, Guid)                                       |
| `/internal/api/job/paging`                | GET    | Get paginated list of jobs (with optional search, isDeleted)  | `pageNumber`, `pageSize`, `search`, `isDeleted` (query params) |
| `/internal/api/job/except-deleted`        | GET    | Get all jobs except soft-deleted                              |                                                                |
| `/internal/api/job/except-deleted/{id}`   | GET    | Get job by ID except soft-deleted                             | `id` (route param, Guid)                                       |
| `/internal/api/job/except-deleted/{id}`   | DELETE | Soft delete a job by ID (set IsDeleted = true)                | `id` (route param, Guid)                                       |
| `/internal/api/job/paging/except-deleted` | GET    | Get paginated jobs except soft-deleted (with optional search) | `pageNumber`, `pageSize`, `search` (query params)              |
| `/internal/api/job/restore/{id}`          | PUT    | Restore a soft-deleted job by ID                              | `id` (route param, Guid)                                       |

---

##### Example: `/internal/api/job` (POST)

**Description:**  
Create a new job.

**Request:**

- Content-Type: `application/json`
- Body:
  ```json
  {
    "name": "Backend Developer",
    "description": "Responsible for server-side application logic.",
    "isProject": false
  }
  ```

**Sample Response:**

```json
{
  "statusCode": 200,
  "message": "Job created successfully",
  "data": {
    "id": "b1e7c1e2-8c2e-4f3a-9e2a-123456789abc",
    "name": "Backend Developer",
    "description": "Responsible for server-side application logic.",
    "isProject": false,
    "isDeleted": false
  }
}
```

**JobDTO structure:**

```json
{
  "id": "string (Guid)",
  "name": "string",
  "description": "string",
  "isProject": false,
  "isDeleted": false,
  "nameError": false,
  "descriptionError": false
}
```

#### `/internal/api/project` Endpoints

| Endpoint                                      | Method | Description                                                       | Request Body / Params                                          |
| --------------------------------------------- | ------ | ----------------------------------------------------------------- | -------------------------------------------------------------- |
| `/internal/api/project/`                      | GET    | Get all projects                                                  |                                                                |
| `/internal/api/project/{id}`                  | GET    | Get project by ID                                                 | `id` (route param, Guid)                                       |
| `/internal/api/project/`                      | POST   | Create a new project                                              | `JobDTO` (body)                                                |
| `/internal/api/project/{id}`                  | PUT    | Update a project by ID                                            | `id` (route param, Guid), `JobDTO` (body)                      |
| `/internal/api/project/{id}`                  | DELETE | Hard delete a project by ID                                       | `id` (route param, Guid)                                       |
| `/internal/api/project/paging`                | GET    | Get paginated list of projects (with optional search, isDeleted)  | `pageNumber`, `pageSize`, `search`, `isDeleted` (query params) |
| `/internal/api/project/except-deleted`        | GET    | Get all projects except soft-deleted                              |                                                                |
| `/internal/api/project/except-deleted/{id}`   | GET    | Get project by ID except soft-deleted                             | `id` (route param, Guid)                                       |
| `/internal/api/project/except-deleted/{id}`   | DELETE | Soft delete a project by ID (set IsDeleted = true)                | `id` (route param, Guid)                                       |
| `/internal/api/project/paging/except-deleted` | GET    | Get paginated projects except soft-deleted (with optional search) | `pageNumber`, `pageSize`, `search` (query params)              |
| `/internal/api/project/restore/{id}`          | PUT    | Restore a soft-deleted project by ID                              | `id` (route param, Guid)                                       |

---

##### Example: `/internal/api/project` (POST)

**Description:**  
Create a new project.

**Request:**

- Content-Type: `application/json`
- Body:
  ```json
  {
    "name": "Skill Mapping Platform",
    "description": "A platform to manage and map employee skills.",
    "isProject": true
  }
  ```

**Sample Response:**

```json
{
  "statusCode": 200,
  "message": "Project created successfully",
  "data": {
    "id": "b1e7c1e2-8c2e-4f3a-9e2a-123456789abc",
    "name": "Skill Mapping Platform",
    "description": "A platform to manage and map employee skills.",
    "isProject": true,
    "isDeleted": false
  }
}
```

**JobDTO structure (used for Project):**

```json
{
  "id": "string (Guid)",
  "name": "string",
  "description": "string",
  "isProject": true,
  "isDeleted": false,
  "nameError": false,
  "descriptionError": false
}
```

#### `/internal/api/master-data` Endpoints

| Endpoint                                          | Method | Description                                                         | Request Body / Params                                          |
| ------------------------------------------------- | ------ | ------------------------------------------------------------------- | -------------------------------------------------------------- |
| `/internal/api/master-data/`                      | GET    | Get all master data entries                                         |                                                                |
| `/internal/api/master-data/{id}`                  | GET    | Get master data entry by ID                                         | `id` (route param, Guid)                                       |
| `/internal/api/master-data/`                      | POST   | Create a new master data entry                                      | `MasterDataDTO` (body)                                         |
| `/internal/api/master-data/{id}`                  | PUT    | Update a master data entry by ID                                    | `id` (route param, Guid), `MasterDataDTO` (body)               |
| `/internal/api/master-data/{id}`                  | DELETE | Hard delete a master data entry by ID                               | `id` (route param, Guid)                                       |
| `/internal/api/master-data/paging`                | GET    | Get paginated list of master data (with optional search, isDeleted) | `pageNumber`, `pageSize`, `search`, `isDeleted` (query params) |
| `/internal/api/master-data/type/{type}`           | GET    | Get master data entries by type                                     | `type` (route param, int)                                      |
| `/internal/api/master-data/except-deleted`        | GET    | Get all master data except soft-deleted                             |                                                                |
| `/internal/api/master-data/except-deleted/{id}`   | GET    | Get master data by ID except soft-deleted                           | `id` (route param, Guid)                                       |
| `/internal/api/master-data/except-deleted/{id}`   | DELETE | Soft delete a master data entry by ID (set IsDeleted = true)        | `id` (route param, Guid)                                       |
| `/internal/api/master-data/paging/except-deleted` | GET    | Get paginated master data except soft-deleted                       | `pageNumber`, `pageSize` (query params)                        |

---

##### Example: `/internal/api/master-data` (POST)

**Description:**  
Create a new master data entry.

**Request:**

- Content-Type: `application/json`
- Body:
  `json
{
  "type": 1,
  "typeEnum": "SkillCategory",
  "value": "backend",
  "displayValue": "Backend",
  "isActive": true,
  "isDeleted": false,
  "title": "Backend Developer",
  "displayOrder": 1
}
`
  **Note for `type` field in MasterDataDTO:**

- `type` (`int`): Master data type.
  - `1`: Category
  - `2`: SkillLevel
  - `3`: Department

Example enum:

```csharp
namespace SkillMapping.Shared.Enums
{
    public enum MasterDataType
    {
        Category = 1,
        SkillLevel = 2,
        Department = 3
    }
}
```

> **Note:** Fields ending with `Error` can be omitted when adding or editing.

**Sample Response:**

```json
{
  "statusCode": 200,
  "message": "Master data created successfully",
  "data": {
    "id": "b1e7c1e2-8c2e-4f3a-9e2a-123456789abc",
    "type": 1,
    "typeEnum": "SkillCategory",
    "value": "backend",
    "displayValue": "Backend",
    "isActive": true,
    "isDeleted": false,
    "title": "Backend Developer",
    "displayOrder": 1
  }
}
```

**MasterDataDTO structure:**

```json
{
  "id": "string (Guid)",
  "type": 0,
  "typeEnum": "string",
  "value": "string",
  "displayValue": "string",
  "isActive": true,
  "isDeleted": false,
  "title": "string",
  "displayOrder": 0
  // Fields ending with Error (e.g., typeError, valueError, etc.) can be ignored on add/edit
}
```

---

### Other API Endpoints

For the full list of endpoints, **please refer to the Swagger UI** (`/swagger`) included with the application. The documentation above covers the main and most commonly used endpoints for core modules (User, Job, Project, Master Data, Employee, File, Mail).

#### **General Notes for All Endpoints**

- **Soft Delete Convention:**  
  Most entities in the system use a soft delete mechanism.

  - **Recommended:** Always use endpoints with `/except-deleted/{id:guid}` and the corresponding `DELETE` method for removing records.
  - These endpoints will mark the record as deleted (`IsDeleted = true`) instead of physically removing it from the database.
  - To restore a soft-deleted record, use the corresponding `PUT` endpoint with `/restore/{id:guid}` if available.

- **Exception:**  
  The only exception is the **Skill Request** module (`UserSkillAPI`), which does **not** use the soft delete pattern. For this module, deletion is permanent.

- **Consistency:**  
  All endpoints return responses in the unified `BaseResponse` format as described above.

- **Swagger Reference:**  
  For a complete, up-to-date, and interactive list of all available endpoints (including parameters, request/response samples, and error codes), please use the built-in Swagger UI at `/swagger`.  
  This is the authoritative source for all API contracts and should be referenced for any integration or development work.

---

#### Example Soft Delete Usage

- **Soft Delete (Recommended):**

  ```
  DELETE /internal/api/job/except-deleted/{id}
  ```

  This will mark the job as deleted, but not remove it from the database.

- **Restore Soft Deleted Record:**
  ```
  PUT /internal/api/job/restore/{id}
  ```
  This will restore the previously soft-deleted job.

---

#### Example Hard Delete (Skill Request Only)

- **Hard Delete (Skill Request):**
  ```
  DELETE /internal/api/userSkill/{id}
  ```
  This will permanently remove the skill request record.

---

> **Tip:**  
> Always prefer using `/except-deleted` endpoints for delete operations unless you are working with the Skill Request module.

---

For more details, always check the Swagger UI or contact the development team for clarification on specific endpoints or business rules.

## Coding Convention

This section describes the **standard process and conventions** for adding a new entity to the Skill Mapping System, from database migration to API and client integration.

---

### 1. Entity & Migration

- **Create Entity:**  
  Define your new entity class in the `Entities/` folder.
- **Migration:**
  - Add a new migration for your entity.
  - See detailed migration notes in the source code for best practices.
  - Example:
    ```bash
    dotnet ef migrations add AddYourEntity --project SkillMapping.Dal
    dotnet ef database update --project SkillMapping.Dal
    ```

---

### 2. Repository Layer

- **Create Repository & Interface:**
  - Create a repository and an interface for your entity in the `Repositories/` folder.
  - **Mandatory:**  
    Both must inherit from `IGenericRepository` and `Repository` in `Repository.Generic`.
  - These base classes implement conventions and reusable code for all repositories.

---

### 3. DTO & Business Layer

- **Create DTO:**
  - Define a DTO for your entity in the `DTOs/` folder.
  - **Note:**  
    Each DTO should include `Error` fields for each property that requires validation.  
    This supports context-aware validation with MudBlazor forms on the frontend.
    ```csharp
    public class ExampleDTO
    {
        public string Name { get; set; }
        public bool NameError { get; set; }
        // ... other fields and their corresponding Error fields
    }
    ```
- **Create Business Logic:**
  - Create a new `ModelBusiness` and `IModelBusiness` for your model in the `Services/` folder.
  - **Inherit and implement:**
    - `IModelBusiness` should inherit from `IBusiness`.
    - `ModelBusiness` should inherit from `Business<TModel, TDTOModel>` and implement `IModelBusiness`.
  - **Return Type:**  
    All business methods **must return** a `BaseResponse`:
    ```csharp
    public class BaseResponse
    {
        public int StatusCode { get; set; } = 200;
        public object Message { get; set; } = "";
        public object? Data { get; set; }
    }
    ```
- **Validation Convention:**

  - For add/edit operations, override:
    ```csharp
    protected override async Task<BaseResponse?> ValidateForCreateAsync(...)
    protected override async Task<BaseResponse?> ValidateForUpdateAsync(...)
    ```
  - Use these methods for custom validation logic.

- **User Context:**

  - For operations involving the current user, **avoid passing userId via parameters**.
  - Instead, use claims (`ICurrentUserBusiness`) to access user info (id, role, etc.).

- **Audit Information:**
  - When saving data, always use:
    ```csharp
    var entity = _entityConverter.ToEntity(dto);
    ```
    This ensures audit fields are automatically bound before saving.

---

### 4. API Layer

- **Create API Endpoints:**
  - Implement basic CRUD and paging endpoints for your entity.
  - Add custom endpoints as needed for business requirements.
  - All endpoints **must return** the unified `BaseResponse` format.

---

### 5. Client Integration

- **Create Service:**
  - In the client project, create a service class for each new model to handle HTTP requests for your API.
  - **All service interfaces must inherit from the generic `IService<TDTO>` and all implementations must inherit from the generic `Service<TDTO>`.**
  - For example:
    ```csharp
    namespace SkillMapping.Client.Services.MasterData
    {
        public interface IRankService : IService<RankDTO>
        {
            Task<RankDTO> GetUserRankAsync(Guid profileId);
        }
    }
    ```
  - When retrieving data (GET), return the strongly-typed DTO (e.g., `RankDTO`).
  - For other operations (add, update, delete), return `BaseResponse` so Blazor pages can handle status, messages, and errors consistently.

> **Note:**  
> All new model services must follow this pattern for consistency and maintainability.

### Additional Conventions

- **Soft Delete:**

  - Most entities use soft delete. Prefer using `/except-deleted/{id:guid}` endpoints with `DELETE` for removal.
  - Only `UserSkillAPI` (Skill Request) uses hard delete.

- **Swagger:**
  - For a full list of endpoints and request/response samples, refer to the Swagger UI (`/swagger`).

---

> **Summary:**
>
> 1. Create entity & migration
> 2. Implement repository (inherit generic base)
> 3. Create DTO (with Error fields), business logic (create new ModelBusiness and IModelBusiness, inherit and implement IBusiness/Business, use claims for user context, always return BaseResponse)
> 4. Add API endpoints
> 5. Integrate with client service and Blazor page
> 6. Follow conventions for validation, audit, and soft delete

For more details, see migration notes in the source code and refer to the Swagger UI for endpoint documentation.

### Custom Components

- `LoadingComponent` – Provides a consistent loading state UI across the application.
- `ValidationMessageComponent` – Displays form validation messages in a unified style.

**Other custom components:**

- **NavMenuLeft.razor**

  - Main navigation sidebar.
  - When adding a new tab, follow the existing code structure for consistency.

- **Popup folder**

  - Contains all popup components, including reusable generic popups and single-use custom popups.

- **Share folder**

  - Contains shared components used in multiple places, such as dropdowns, charts, uploaders, and search components.

- **Dropdown details**

  - Dropdown components use a publish/subscribe mechanism to listen for state changes via state services, reducing the need for callback actions.
  - When creating a new dropdown, you must configure `select2.js` and prepare the corresponding .NET object as done in previous dropdown implementations.
  - Refer to the existing dropdowns in the share folder for best practices and easier understanding.

- **Chart component**
  - Used for displaying various types of charts in the application.
  - To configure this component, you must prepare the dataset to match the chart type and configuration.
  - The chart component is based on the ChartJS library.
  - For more details on customization and usage, refer to the ChartJS documentation or review the existing chart component implementation in the project.

> **Note:**  
> When developing new components, prioritize reusing existing components and patterns to ensure consistency and maintainability throughout the system.

### Frontend (Blazor) Coding Convention

All Blazor pages **must inherit from `PageBase`**.

- `PageBase` implements common context functions to ensure consistent form validation and error logging for form fields across the application.

**Key conventions:**

- **Form Validation & Error Handling:**

  - Use the validation and error handling methods provided by `PageBase` for all forms.
  - Error fields in DTOs are automatically mapped and displayed using these base methods.

- **Dialog & Popup Handling:**

  - `PageBase` includes built-in methods for opening dialogs and popups.
  - Always use these provided methods for showing dialogs to ensure a consistent user experience.

- **Code Reuse:**

  - Before implementing new helper methods, review the available functions in `PageBase` and shared components.
  - **Recommendation:**
    - Read through the existing base class and shared utilities to avoid duplicating functionality that is already implemented.

- **Component Structure:**
  - Place reusable components in the `Shared` folder.
  - Place popups in the `Popup` folder.
  - Use publish/subscribe state management for dropdowns and other interactive components as described above.

> **Note:**  
> Following these conventions ensures maintainability, reduces bugs, and provides a consistent user experience throughout the application.

## Full Flow Description & Business Entities

This section describes the **end-to-end flow** of the Skill Mapping System, including the setup process, business logic, and the relationships between key entities.

---

### 1. Initial Admin Setup

Before users can interact with the system, an admin (or super admin) must configure foundational data:

- **Jobs (Roles):**

  - Create all job roles for each department.
  - Ensure every department has a complete set of jobs/roles.

- **MasterData Configuration:**
  - Configure all necessary master data such as `SkillLevel`, `Category`, and `Department` (see enum mapping above).
  - Each master data record should have:
    - `displayValue`: The display name for UI and reporting.
    - `displayOrder`: Used for sorting and, for `SkillLevel`, to compare proficiency (e.g., level 4 > level 3).

---

### 2. Skill & Project Setup

- **Skills:**

  - Admin creates all relevant skills for each job and project.
  - Skills are mapped to roles and projects as needed.

- **Projects:**
  - Admin creates current projects for management and reporting.
  - Employees can be assigned to projects via the project page.

---

### 3. Skill Requirements

- **Skill Requirements for Projects & Roles:**
  - For each project and role, admin defines required skills with different levels.
  - Each skill requirement must have at least two records:
    - `Highest Achieved Level in Org`
    - `Required Level for Role`
  - This supports analytics and gap analysis.

---

### 4. Employee Assignment

- **Assign Employees to Projects:**
  - Admin assigns suitable employees to projects.
  - Employees are linked to both projects and roles.

---

### 5. Skill Request & Approval

- **User Skill Requests:**

  - Employees (users) can request to upgrade a skill or add a new skill.
  - Requests are submitted for admin approval.

- **Admin Approval Process:**
  - Admin reviews skill requests.
  - If approved, the skill is added to the user's profile.
  - If rejected, the skill is not added.

---

### 6. Badges & Quests (Gamification)

- **Badge & Quest Setup:**

  - Admin can create badges and link them to quests (tasks).
  - Badges and quests are managed via their respective pages.

- **User Enrollment:**
  - Users can enroll in badges, which adds the associated quests to their active list.
  - Progress and completion are tracked in the Gamification module.

---

### 7. Business Logic Highlights

- **Rank & Badge Logic:**

  - When a skill is approved:
    - The system checks if any active quest is completed by this skill.
    - If the quest is the last one for a badge, points are awarded, and the badge is marked as completed for the user.
    - The user's rank is updated accordingly.
  - When enrolling in a badge:
    - If the user's existing skills already satisfy quest requirements, points are awarded and rank is updated immediately.

  > See business logic in `BadgeBusiness.Enroll` and `UserSkillBusiness.ApproveSkill` for implementation details.

---

### 8. Reporting & Analytics

- **Dashboard Charts:**

  - **Top 10 Skills:**
    - Displays the most approved skills from the user skill table.
  - **Validation Status Chart:**
    - Shows the status of skill requests (pending, rejected, approved).
  - **Skill Profile Chart:**
    - Shows skill distribution for each user on the talents page.

- **Gap Analysis Page:**
  - Can analyze by Job (Role) or Project.
  - **Required Skills vs. Organizational Capability:**
    - Compares required skills to current organizational skills.
  - **Project Readiness Score:**
    - Shows the number of members meeting project/job requirements.
    - For jobs: checks all members in the job.
    - For projects: checks all assigned project members.
  - **Dynamic Skill Matrix: Role-Fit Analysis:**
    - Detailed view of skills and which users possess them.
  - **Qualified Individuals:**
    - Lists members who meet all minimum skill requirements.
  - **Potential Gaps / Training Needs:**
    - Highlights missing or underperforming skills.

---

### 9. Gamification Module

- **Ranking:**
  - Ranks are based on the `Rank` table.
  - All endpoints return complete ranking information for display.

---

### Summary of Entity Relationships

- **Job/Role**: Linked to Department, Skills, Projects, and Employees.
- **MasterData**: Centralized reference for categories, skill levels, departments.
- **Skill**: Linked to Jobs, Projects, and Users.
- **Project**: Contains assigned Employees and required Skills.
- **Employee/User**: Can request skill upgrades, be assigned to jobs/projects, and participate in badges/quests.
- **Badge/Quest**: Used for gamification, linked to skills and users.
- **UserSkill**: Tracks user skill requests, approvals, and current skill set.
- **Rank**: Tracks user progress and achievements.

---

> For more details on business logic, refer to the corresponding business classes in the codebase.  
> For API contracts and data structures, see the Swagger UI and DTO definitions.

## Security

### Authentication

> **Status: In Progress (Sprint 6)**

- The base source code is prepared for authentication using the Microsoft Identity framework.
- The current implementation uses **cookie authentication** (`CookieAuthentication`) for web clients (Blazor Server/WASM).
- Authentication logic and middleware are scaffolded but not fully completed (`PENDING`).
- As the system will be extended to support mobile applications, it is recommended to allocate additional user stories to migrate from cookie authentication to **JWT Bearer Token** authentication for API endpoints. This will optimize security and compatibility for both web and mobile clients.

---

### Authorization

> **Status: In Progress (Sprint 6)**

- **Role-based Access Control (RBAC):** User roles are managed and enforced via the Identity framework.
- **Permission-based Policies:** Granular access control is planned but not fully implemented.
- **Claims Transformation:** The system is designed to support dynamic permission assignment via claims.
- **API Security:** Endpoint protection is scaffolded but not finalized.

---

> **Note:**  
> Both authentication and authorization are currently in progress.  
> The base code is ready for further extension, and migration to JWT Bearer authentication is highly recommended for mobile and API-first scenarios.  
> Please review and update the authentication/authorization logic as part of upcoming user stories in Sprint 6.

## Monitoring and Logging

### Logging Strategy

- **NLog Integration** - Structured logging framework `PENDING`

- **Multiple Targets** - File, console, and external logging

- **Log Levels** - Trace, Debug, Info, Warn, Error

### Logging

Logging is implemented at the server layer and is handled automatically in the business logic classes. Each business class is injected with an `ILogger<T>` (using NLog) and will automatically log all exceptions, bad requests, and not found responses.

**Log Files Location:**

```
\SkillMapping\SkillMapping\bin\Debug\net9.0\Logs
```

**NLog Integration:**

- NLog is configured as the structured logging framework for the application.
- Each business logic class (e.g., `UserBusiness`, `JobBusiness`, etc.) receives an `ILogger<T>` via dependency injection.
- All error responses and exceptions are logged using NLog, ensuring traceability and centralized monitoring.

**Logging Examples:**

- **Bad Request:**

  ```csharp
  protected BaseResponse BadRequestResponse(string message)
  {
      _logger.LogError("Exception caught: {Message}", message);
      return new BaseResponse()
      {
          StatusCode = 400,
          Message = message,
      };
  }
  ```

- **Not Found:**

  ```csharp
  protected BaseResponse NotFoundResponse(string message)
  {
      _logger.LogError("Exception caught: {Message}", message);
      return new BaseResponse()
      {
          StatusCode = 404,
          Message = message,
      };
  }
  ```

- **Unhandled Exception:**
  ```csharp
  protected BaseResponse CatchErrorResponse(Exception e)
  {
      _logger.LogError(e, "Exception caught: {Message}", e.Message);
      return new BaseResponse()
      {
          StatusCode = 500,
          Data = e.Message,
          Message = Constants.ERROR_NOTI,
      };
  }
  ```

**Note:**

- All exceptions and error responses are automatically logged by NLog.
- Log files can be found in the `Logs` directory as shown above.
- This ensures that all critical errors and failed requests are traceable for debugging and auditing purposes.

### Health Checks

- **Database Connectivity** - Database health monitoring

- **External Services** - Azure AD and API health checks

- **Custom Health Checks** - Application-specific monitoring

- **Health Dashboard** - Real-time system status

## Contributing

We welcome contributions!

Please read [Gitflow and Branch Strategy](https://www.atlassian.com/git/tutorials/comparing-workflows/gitflow-workflow) and follow our contributing guidelines:

### Development Setup

1. **Fork the repository**

2. **Create a feature branch**

```bash

git checkout -b feature/amazing-feature

```

3. **Make your changes**

4. **Run tests**

```bash

dotnet test

```

5. **Commit your changes**

```bash

git commit -m 'Add amazing feature'

```

6. **Push to the branch**

```bash

git push origin feature/amazing-feature

```

7. **Open a Pull Request**

### Code Standards

- Follow the [Development Guideline](https://learn.microsoft.com/en-us/dotnet/framework/development-guide)

- Use consistent naming conventions

- Write comprehensive tests

- Update documentation

- Follow Git commit message conventions

### Git Commit Convention for Features

For all feature branches and commit messages, use the following convention:

```
Feature(<Scope> - <TaskId>): <Short Description>
```

**Where:**

- `Feature`: The type of change (use "Feature" for new features).
- `<Scope>`: The main module, component, or area affected (e.g., Dropdown Project (Gap Analysis)).
- `<TaskId>`: The task or ticket ID from your tracking system (e.g., 13518).
- `<Short Description>`: A concise summary of the change.

**Example:**

```
Feature(Dropdown Project (Gap Analysis) - 13518): Separate Job and Project
```

**Guidelines:**

- Always include the action type, scope, task ID, and a brief description.
- Use this format for all commits and pull requests related to new features.
- This helps with traceability, code review, and release notes.

> **Note:**  
> Replace "Feature" with "Fix", "Refactor", "Docs", etc., as appropriate for other types of changes.

## Development Guidelines

For detailed development standards and best practices, see:

- **[Development Guideline](https://learn.microsoft.com/en-us/dotnet/framework/development-guide)** - Comprehensive development standards

## Troubleshooting

### Common Issues

#### Database Connection

- Verify connection string in `appsettings.json`

- Check PostgreSQL accessibility

- Verify user permissions

- Check firewall settings

#### Authentication Issues

- Verify Azure AD configuration

- Check redirect URIs

- Verify client ID and secret

- Check token validation

#### Build Issues

- Ensure .NET 9.0 SDK is installed

- Clear NuGet cache: `dotnet nuget locals all --clear`

- Restore packages: `dotnet restore`

#### 405 API Issues

- HTTP verb used to access this page is not allowed. If the IIS WebDAV module is installed, it often blocks PUT and DELETE.

- Update the `web.config`

```
<?xml version="1.0" encoding="utf-8"?>
<configuration>
<location path="." inheritInChildApplications="false">
<system.webServer>
<modules>
<remove name="WebDAVModule" />
</modules>
<handlers>
<add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
<remove name="WebDAV" />
</handlers>
<aspNetCore processPath="dotnet" arguments=".\SkillMapping.dll" stdoutLogEnabled="false" stdoutLogFile=".\logs\stdout" hostingModel="inprocess" />
</system.webServer>
</location>
</configuration>
```

### Getting Help

- Check the [Development Guideline](https://learn.microsoft.com/en-us/dotnet/framework/development-guide)

- Review application logs in the `Logs/` folder

- Use Swagger UI for API testing

- Create an issue with detailed error information

## License

This project is licensed under the private License - see the [LICENSE](https://github.com/stevegopal12/skill-matrix/blob/main/LICENSE) file for details.

## Acknowledgments

- [Blazor](https://blazor.net/) - Web framework for .NET

- [MudBlazor](https://mudblazor.com/) - Material Design component library

- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/) - Data access framework

- [Azure AD](https://azure.microsoft.com/en-us/services/active-directory/) - Identity and access management

## Support

- **Documentation**: [Development Guideline](https://learn.microsoft.com/en-us/dotnet/framework/development-guide)

## Glossary

`PENDING`

- not yet **decided**
- not yet **implemented**
- not yet **integrated**
- not yet **configured**

## Pending and In Progress

### In Progress (Sprint 6)

- The following features and tasks are currently **in progress** as part of Sprint 6:
  - Documentation preparation and updates (`13556`, `13557`)
  - Dropdown Project (Gap Analysis) improvements (`13517`, `13518`)
  - Role-based Authorization (Admin & User) (`13516`)
  - Registration and Login Form (`13515`, `13547`, `13552`)
  - Reset password functionality (`13507`)
  - Admin view all users' progress (`13309`, `13310`, `13311`)
  - Integration of Register and Login API (`13548`)

### Pending

- **New Requirements:**
  - Implement JWT Bearer token authentication for API endpoints to support mobile and modern web clients.
    - This is a key requirement for expanding the system beyond cookie authentication and enabling secure API access for mobile apps.
  - Additional requirements and enhancements may be added as the project evolves.

> **Note:**  
> The authentication and authorization system is currently being refactored and extended.  
> Migration from cookie authentication to JWT Bearer token is highly recommended and should be prioritized in upcoming user stories.

---
