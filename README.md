# BugTracker

A backend-first project management and issue-tracking REST API built with **ASP.NET Core 8**, **Entity Framework Core 8**, and **SQL Server**.

BugTracker provides project and team management, Scrum planning, issue tracking, collaboration, attachment storage, activity history, and role-based access control.

The project was developed as a complete backend engineering exercise, covering requirements analysis, domain modelling, implementation, automated testing, containerization, continuous integration, and deployment to a production environment.

> **Project status:** The API is deployed and connected to production services. There is currently no frontend application. The API can be explored with Postman using the public registration and login endpoints, then tested with the JWT returned by authentication. Swagger is available in the development environment but is not enabled in production.

---

## Table of contents

- [Overview](#overview)
- [Project goals and scope](#project-goals-and-scope)
- [Requirements and design](#requirements-and-design)
- [Features](#features)
- [Domain model](#domain-model)
- [Architecture](#architecture)
- [Architecture and technical diagrams](#architecture-and-technical-diagrams)
- [DTOs and data flow](#dtos-and-data-flow)
- [Request validation](#request-validation)
- [Authentication and authorization](#authentication-and-authorization)
- [Rate limiting](#rate-limiting)
- [Technology stack](#technology-stack)
- [Infrastructure and storage](#infrastructure-and-storage)
- [Local development](#local-development)
- [Configuration](#configuration)
- [API usage](#api-usage)
- [Testing strategy](#testing-strategy)
- [CI and container publishing](#ci-and-container-publishing)
- [Production deployment](#production-deployment)
- [Performance testing](#performance-testing)
- [Health checks](#health-checks)
- [Screenshots](#screenshots)
- [Current limitations](#current-limitations)
- [Project links](#project-links)

---

## Overview

BugTracker is a REST API for organizing software projects and tracking work items. It is inspired by the workflows found in project-management tools: projects contain members, sprints, epics, and issues; issues can be assigned, prioritized, discussed, and accompanied by files; and relevant changes are recorded in an activity history.

The API is designed to be consumed by an independent client such as a web frontend, mobile application, or API tool. The frontend is intentionally outside the current project scope.

### Main capabilities

- User registration and authentication.
- Project creation and management.
- Project membership and project-specific roles.
- Sprint and epic management.
- Issue tracking and assignment.
- Comments and attachment management.
- Activity history for traceability.
- JWT-based authentication and resource-level authorization.
- Pagination and filtering for collection endpoints.
- Request validation through dedicated application validators.
- Health checks, structured logging, and rate limiting.
- Local and production object-storage integration.

---

## Project goals and scope

The objective was not only to implement CRUD endpoints, but to build a backend whose responsibilities are separated, whose business rules are enforced on the server, and whose dependencies can be configured for local development and production.

The work covered the main stages of a software project:

1. **Analysis:** Identify the actors, system boundaries, expected workflows, and responsibilities.
2. **Requirements:** Define functional requirements, non-functional concerns, user stories, acceptance criteria, and business rules.
3. **Design:** Model the domain, relationships, authorization boundaries, API contracts, and application architecture.
4. **Implementation:** Develop the domain, application services, persistence, API endpoints, DTOs, and security mechanisms.
5. **Verification:** Write unit and integration tests and validate API workflows.
6. **Delivery:** Containerize the application, automate build and test execution, publish the Docker image, and deploy the API.
7. **Production validation:** Test authentication, authorization, database operations, and file-storage operations against the deployed API.

The initial design documentation was used as a reference and evolved during implementation. This README describes the implemented project and its current deployment.

---

## Requirements and design

### Actors and access levels

BugTracker separates platform-level identity from project-level membership.

- **System administrator:** Has platform-wide administrative privileges.
- **Regular user:** Receives the normal user role during registration; registration does not grant administrator privileges.
- **Project member:** A user who belongs to a particular project and has a role within that project.

A user's system role and project role are distinct. Project membership is evaluated when accessing project-owned resources.

### Functional areas

| Area | Main responsibilities |
|---|---|
| Authentication and users | Register, log in, and manage authenticated identities and tokens. |
| Projects | Create, consult, update, and manage projects. |
| Project members | Add members and manage their project-level roles. |
| Sprints | Organize work into iterations and manage sprint state. |
| Epics | Group related work at a higher level. |
| Issues | Create, assign, prioritize, update, and track work items. |
| Comments | Support discussion on issues. |
| Attachments | Upload, download, and delete issue files. |
| Activity logs | Maintain a history of relevant issue actions. |
| Audit logs | Record relevant application-level audit events. |

### Business rules

Business rules are enforced by the backend rather than trusted to a future frontend. Examples include:

- A newly registered account receives the regular user role, not the administrator role.
- A project is associated with its creator and its members.
- A user can only access project resources when the applicable system and project authorization rules allow it.
- An issue belongs to a project and can optionally be associated with a sprint.
- An assignee must satisfy the project's membership rules.
- Issue changes are validated by the application before persistence.
- Comments and attachments are associated with their parent issue.
- Relevant issue operations create activity-history entries.
- Attachment metadata is persisted in SQL Server while the file content is stored in object storage.

The detailed rules are implemented across application services, authorization handlers, and persistence constraints.

---

## Features

### Authentication and user management

- Public user registration.
- Login using credentials.
- JWT bearer authentication for protected API routes.
- Refresh-token support.
- Password and account-security controls.
- Authenticated user context used by authorization policies.

A registered user is not automatically an administrator. Administrative privileges are controlled separately from public registration.

### Project and member management

- Create and retrieve projects.
- Update project information.
- Manage project membership.
- Associate a project role with each membership.
- Restrict access to projects and their resources according to membership and permissions.

### Sprints and epics

- Organize project work into sprints.
- Manage sprint information and lifecycle.
- Associate issues with the relevant project planning structure.
- Use epics to group related work.

### Issue tracking

Issues represent work such as bugs, features, or tasks. The API supports issue creation and retrieval, updates, assignment, status and priority management, and project-scoped access checks.

Collection endpoints support filtering and pagination where implemented. Pagination parameters are represented through request DTOs such as `ProjectFilterDto` and related filter contracts.

### Comments and activity history

- Add comments to issues.
- Apply ownership and authorization rules to comment operations.
- Record relevant actions in the activity history.
- Retrieve activity information for traceability.

Activity records are generated by backend workflows; clients do not decide which activity events should exist.

### Attachments

- Upload files to an issue using multipart form data.
- Persist attachment metadata in SQL Server.
- Store the binary content in an S3-compatible object-storage service.
- Generate temporary pre-signed download URLs.
- Download and delete attachments through protected API endpoints.

The API uses a generated storage key rather than relying on the original filename as the object key.

---

## Domain model

The main domain entities include:

| Entity | Responsibility |
|---|---|
| `User` | User identity and system-level role. |
| `RefreshToken` | Refresh-token lifecycle and revocation data. |
| `Project` | Project information and ownership. |
| `ProjectMember` | Relationship between a user and a project, including the project role. |
| `Sprint` | A project iteration. |
| `Epic` | A higher-level grouping of related work. |
| `Issue` | A bug, feature, task, or other work item. |
| `Comment` | Discussion associated with an issue. |
| `Attachment` | File metadata associated with an issue. |
| `ActivityLog` | Record of relevant actions and changes. |
| `AuditLog` | Record of application-level audit events. |

### Main relationships

- A user can own multiple projects.
- A project can have multiple members through `ProjectMember`.
- A project contains sprints, epics, and issues.
- An issue belongs to a project and may be associated with a sprint and an epic.
- An issue can have comments, attachments, and activity-log entries.
- Users can create issues, write comments, upload attachments, and generate activity entries.
- A user can have multiple refresh tokens.
- Audit records are associated with the relevant user or application event.

Entity Framework Core configurations define the relationships, foreign keys, indexes, and delete behaviors used by the persistence model.

---

## Architecture

BugTracker follows **Clean Architecture** with four main application projects.

```text
BugTracker/
├── BugTracker.API/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Services/
│   └── Program.cs
│
├── BugTracker.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   └── Mapping/
│
├── BugTracker.Domain/
│   ├── Entities/
│   ├── Enums/
│   ├── Exceptions/
│   └── Interfaces/
│
├── BugTracker.Infrastructure/
│   ├── Persistence/
│   ├── Repositories/
│   ├── Services/
│   └── Extensions/
│
├── BugTracker.UnitTests/
├── BugTracker.IntegrationTests/
├── BugTracker.PerformanceTests/
└── .github/
    └── workflows/
```

The main responsibilities of each layer are:

- **Domain:** Business entities, domain concepts, enums, and domain-level abstractions. It does not depend on the API or infrastructure.
- **Application:** Use cases, application services, DTO contracts, service interfaces, and orchestration of business operations.
- **Infrastructure:** Entity Framework Core, SQL Server persistence, repositories, external-service integrations, caching, and storage implementations.
- **API:** HTTP controllers, middleware, authentication and authorization configuration, dependency-injection composition, and application startup.

### Dependency direction

The architecture keeps business rules independent from infrastructure details. The API exposes application use cases, while Infrastructure provides implementations for persistence and external services.

### Patterns and implementation choices

- **Dependency Injection:** Application and infrastructure services are registered through the ASP.NET Core dependency-injection container.
- **Repository and Unit of Work:** Used to organize persistence access and coordinate database changes.
- **Manual mapping:** DTO-to-domain and domain-to-DTO transformations are handled through the project's manual mapping implementation (`ManualMapper`), rather than AutoMapper.
- **Options/configuration pattern:** Environment-specific settings are provided through configuration and environment variables.
- **Middleware:** Cross-cutting HTTP concerns, including centralized exception handling, are handled in the API pipeline.

### Detailed project structure

The following tree provides a more detailed view of the project's organization, including the main implementation files, application services, persistence components, and test suites.

```text
📁 BugTracker
├── 📁 .github
│   └── 📁 workflows
│       └── 📄 ci.yml
├── 📁 BugTracker.API
│   ├── 📁 Authorization
│   │   ├── 📁 Handlers
│   │   │   ├── 📄 CanChangeIssueStatusHandler.cs
│   │   │   ├── 📄 CanChangeProjectOwnerHandler.cs
│   │   │   ├── 📄 CanDeleteAttachmentHandler.cs
│   │   │   ├── 📄 CanDeleteCommentHandler.cs
│   │   │   ├── 📄 CanEditCommentHandler.cs
│   │   │   ├── 📄 CanEditIssueHandler.cs
│   │   │   ├── 📄 CanManageProjectHandler.cs
│   │   │   ├── 📄 CanViewProjectHandler.cs
│   │   │   └── 📄 CanViewUserHandler.cs
│   │   └── 📁 Requirements
│   │       ├── 📄 CanChangeIssueStatusRequirement.cs
│   │       ├── 📄 CanChangeProjectOwnerRequirement.cs
│   │       ├── 📄 CanDeleteAttachmentRequirement.cs
│   │       ├── 📄 CanDeleteCommentRequirement.cs
│   │       ├── 📄 CanEditCommentRequirement.cs
│   │       ├── 📄 CanEditIssueRequirement.cs
│   │       ├── 📄 CanManageProjectRequirement.cs
│   │       ├── 📄 CanViewProjectRequirement.cs
│   │       └── 📄 CanViewUserRequirement.cs
│   ├── 📁 Controllers
│   │   ├── 📄 ActivityLogsController.cs
│   │   ├── 📄 AttachmentsController.cs
│   │   ├── 📄 AuditLogsController.cs
│   │   ├── 📄 AuthController.cs
│   │   ├── 📄 CommentsController.cs
│   │   ├── 📄 EpicsController.cs
│   │   ├── 📄 IssuesController.cs
│   │   ├── 📄 ProjectMembersController.cs
│   │   ├── 📄 ProjectsController.cs
│   │   ├── 📄 SprintsController.cs
│   │   └── 📄 UsersController.cs
│   ├── 📁 Extensions
│   │   ├── 📄 AuthorizationConfiguration.cs
│   │   ├── 📄 HealthChecksExtensions.cs
│   │   ├── 📄 JwtBearerConfiguration.cs
│   │   ├── 📄 OpenTelemetryExtensions.cs
│   │   └── 📄 RateLimitingExtensions.cs
│   ├── 📁 Middleware
│   │   ├── 📄 GlobalExceptionMiddleware.cs
│   │   └── 📄 SecurityHeadersMiddleware.cs
│   ├── 📁 Properties
│   │   └── 📄 launchSettings.json
│   ├── 📁 Services
│   │   └── 📄 CurrentUserService.cs
│   ├── 📄 appsettings.Development.json
│   ├── 📄 appsettings.json
│   ├── 📄 appsettings.Testing.json
│   ├── 📄 BugTracker.API.csproj
│   ├── 📄 BugTracker.API.http
│   ├── 📄 dotnet-tools.json
│   └── 📄 Program.cs
├── 📁 BugTracker.Application
│   ├── 📁 Configuration
│   │   └── 📄 AuthenticationSettings.cs
│   ├── 📁 DTOs
│   │   ├── 📁 ActivityLogs
│   │   │   └── 📄 ActivityLogDto.cs
│   │   ├── 📁 Attachment
│   │   │   ├── 📄 AttachmentDto.cs
│   │   │   └── 📄 CreateAttachmentDto.cs
│   │   ├── 📁 Audit
│   │   │   ├── 📄 AuditLogDto.cs
│   │   │   ├── 📄 AuditLogFilterDto.cs
│   │   │   └── 📄 CreateAuditLogDto.cs
│   │   ├── 📁 Auth
│   │   │   ├── 📄 AuthResponseDto.cs
│   │   │   ├── 📄 LoginDto.cs
│   │   │   └── 📄 RefreshTokenDto.cs
│   │   ├── 📁 Comments
│   │   │   ├── 📄 CommentDto.cs
│   │   │   ├── 📄 CreateCommentDto.cs
│   │   │   └── 📄 UpdateCommentDto.cs
│   │   ├── 📁 Common
│   │   │   └── 📄 PagedResultDto.cs
│   │   ├── 📁 Epics
│   │   │   ├── 📄 ChangeEpicStatusDto.cs
│   │   │   ├── 📄 CreateEpicDto.cs
│   │   │   ├── 📄 EpicDetailsDto.cs
│   │   │   ├── 📄 EpicDto.cs
│   │   │   └── 📄 UpdateEpicDto.cs
│   │   ├── 📁 Issues
│   │   │   ├── 📄 AssignIssueDto.cs
│   │   │   ├── 📄 ChangeIssueStatusDto.cs
│   │   │   ├── 📄 ChangeStoryPointsDto.cs
│   │   │   ├── 📄 CreateIssueDto.cs
│   │   │   ├── 📄 IssueDto.cs
│   │   │   ├── 📄 IssueFilterDto.cs
│   │   │   ├── 📄 MoveIssueToEpicDto.cs
│   │   │   ├── 📄 MoveIssueToSprintDto.cs
│   │   │   ├── 📄 ReorderIssueItemDto.cs
│   │   │   ├── 📄 ReorderIssuesDto.cs
│   │   │   └── 📄 UpdateIssueDto.cs
│   │   ├── 📁 ProjectMembers
│   │   │   ├── 📄 AddProjectMemberDto.cs
│   │   │   ├── 📄 ChangeProjectMemberRoleDto.cs
│   │   │   └── 📄 ProjectMemberDto.cs
│   │   ├── 📁 Projects
│   │   │   ├── 📄 ChangeProjectOwnerDto.cs
│   │   │   ├── 📄 CreateProjectDto.cs
│   │   │   ├── 📄 ProjectDto.cs
│   │   │   ├── 📄 ProjectFilterDto.cs
│   │   │   └── 📄 UpdateProjectDto.cs
│   │   ├── 📁 Sprints
│   │   │   ├── 📄 CreateSprintDto.cs
│   │   │   ├── 📄 SprintDto.cs
│   │   │   └── 📄 UpdateSprintDto.cs
│   │   └── 📁 Users
│   │       ├── 📄 AdminCreateUserDto.cs
│   │       ├── 📄 ChangePasswordDto.cs
│   │       ├── 📄 CreateUserDto.cs
│   │       ├── 📄 ResetPasswordDto.cs
│   │       ├── 📄 UpdateUserDto.cs
│   │       ├── 📄 UserDto.cs
│   │       └── 📄 UserFilterDto.cs
│   ├── 📁 Exceptions
│   │   ├── 📄 BusinessRuleException.cs
│   │   ├── 📄 ConflictException.cs
│   │   ├── 📄 ForbiddenException.cs
│   │   ├── 📄 NotFoundException.cs
│   │   └── 📄 UnauthorizedException.cs
│   ├── 📁 Interfaces
│   │   ├── 📁 Persistence
│   │   │   ├── 📄 ITransaction.cs
│   │   │   └── 📄 IUnitOfWork.cs
│   │   ├── 📁 Repositories
│   │   │   ├── 📄 IActivityLogRepository.cs
│   │   │   ├── 📄 IAttachmentRepository.cs
│   │   │   ├── 📄 IAuditLogRepository.cs
│   │   │   ├── 📄 ICommentRepository.cs
│   │   │   ├── 📄 IEpicRepository.cs
│   │   │   ├── 📄 IIssueRepository.cs
│   │   │   ├── 📄 IProjectMemberRepository.cs
│   │   │   ├── 📄 IProjectRepository.cs
│   │   │   ├── 📄 IRefreshTokenRepository.cs
│   │   │   ├── 📄 IRepository.cs
│   │   │   ├── 📄 ISprintRepository.cs
│   │   │   └── 📄 IUserRepository.cs
│   │   └── 📁 Services
│   │       ├── 📄 IActivityLogService.cs
│   │       ├── 📄 IAttachmentService.cs
│   │       ├── 📄 IAuditService.cs
│   │       ├── 📄 IAuthService.cs
│   │       ├── 📄 ICacheService.cs
│   │       ├── 📄 ICommentService.cs
│   │       ├── 📄 ICurrentUserService.cs
│   │       ├── 📄 IEpicService.cs
│   │       ├── 📄 IFileStorageService.cs
│   │       ├── 📄 IFileValidationService.cs
│   │       ├── 📄 IIssueService.cs
│   │       ├── 📄 IPasswordHasher.cs
│   │       ├── 📄 IProjectMemberService.cs
│   │       ├── 📄 IProjectService.cs
│   │       ├── 📄 IRefreshTokenGenerator.cs
│   │       ├── 📄 IRefreshTokenService.cs
│   │       ├── 📄 ISprintService.cs
│   │       ├── 📄 ITokenService.cs
│   │       └── 📄 IUserService.cs
│   ├── 📁 Mappings
│   │   ├── 📄 ActivityLogMappingExtensions.cs
│   │   ├── 📄 AttachmentMappingExtensions.cs
│   │   ├── 📄 AuditLogMappingExtensions.cs
│   │   ├── 📄 CommentMappingExtensions.cs
│   │   ├── 📄 EpicMappingExtensions.cs
│   │   ├── 📄 IssueMappingExtensions.cs
│   │   ├── 📄 ProjectMappingExtensions.cs
│   │   ├── 📄 ProjectMemberMappingExtensions.cs
│   │   ├── 📄 SprintMappingExtensions.cs
│   │   └── 📄 UserMappingExtensions.cs
│   ├── 📁 Models
│   │   └── 📁 Auth
│   │       ├── 📄 AccessTokenResult.cs
│   │       └── 📄 RefreshTokenResult.cs
│   ├── 📁 Services
│   │   ├── 📄 ActivityLogService.cs
│   │   ├── 📄 AttachmentService.cs
│   │   ├── 📄 AuditService.cs
│   │   ├── 📄 AuthService.cs
│   │   ├── 📄 CommentService.cs
│   │   ├── 📄 EpicService.cs
│   │   ├── 📄 IssueService.cs
│   │   ├── 📄 ProjectMemberService.cs
│   │   ├── 📄 ProjectService.cs
│   │   ├── 📄 RefreshTokenService.cs
│   │   ├── 📄 SprintService.cs
│   │   └── 📄 UserService.cs
│   ├── 📁 Validators
│   │   ├── 📁 Comments
│   │   │   ├── 📄 CreateCommentValidator.cs
│   │   │   └── 📄 UpdateCommentValidator.cs
│   │   ├── 📁 Issues
│   │   │   ├── 📄 CreateIssueValidator.cs
│   │   │   └── 📄 UpdateIssueValidator.cs
│   │   ├── 📁 Projects
│   │   └── 📁 Sprints
│   │       ├── 📄 CreateSprintValidator.cs
│   │       └── 📄 UpdateSprintValidator.cs
│   ├── 📄 BugTracker.Application.csproj
│   └── 📄 DependencyInjection.cs
├── 📁 BugTracker.Domain
│   ├── 📁 Common
│   │   └── 📄 BaseEntity.cs
│   ├── 📁 Entities
│   │   ├── 📄 ActivityLog.cs
│   │   ├── 📄 Attachment.cs
│   │   ├── 📄 AuditLog.cs
│   │   ├── 📄 Comment.cs
│   │   ├── 📄 Epic.cs
│   │   ├── 📄 Issue.cs
│   │   ├── 📄 Project.cs
│   │   ├── 📄 ProjectMember.cs
│   │   ├── 📄 RefreshToken.cs
│   │   ├── 📄 Sprint.cs
│   │   └── 📄 User.cs
│   ├── 📁 Enums
│   │   ├── 📄 ActivityAction.cs
│   │   ├── 📄 AuditAction.cs
│   │   ├── 📄 EpicStatus.cs
│   │   ├── 📄 IssueStatus.cs
│   │   ├── 📄 IssueType.cs
│   │   ├── 📄 Priority.cs
│   │   ├── 📄 ProjectRole.cs
│   │   ├── 📄 ProjectStatus.cs
│   │   ├── 📄 SprintStatus.cs
│   │   └── 📄 SystemRole.cs
│   ├── 📁 Exceptions
│   └── 📄 BugTracker.Domain.csproj
├── 📁 BugTracker.Infrastructure
│   ├── 📁 Configurations
│   │   ├── 📄 JwtSettings.cs
│   │   ├── 📄 RefreshTokenSettings.cs
│   │   └── 📄 S3Settings.cs
│   ├── 📁 Extensions
│   │   ├── 📄 AuthenticationConfiguration.cs
│   │   ├── 📄 DatabaseInitializerExtensions.cs
│   │   ├── 📄 RedisCacheExtensions.cs
│   │   └── 📄 S3Configuration.cs
│   ├── 📁 Migrations
│   │   ├── 📄 20260803200019_InitialCreate.cs
│   │   ├── 📄 20260803200019_InitialCreate.Designer.cs
│   │   ├── 📄 20260805202850_AddEpicStatus.cs
│   │   ├── 📄 20260805202850_AddEpicStatus.Designer.cs
│   │   ├── 📄 20261002180150_AddAuditLog.cs
│   │   ├── 📄 20261002180150_AddAuditLog.Designer.cs
│   │   └── 📄 BugTrackerDbContextModelSnapshot.cs
│   ├── 📁 Persistence
│   │   ├── 📁 Configurations
│   │   │   ├── 📄 ActivityLogConfiguration.cs
│   │   │   ├── 📄 AttachmentConfiguration.cs
│   │   │   ├── 📄 AuditLogConfiguration.cs
│   │   │   ├── 📄 CommentConfiguration.cs
│   │   │   ├── 📄 EpicConfiguration.cs
│   │   │   ├── 📄 IssueConfiguration.cs
│   │   │   ├── 📄 ProjectConfiguration.cs
│   │   │   ├── 📄 ProjectMemberConfiguration.cs
│   │   │   ├── 📄 RefreshTokenConfiguration.cs
│   │   │   ├── 📄 SprintConfiguration.cs
│   │   │   └── 📄 UserConfiguration.cs
│   │   ├── 📁 Repositories
│   │   │   ├── 📄 ActivityLogRepository.cs
│   │   │   ├── 📄 AttachmentRepository.cs
│   │   │   ├── 📄 AuditLogRepository.cs
│   │   │   ├── 📄 CommentRepository.cs
│   │   │   ├── 📄 EpicRepository.cs
│   │   │   ├── 📄 IssueRepository.cs
│   │   │   ├── 📄 ProjectMemberRepository.cs
│   │   │   ├── 📄 ProjectRepository.cs
│   │   │   ├── 📄 RefreshTokenRepository.cs
│   │   │   ├── 📄 Repository.cs
│   │   │   ├── 📄 SprintRepository.cs
│   │   │   └── 📄 UserRepository.cs
│   │   ├── 📁 Seed
│   │   │   └── 📄 DatabaseSeeder.cs
│   │   ├── 📄 BugTrackerDbContext.cs
│   │   ├── 📄 EfTransaction.cs
│   │   └── 📄 UnitOfWork.cs
│   ├── 📁 Services
│   │   ├── 📄 BcryptPasswordHasher.cs
│   │   ├── 📄 FileValidationService.cs
│   │   ├── 📄 JwtTokenService.cs
│   │   ├── 📄 RedisCacheService.cs
│   │   ├── 📄 RefreshTokenGenerator.cs
│   │   └── 📄 S3FileStorageService.cs
│   ├── 📄 BugTracker.Infrastructure.csproj
│   └── 📄 DependencyInjection.cs
├── 📁 BugTracker.IntegrationTests
│   ├── 📁 ActivityLogs
│   │   └── 📄 GetByIssueTests.cs
│   ├── 📁 Attachments
│   │   ├── 📄 DeleteAttachmentTests.cs
│   │   ├── 📄 DownloadAttachmentTests.cs
│   │   ├── 📄 GetByIdTests.cs
│   │   ├── 📄 GetByIssueTests.cs
│   │   └── 📄 UploadAttachmentTests.cs
│   ├── 📁 Auth
│   │   ├── 📄 AuthTestBase.cs
│   │   ├── 📄 LoginTests.cs
│   │   ├── 📄 LogoutTestBase.cs
│   │   └── 📄 RefreshTests.cs
│   ├── 📁 Comments
│   │   ├── 📄 CreateCommentTests.cs
│   │   ├── 📄 DeleteCommentTests.cs
│   │   ├── 📄 GetByIdTests.cs
│   │   ├── 📄 GetByIssueTests.cs
│   │   └── 📄 UpdateCommentTests.cs
│   ├── 📁 Epics
│   │   ├── 📄 ChangeStatusTests.cs
│   │   ├── 📄 CreateEpicTests.cs
│   │   ├── 📄 DeleteEpicTests.cs
│   │   ├── 📄 GetActiveByProjectTests.cs
│   │   ├── 📄 GetAllByProjectTests.cs
│   │   ├── 📄 GetByIdTests.cs
│   │   ├── 📄 GetByIdWithDetailsTests.cs
│   │   └── 📄 UpdateEpicTests.cs
│   ├── 📁 Issues
│   │   ├── 📄 AssignIssueTests.cs
│   │   ├── 📄 ChangeStatusTests.cs
│   │   ├── 📄 ChangeStoryPointsTests.cs
│   │   ├── 📄 CreateIssueTests.cs
│   │   ├── 📄 DeleteIssueTests.cs
│   │   ├── 📄 GetByIdTests.cs
│   │   ├── 📄 GetByProjectTests.cs
│   │   ├── 📄 MoveToEpicTests.cs
│   │   ├── 📄 MoveToSprintTests.cs
│   │   ├── 📄 ReorderIssuesTests.cs
│   │   └── 📄 UpdateIssueTests.cs
│   ├── 📁 ProjectMembers
│   │   ├── 📄 AddMemberTests.cs
│   │   ├── 📄 ChangeRoleTests.cs
│   │   ├── 📄 GetMembersTests.cs
│   │   ├── 📄 GetMemberTests.cs
│   │   └── 📄 RemoveMemberTests.cs
│   ├── 📁 Projects
│   │   ├── 📄 ActivateProjectTests.cs
│   │   ├── 📄 ArchiveProjectTests.cs
│   │   ├── 📄 ChangeOwnerTests.cs
│   │   ├── 📄 CreateProjectTests.cs
│   │   ├── 📄 DeleteProjectTests.cs
│   │   ├── 📄 GetAllTests.cs
│   │   ├── 📄 GetByIdTests.cs
│   │   ├── 📄 GetByKeyTests.cs
│   │   ├── 📄 ProjectsTestBase.cs
│   │   └── 📄 UpdateProjectTests.cs
│   ├── 📁 Sprints
│   │   ├── 📄 CompleteSprintTests.cs
│   │   ├── 📄 CreateSprintTests.cs
│   │   ├── 📄 DeleteSprintTests.cs
│   │   ├── 📄 GetAllByProjectTests.cs
│   │   ├── 📄 GetByIdTests.cs
│   │   ├── 📄 StartSprintTests.cs
│   │   └── 📄 UpdateSprintTests.cs
│   ├── 📁 Users
│   │   ├── 📄 ActivateUserTests.cs
│   │   ├── 📄 AdminCreateUserTests.cs
│   │   ├── 📄 ChangePasswordTests.cs
│   │   ├── 📄 ChangeSystemRoleTests.cs
│   │   ├── 📄 CreateUserTests.cs
│   │   ├── 📄 DeactivateUserTests.cs
│   │   ├── 📄 GetActiveUsersTests.cs
│   │   ├── 📄 GetAllUsersTests.cs
│   │   ├── 📄 GetByIdTests.cs
│   │   ├── 📄 GetCurrentUserTests.cs
│   │   ├── 📄 ResetPasswordTests.cs
│   │   ├── 📄 UnlockUserTests.cs
│   │   ├── 📄 UpdateUserTests.cs
│   │   └── 📄 UsersTestBase.cs
│   ├── 📁 Validators
│   │   ├── 📁 Comments
│   │   │   ├── 📄 CreateCommentValidator.cs
│   │   │   └── 📄 UpdateCommentValidator.cs
│   │   ├── 📁 Issues
│   │   │   ├── 📄 CreateIssueValidator.cs
│   │   │   └── 📄 UpdateIssueValidator.cs
│   │   ├── 📁 Projects
│   │   └── 📁 Sprints
│   │       ├── 📄 CreateSprintValidator.cs
│   │       └── 📄 UpdateSprintValidator.cs
│   ├── 📄 AssemblyInfo.cs
│   ├── 📄 BugTracker.IntegrationTests.csproj
│   └── 📄 CustomWebApplicationFactory.cs
├── 📁 BugTracker.UnitTests
│   ├── 📁 Services
│   │   ├── 📁 IssueServiceTests
│   │   │   ├── 📄 IssueServiceAssignmentTests.cs
│   │   │   ├── 📄 IssueServiceCreateTests.cs
│   │   │   ├── 📄 IssueServiceEpicTests.cs
│   │   │   ├── 📄 IssueServiceReadTests.cs
│   │   │   ├── 📄 IssueServiceReorderDeleteTests.cs
│   │   │   ├── 📄 IssueServiceSprintTests.cs
│   │   │   ├── 📄 IssueServiceStatusTests.cs
│   │   │   ├── 📄 IssueServiceTestBase.cs
│   │   │   └── 📄 IssueServiceUpdateTests.cs
│   │   ├── 📄 ActivityLogServiceTests.cs
│   │   ├── 📄 AttachmentServiceTests.cs
│   │   ├── 📄 AuthServiceTests.cs
│   │   ├── 📄 CommentServiceTests.cs
│   │   ├── 📄 EpicServiceTests.cs
│   │   ├── 📄 ProjectMemberServiceTests.cs
│   │   ├── 📄 ProjectServiceTests.cs
│   │   ├── 📄 SprintServiceTests.cs
│   │   └── 📄 UserServiceTests.cs
│   └── 📄 BugTracker.UnitTests.csproj
├── 📁 PerformanceTests
│   ├── 📄 baseline.md
│   ├── 📄 baseline-reads.js
│   └── 📄 issues-test.js
├── 📄 .dockerignore
├── 📄 .env
├── 📄 .env.prod
├── 📄 .gitignore
├── 📄 BugTracker.sln
├── 📄 docker-compose.prod.yml
├── 📄 docker-compose.yml
├── 📄 Dockerfile
├── 📄 issues-test.js
└── 📄 project-tree.txt
```

---

## Architecture and technical diagrams

The following diagrams provide a visual overview of BugTracker's architecture, infrastructure, request processing, domain model, authentication flow, and CI pipeline. They complement the technical documentation by illustrating how the main components interact.

### Global architecture — Clean Architecture

```mermaid
flowchart TB
    subgraph Presentation
        API[BugTracker.API<br/>Controllers · Middleware · Authentication]
    end

    subgraph Application
        APP[BugTracker.Application<br/>Services · DTOs · Validators · Interfaces]
    end

    subgraph Domain
        DOM[BugTracker.Domain<br/>Entities · Enums]
    end

    subgraph Infrastructure
        INF[BugTracker.Infrastructure<br/>EF Core · Redis · S3/MinIO · Repositories]
    end

    API --> APP
    APP --> DOM
    INF --> APP
    INF --> DOM
    API --> INF
```

The diagram illustrates the four main application projects, their responsibilities, and the dependency direction. Unit and integration test projects are kept separate from the runtime application layers.

### System context — local environment vs. production

```mermaid
flowchart LR
    Client[Client / Postman / Frontend]

    subgraph Runtime
        API[ASP.NET Core 8 API]
        SQL[(SQL Server / Azure SQL)]
        REDIS[(Redis)]
        FILES[MinIO local<br/>or Backblaze B2 production]
    end

    Client -->|HTTPS + JWT| API
    API --> SQL
    API --> REDIS
    API --> FILES
```

This diagram compares the local development environment with the production deployment, showing the API and its dependencies. It also highlights the use of MinIO locally and Backblaze B2 in production as alternative S3-compatible storage providers.

### HTTP request pipeline — middleware

```mermaid
flowchart TD
    R[Request] --> EX[GlobalExceptionMiddleware]
    EX --> SH[SecurityHeadersMiddleware]
    SH --> HTTPS[HTTPS Redirection]
    HTTPS --> CORS[CORS]
    CORS --> AUTH[Authentication]
    AUTH --> AUTHZ[Authorization]
    AUTHZ --> RL[Rate Limiter]
    RL --> HC[Health Checks]
    HC --> CTRL[Controllers]
    CTRL --> S[Application Services]
    S --> UoW[Unit of Work / Repositories]
```

This diagram provides a high-level view of request processing, including exception handling, security headers, HTTPS redirection, CORS, authentication, authorization, rate limiting, and application execution.

### Business domain — simplified view

```mermaid
erDiagram
    User ||--o{ ProjectMember : has
    Project ||--o{ ProjectMember : has
    Project ||--o{ Epic : contains
    Project ||--o{ Sprint : contains
    Project ||--o{ Issue : contains
    Epic ||--o{ Issue : groups
    Sprint ||--o{ Issue : plans
    Issue ||--o{ Comment : has
    Issue ||--o{ Attachment : has
    Issue ||--o{ ActivityLog : tracks
    User ||--o{ RefreshToken : owns
    User ||--o{ AuditLog : performs

    User {
        guid Id
        string Email
        string Role
    }

    RefreshToken {
        guid Id
        guid UserId
        string Token
        datetime ExpiresAt
        datetime CreatedAt
    }

    Project {
        guid Id
        string Key
        string Name
        string Status
    }

    Issue {
        guid Id
        string Title
        string Status
        int StoryPoints
    }
```

This diagram presents the main BugTracker domain entities and their relationships, including users, projects, project memberships, sprints, epics, issues, comments, attachments, activity logs, refresh tokens, and audit logs. It provides a simplified overview of the domain model and how its core entities interact.

### Authentication — JWT and refresh-token lifecycle

```mermaid
sequenceDiagram
    participant C as Client
    participant API as API
    participant DB as SQL Server

    C->>API: POST /api/Auth/login
    API->>DB: Verify user credentials
    API-->>C: AccessToken + RefreshToken
    C->>API: Request + Bearer AccessToken
    API->>API: Validate JWT + authorization policies
    API-->>C: 200 / 401 / 403
```

This diagram illustrates the authentication lifecycle, including user login, credential verification, access-token issuance, JWT validation for protected endpoints, and the refresh-token mechanism used to renew authentication tokens.

### CI pipeline — GitHub Actions

```mermaid
flowchart LR
    Push[Push / Pull Request] --> Build[Build]
    Build --> Unit[Unit Tests]
    Unit --> Int[Integration Tests]
    Int --> Docker[Docker Build]
    Docker --> GHCR[Publish image to GHCR]
    GHCR --> Deploy[Manual redeployment<br/>Back4app]
```

This diagram illustrates the GitHub Actions CI workflow, from source-code validation and testing to Docker image publication on GHCR. The subsequent Back4app redeployment is performed manually.

### Attachment upload — database and object-storage interaction

```mermaid
sequenceDiagram
    participant C as Client
    participant API as API
    participant DB as SQL Server
    participant S3 as MinIO / Backblaze B2

    C->>API: POST attachment
    API->>S3: Upload file

    alt Upload successful
        API->>DB: Insert metadata
        alt Database operation successful
            API-->>C: 201 Created
        else Database operation failed
            API-->>C: 500 Internal Server Error
        end
    else Upload failed
        API-->>C: Storage error
    end
```

This diagram illustrates the attachment upload process, showing how file binaries are stored in S3-compatible object storage while attachment metadata is persisted in SQL Server.

---

## DTOs and data flow

DTOs (Data Transfer Objects) define the data exchanged through the API. They keep HTTP request/response contracts separate from EF Core entities and prevent persistence models from becoming the public API contract.

The application uses request and response DTOs for the main modules:

- **Authentication and users:** Registration, login, token, and user data contracts.
- **Projects:** Create/update requests, project responses, and project filtering.
- **Members:** Membership and project-role operations.
- **Sprints and epics:** Create/update requests and response representations.
- **Issues:** Creation, update, assignment, status/priority changes, filtering, and issue responses.
- **Comments:** Comment creation, update, and response data.
- **Attachments:** Attachment metadata and upload/download-related responses.
- **Activity logs:** Read-only activity representations.
- **Audit logs:** Audit-event creation, filtering, and response representations.

Filter DTOs carry query parameters such as pagination and filtering criteria. For example, `ProjectFilterDto` provides project-list filtering and pagination parameters.

### Typical request flow

```text
HTTP Request
    |
    v
API Controller
    |
    v
Request DTO
    |
    v
Application Service
    |
    +----> Authorization / business rules
    |
    +----> Repository / Unit of Work
                |
                v
        Entity Framework Core
                |
                v
            SQL Server
    |
    v
Manual mapping to Response DTO
    |
    v
HTTP Response
```

This keeps API contracts explicit and allows the application to evolve without exposing its database entities directly.

---

## Authentication and authorization

Authentication answers **who is making the request**. Authorization determines **what that authenticated user is allowed to do**.

### JWT authentication

Protected endpoints use the JWT bearer authentication scheme. After a successful login, the client sends the access token in the HTTP header:

```http
Authorization: Bearer <access-token>
```

Refresh-token operations support renewing access without asking the user to enter credentials for every token expiration. Token lifecycle and revocation are handled by the backend.

### Two authorization levels

BugTracker distinguishes:

1. **System-level roles**, which apply across the platform.
2. **Project-level roles**, which apply only within a specific project.

Authorization is not based only on the presence of `[Authorize]`. The application also checks resource access, project membership, ownership, and the permissions associated with the operation.

Examples of authorization policies and handlers include:

- `CanViewProject`
- `CanManageProject`
- `CanViewUser`

A platform administrator can have broader access, while a regular user must satisfy the applicable project-level rules. The project membership model prevents a user from accessing another project's resources merely by knowing an identifier.

---

## Request validation

Request validation is handled through dedicated validator classes in the Application layer. This keeps input constraints close to the application use cases and avoids relying exclusively on the client to send valid data.

The implemented validators cover:

- **Comments:** `CreateCommentValidator` and `UpdateCommentValidator`.
- **Issues:** `CreateIssueValidator` and `UpdateIssueValidator`.
- **Sprints:** `CreateSprintValidator` and `UpdateSprintValidator`.

The corresponding validator test classes are organized in `BugTracker.IntegrationTests/Validators/`.

Validation complements, but does not replace, business-rule checks and authorization. A structurally valid request can still be rejected when it violates a business rule or when the authenticated user is not allowed to perform the operation.

---

## Rate limiting

The API includes ASP.NET Core rate limiting to control request frequency and reduce the impact of excessive traffic on application endpoints and supporting services.

The configuration is centralized in `BugTracker.API/Extensions/RateLimitingExtensions.cs`. The API also applies endpoint-specific rate-limiting policies where configured, including the attachment-upload route. Requests that exceed an applicable limit are rejected with HTTP `429 Too Many Requests`.

The current global policy is configured for **100 requests per minute per client IP**, with a `Retry-After`-style response detail (`retryAfterSeconds`) indicating when a retry can be attempted. Uploads have a separate policy so that resource-intensive file operations can be controlled independently of ordinary API requests.

Rate limiting is an additional protection layer. It does not replace authentication, authorization, input validation, file validation, or infrastructure-level traffic controls.

---

## Technology stack

| Category | Technology | Purpose |
|---|---|---|
| Language | C# | Main development language |
| Framework | ASP.NET Core 8 | REST API |
| ORM | Entity Framework Core 8 | Data access and persistence |
| Database | SQL Server | Relational data store |
| Authentication | JWT Bearer | API authentication |
| Authorization | ASP.NET Core policies and handlers | Role-, membership-, and resource-based access |
| Validation | Application validators | Validate incoming DTOs before use-case execution |
| Rate limiting | ASP.NET Core | Control request rates through configured policies |
| Mapping | ManualMapper | DTO/entity transformations |
| Cache | Redis | Distributed cache |
| Local object storage | MinIO | S3-compatible local file storage |
| Production object storage | Backblaze B2 | S3-compatible file storage |
| Containers | Docker, Docker Compose | Local environment and API image |
| CI | GitHub Actions | Build and test automation |
| Container registry | GitHub Container Registry | Docker image publishing |
| Hosting | Back4app | Production API hosting |
| Database hosting | Azure SQL Database | Production relational database |
| Performance testing | Grafana k6 | Load and response-time testing |
| API exploration | Postman, Swagger/OpenAPI | API testing and development documentation |
| Logging and diagnostics | Serilog, ASP.NET Core health checks | Application logs and service health |

---

## Infrastructure and storage

### Local environment

The local environment uses Docker to run the API and its supporting services. Redis provides the cache, while MinIO provides an S3-compatible object-storage service for local development.

SQL Server is used as the relational database. The local connection configuration depends on the developer's SQL Server instance and the Docker networking setup.

A local Compose environment is used to bring up the required containers and connect them through the Docker network.

### Production environment

The deployed API uses managed and external services:

| Component | Production service |
|---|---|
| API hosting | Back4app |
| Relational database | Azure SQL Database |
| Cache | Redis |
| Object storage | Backblaze B2 |

### Switching between MinIO and Backblaze B2

The application uses an S3-compatible storage integration. The storage implementation is configured through settings rather than hard-coding a provider into the attachment workflow.

- **Development:** The S3-compatible endpoint points to MinIO.
- **Production:** The endpoint, region, bucket, and credentials point to Backblaze B2.

This means the application can keep the same high-level upload/download logic while changing the storage provider through environment-specific configuration.

Attachment metadata (such as the original filename, MIME type, size, and storage key) is stored in SQL Server. The actual file bytes are stored in the object-storage bucket. Pre-signed URLs allow a client to download an object for a limited period without exposing permanent storage credentials.

**Storage note:** The production Backblaze B2 bucket is configured to retain versions. In a versioned bucket, an object deletion can create a delete marker while older versions remain available in the bucket's version history. A successful API delete response should therefore not be interpreted as proof that every historical object version has been permanently erased.

---

## Local development

### Prerequisites

- .NET 8 SDK
- SQL Server
- Docker Desktop with Docker Compose
- Git

### Clone the repository

```bash
git clone https://github.com/jaouadlmchari-hub/BugraTracker.git
cd BugraTracker
```

### Restore and build

```bash
dotnet restore
dotnet build
```

### Configure local dependencies

Start the Docker Compose services from the repository root:

```bash
docker compose up -d --build
```

Make sure SQL Server is running and that the API's local connection string points to the correct SQL Server instance. Configure Redis and MinIO using the local endpoints and credentials defined for your environment.

Apply EF Core migrations:

```bash
dotnet ef database update --project BugTracker.Infrastructure --startup-project BugTracker.API
```

### Run the API

```bash
dotnet run --project BugTracker.API
```

The API's local address is printed by ASP.NET Core at startup. Use the configured local Swagger UI to inspect the endpoints and request schemas.

### Run tests

```bash
dotnet test
```

Do not use production credentials in local settings. Keep local secrets outside source control.

---

## Configuration

The application is configured per environment. Production credentials and connection strings must be supplied through the hosting platform's environment-variable configuration and must never be committed to Git.

The deployment uses environment variables for the database, JWT, Redis, and S3-compatible storage settings. The relevant setting names include:

| Setting | Purpose |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | ASP.NET Core environment |
| `DB_CONNECTION` | SQL Server/Azure SQL connection |
| `JWT_SECRET` | JWT signing secret |
| `REDIS_CONNECTION` | Redis connection |
| `S3_SERVICEURL` | S3-compatible service endpoint |
| `S3_PUBLICSERVICEURL` | Public/base URL used for generated storage links |
| `S3_ACCESSKEY` | Storage access key |
| `S3_SECRETKEY` | Storage secret key |
| `S3_BUCKETNAME` | Object-storage bucket |
| `S3_REGION` | S3-compatible region |

The exact required values depend on the environment. For local development, use local SQL Server, Redis, and MinIO settings. For production, use the Azure SQL, Redis, and Backblaze B2 values configured in the hosting environment.

Never publish `.env` files, connection strings, JWT signing secrets, storage keys, access tokens, or complete pre-signed URLs.

---

## API usage

There is currently no frontend. The API can be tested with Postman or another HTTP client.

The production API base URL is:

```text
https://bugratracker2-tdf3q7m1.back4.app
```

### Suggested first-time testing flow

A new tester can create their own regular account and use it to explore the API. Public registration does not create an administrator account.

1. Register a user.
2. Log in and obtain an access token.
3. Send the token as a Bearer token for protected endpoints.
4. Create a project.
5. Use the project and issue endpoints allowed by the user's permissions.
6. Test comments and attachment workflows within the resources the user can access.

### Register

```http
POST /api/Users
Content-Type: application/json
```

Use the request body defined by the registration endpoint's API contract.

### Log in

```http
POST /api/Auth/login
Content-Type: application/json
```

Use the login response to obtain the access token.

### Call a protected endpoint

```http
GET /api/Projects/{id}
Authorization: Bearer <access-token>
```

The authenticated user must also satisfy the project's authorization rules.

### Upload an attachment

```http
POST /api/issues/{issueId}/attachments
Authorization: Bearer <access-token>
Content-Type: multipart/form-data
```

Use the multipart form field named `file`.

### Download an attachment

```http
GET /api/attachments/{attachmentId}/download
Authorization: Bearer <access-token>
```

### Delete an attachment

```http
DELETE /api/attachments/{attachmentId}
Authorization: Bearer <access-token>
```

For detailed endpoint definitions and request schemas, refer to the API's Swagger documentation in the development environment. Since Swagger is not enabled in production, Postman can be used to test the deployed API.

---

## Testing strategy

Testing is part of the development workflow, not only a final manual check.

### Unit tests

Unit tests focus on application behavior and business logic in isolation. They help verify service-level rules, expected outcomes, and error conditions without requiring a full HTTP request.

### Validator tests

Dedicated validator tests are grouped under `BugTracker.IntegrationTests/Validators/` for the currently implemented comment, issue, and sprint validators. They verify the validation rules independently from the broader endpoint workflows.

### Integration tests

Integration tests exercise the ASP.NET Core application through HTTP using `WebApplicationFactory` and a test client. They validate interactions across more than one layer, including routing, middleware, authentication, authorization, controllers, application services, persistence, and external dependencies configured for the test environment.

The integration-test environment uses real supporting services where required, including SQL Server, Redis, and MinIO, rather than replacing every infrastructure dependency with an in-memory substitute.

### CI test result

The current GitHub Actions workflow reports **344 passing tests**.

### Manual production verification

After deployment, the API was manually checked through Postman. The verification covered authentication, protected project access, project and issue operations, and attachment upload, download, and delete workflows against the deployed services.

---

## CI and container publishing

The GitHub Actions workflow, **BugTracker CI**, automates the main validation and image-publishing steps.

```text
Git push
   |
   v
GitHub Actions
   |
   +--> Restore / Build
   |
   +--> Run unit and integration tests
   |
   +--> Build Docker image
   |
   +--> Publish image to GHCR
```

The workflow runs the test suite and publishes the Docker image to GitHub Container Registry when the pipeline succeeds.

Docker image:

```text
ghcr.io/jaouadlmchari-hub/bugtracker-api:latest
```

Package page:

[BugTracker API image on GitHub Container Registry](https://github.com/users/jaouadlmchari-hub/packages/container/package/bugtracker-api)

Image publishing is automated through GitHub Actions. Redeployment on Back4app is currently performed manually.

---

## Production deployment

The API is deployed on Back4app and uses the production services below:

- **Back4app:** Hosts the ASP.NET Core API container/application.
- **Azure SQL Database:** Stores relational application data.
- **Redis:** Provides the cache service.
- **Backblaze B2:** Stores uploaded file objects through its S3-compatible API.

The application receives its production configuration through environment variables. Secrets are configured in the hosting environment and are not stored in the repository.

The deployment was validated by exercising real API workflows after the services were connected. This helped verify not only that the API started, but also that it could authenticate users, access the production database, apply authorization rules, and communicate with the object-storage service.

---

## Performance testing

Grafana k6 was used to establish a local performance baseline with 1, 10, and 50 virtual users.

The 50-VU baseline produced the following notable result:

| Measurement | Result |
|---|---:|
| Virtual users | 50 |
| HTTP request failures | 0% |
| p95 response time | 5.93 s |
| Initial p95 target | Below 3 s |

All HTTP checks passed in that run, but the p95 response-time target was not met at 50 virtual users. This result is a **local test baseline**, not a production benchmark. It identifies an area for further profiling and optimization rather than proving a production capacity limit.

---

## Health checks

The API exposes health-check endpoints used to inspect application and dependency status:

| Endpoint | Purpose |
|---|---|
| `/health/live` | Liveness check |
| `/health/ready` | Readiness check, including configured dependencies such as SQL Server and Redis |
| `/health` | General health endpoint |

These endpoints help distinguish an application process that is running from one whose required dependencies are ready.

---

## Screenshots

The following screenshots provide visual evidence of BugTracker's architecture, infrastructure, API functionality, automated testing, and deployment.

### 1. Production deployment and infrastructure

**Back4app – API Deployment**

![Back4app Deployment](docs/screenshots/deployment/01-back4app-deployment.png)

**Azure SQL Database**

![Azure SQL Database](docs/screenshots/deployment/02-01-azure-sql-database.png)

![Azure SQL Database Configuration](docs/screenshots/deployment/02-02-azure-sql-database.png)

**Backblaze B2 – Object Storage**

![Backblaze B2](docs/screenshots/deployment/03-backblaze-b2-bucket.png)

**Environment Variables Configuration**

![Environment Variables](docs/screenshots/deployment/04-environment-variables.png)

### 2. CI and Docker

**GitHub Actions – CI Workflow**

![GitHub Actions](docs/screenshots/ci/05-github-actions.png)

**GitHub Container Registry – Published Image**

![GHCR Package](docs/screenshots/ci/06-ghcr-package.png)

**Local Docker Environment**

![Docker Containers](docs/screenshots/docker/07-local-containers.png)

### 3. API functionality

**Swagger UI – API Documentation**

![Swagger UI](docs/screenshots/api/08-01-swagger-ui.jpeg)

![Swagger UI – Additional Endpoints](docs/screenshots/api/08-02-swagger-ui.jpeg)

![Swagger UI – Additional Endpoints](docs/screenshots/api/08-03-swagger-ui.jpeg)

**Authentication – Login**

![Authentication](docs/screenshots/api/09-authentication.png)

**Projects and Issues**

![Projects and Issues](docs/screenshots/api/10-01-projects-and-issues.png)

![Projects and Issues – Additional Operations](docs/screenshots/api/10-02-projects-and-issues.png)

**Attachment Upload – 201 Created**

![Attachment Upload](docs/screenshots/api/11-attachment-upload.jpeg)

**Attachment Download and Delete**

![Attachment Download – Not Found](docs/screenshots/api/12-01-attachment-download-when-not-found-404.png)

![Attachment Download – Found](docs/screenshots/api/12-02-attachment-download-when-found.png)

![Attachment Delete – Found](docs/screenshots/api/12-03-attachment-delete-when-found.png)

![Attachment Delete – Not Found](docs/screenshots/api/12-04-attachment-delete-not-found.png)

### 4. Testing and performance

**Integration Tests – Local Environment**

![Local Integration Tests](docs/screenshots/tests/13-01-integration-tests-local.png)

**Integration Tests – Production Environment**

![Production Integration Tests](docs/screenshots/tests/13-02-integration-tests-prod.png)

**k6 – Performance Before MemoryCache**

![k6 Performance Before MemoryCache](docs/screenshots/tests/14-01-k6-performance-before-memory-cache.png)

**k6 – Performance After MemoryCache**

![k6 Performance After MemoryCache](docs/screenshots/tests/14-02-k6-performance-after-memory-cache.png)

_Performance tests were executed locally. Results should be interpreted according to the tested virtual-user scenarios and configured thresholds._

### 5. System architecture

**BugTracker – System Architecture**

![BugTracker System Architecture](docs/screenshots/architecture/15-system-architecture.jpeg)

### Security considerations

Before publishing, ensure that screenshots do not expose sensitive information such as:

- Passwords and user credentials.
- JWT access tokens and refresh tokens.
- Database connection strings.
- Storage access keys and secret keys.
- Complete pre-signed URLs.

---

## Current limitations

- There is no frontend application yet; the project currently exposes a backend REST API.
- Swagger is used for local development but is not enabled in the production environment.
- Production redeployment on Back4app is currently manual; GitHub Actions automates build, tests, and GHCR image publishing.
- The 50-VU local k6 run did not meet the initial p95 response-time target and requires further performance investigation.
- Backblaze B2 bucket versioning retains historical object versions; permanent removal of all historical versions is a separate storage-management operation.

---

## Project links

- **Repository:** [BugTracker](https://github.com/jaouadlmchari-hub/BugraTracker)
- **Container image:** [GHCR – BugTracker API](https://github.com/users/jaouadlmchari-hub/packages/container/package/bugtracker-api)
- **Production API:** `https://bugratracker2-tdf3q7m1.back4.app`

> **Note:** The Back4app deployment URL may change when the application is redeployed. If the URL is no longer accessible, check the latest deployment configuration on Back4app for the current API endpoint.

---

_BugTracker is an evolving backend project. This README describes its current implementation, architecture, and production deployment._
