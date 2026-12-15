# BugTracker

A backend-first project management and issue-tracking REST API built
with **ASP.NET Core 8**, **Entity Framework Core**, and **SQL Server**.
BugTracker provides project and team management, Scrum planning, issue
tracking, collaboration, attachment storage, activity history, and
role-based access control.

The project was developed as a complete backend engineering exercise:
from requirements analysis and domain modelling to implementation,
automated testing, containerization, CI, and deployment to a production
environment.

> **Project status:** The API is deployed and connected to production
> services. There is currently no frontend application. The API can be
> explored with Postman using the public registration and login
> endpoints, then tested with the JWT returned by authentication.
> Swagger is available in the development environment but is not enabled
> in production.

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
- [Authentication and
  authorization](#authentication-and-authorization)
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

---

## Overview

BugTracker is a REST API for organizing software projects and tracking
work items. It is inspired by the workflows found in project-management
tools: projects contain members, sprints, epics, and issues; issues can
be assigned, prioritized, discussed, and accompanied by files; and
relevant changes are recorded in an activity history.

The API is designed to be consumed by an independent client such as a
web frontend, mobile application, or API tool. The frontend is
intentionally outside the current project scope.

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

The objective was not only to implement CRUD endpoints, but to build a
backend whose responsibilities are separated, whose business rules are
enforced on the server, and whose dependencies can be configured for
local development and production.

The work covered the main stages of a software project:

1.  **Analysis:** identify the actors, system boundaries, expected
    workflows, and responsibilities.
2.  **Requirements:** define functional requirements, non-functional
    concerns, user stories, acceptance criteria, and business rules.
3.  **Design:** model the domain, relationships, authorization
    boundaries, API contracts, and application architecture.
4.  **Implementation:** develop the domain, application services,
    persistence, API endpoints, DTOs, and security mechanisms.
5.  **Verification:** write unit and integration tests and validate API
    workflows.
6.  **Delivery:** containerize the application, automate build and test
    execution, publish the Docker image, and deploy the API.
7.  **Production validation:** test authentication, authorization,
    database operations, and file-storage operations against the
    deployed API.

The initial design documentation was used as a reference and evolved
during implementation. This README describes the implemented project and
its current deployment rather than treating every early design target as
a delivered feature.

---

## Requirements and design

### Actors and access levels

BugTracker separates platform-level identity from project-level
membership.

- **System administrator:** has platform-wide administrative
  privileges.
- **Regular user:** receives the normal user role during registration;
  registration does not grant administrator privileges.
- **Project member:** a user who belongs to a particular project and
  has a role within that project.

A user's system role and project role are distinct. Project membership
is evaluated when accessing project-owned resources.

### Functional areas

The requirements and use cases were organized around these areas:

---

Area Main responsibilities

---

Authentication and users Register, log in, manage the
authenticated identity and tokens

Projects Create, consult, update, and manage
projects

Project members Add members and manage their
project-level roles

Sprints Organize work into iterations and
manage sprint state

Epics Group related work at a higher
level

Issues Create, assign, prioritize, update,
and track work items

Comments Support discussion on issues

Attachments Upload, download, and delete issue
files

Activity logs Keep a history of relevant issue
actions

---

### Business rules

Business rules are enforced by the backend rather than trusted to a
future frontend. Examples include:

- A newly registered account receives the regular user role, not the
  administrator role.
- A project is associated with its creator and its members.
- A user can only access project resources when the applicable system
  and project authorization rules allow it.
- An issue belongs to a project and can optionally be associated with
  a sprint.
- An assignee must satisfy the project's membership rules.
- Issue changes are validated by the application before persistence.
- Comments and attachments are associated with their parent issue.
- Relevant issue operations create activity-history entries.
- Attachment metadata is persisted in SQL Server while the file
  content is stored in object storage.

The detailed rules are implemented across application services,
authorization handlers, and persistence constraints. The original design
document contains additional planned rules; only rules implemented in
the current code should be considered part of the delivered API
contract.

---

## Features

### Authentication and user management

- Public user registration.
- Login using credentials.
- JWT bearer authentication for protected API routes.
- Refresh-token support.
- Password and account-security controls.
- Authenticated user context used by authorization policies.

A registered user is not automatically an administrator. Administrative
privileges are controlled separately from public registration.

### Project and member management

- Create and retrieve projects.
- Update project information.
- Manage project membership.
- Associate a project role with each membership.
- Restrict access to projects and their resources according to
  membership and permissions.

### Sprints and epics

- Organize project work into sprints.
- Manage sprint information and lifecycle.
- Associate issues with the relevant project planning structure.
- Use epics to group related work.

### Issue tracking

Issues represent work such as bugs, features, or tasks. The API supports
issue creation and retrieval, updates, assignment, status and priority
management, and project-scoped access checks.

Collection endpoints support filtering and pagination where implemented.
Pagination parameters are represented through request DTOs such as
`ProjectFilterDto` and related filter contracts.

### Comments and activity history

- Add comments to issues.
- Apply ownership and authorization rules to comment operations.
- Record relevant actions in the activity history.
- Retrieve activity information for traceability.

Activity records are generated by backend workflows; clients do not
decide which audit events should exist.

### Attachments

- Upload files to an issue using multipart form data.
- Persist attachment metadata in SQL Server.
- Store the binary content in an S3-compatible object-storage service.
- Generate temporary pre-signed download URLs.
- Download and delete attachments through protected API endpoints.

The API uses a generated storage key rather than relying on the original
filename as the object key.

---

## Domain model

The main domain entities include:

---

Entity Responsibility

---

`User` User identity and system-level role

`RefreshToken` Refresh-token lifecycle and
revocation data

`Project` Project information and ownership

`ProjectMember` Relationship between a user and a
project, including the project role

`Sprint` A project iteration

`Epic` A higher-level grouping of related
work

`Issue` A bug, feature, task, or other work
item

`Comment` Discussion associated with an issue

`Attachment` File metadata associated with an
issue

`ActivityLog` Record of relevant actions and
changes

---

### Main relationships

- A user can own multiple projects.
- A project can have multiple members through `ProjectMember`.
- A project contains sprints, epics, and issues.
- An issue belongs to a project and may be associated with a sprint
  and an epic.
- An issue can have comments, attachments, and activity-log entries.
- Users can create issues, write comments, upload attachments, and
  generate activity entries.

Entity Framework Core configurations define the relationships, foreign
keys, indexes, and delete behaviors used by the persistence model.

---

## Architecture

BugTracker follows **Clean Architecture** with four main application projects.

```text
BugTracker/
â”œâ”€â”€ BugTracker.API/
â”‚   â”œâ”€â”€ Controllers/
â”‚   â”œâ”€â”€ Middleware/
â”‚   â”œâ”€â”€ Services/
â”‚   â””â”€â”€ Program.cs
â”‚
â”œâ”€â”€ BugTracker.Application/
â”‚   â”œâ”€â”€ DTOs/
â”‚   â”œâ”€â”€ Interfaces/
â”‚   â”œâ”€â”€ Services/
â”‚   â””â”€â”€ Mapping/
â”‚
â”œâ”€â”€ BugTracker.Domain/
â”‚   â”œâ”€â”€ Entities/
â”‚   â”œâ”€â”€ Enums/
â”‚   â”œâ”€â”€ Exceptions/
â”‚   â””â”€â”€ Interfaces/
â”‚
â”œâ”€â”€ BugTracker.Infrastructure/
â”‚   â”œâ”€â”€ Persistence/
â”‚   â”œâ”€â”€ Repositories/
â”‚   â”œâ”€â”€ Services/
â”‚   â””â”€â”€ Extensions/
â”‚
â”œâ”€â”€ BugTracker.UnitTests/
â”œâ”€â”€ BugTracker.IntegrationTests/
â”œâ”€â”€ BugTracker.PerformanceTests/
â””â”€â”€ .github/
    â””â”€â”€ workflows/
```

The exact directory names may evolve, but the responsibilities are:

- **Domain:** business entities, domain concepts, enums, and domain-level abstractions. It does not depend on the API or infrastructure.
- **Application:** use cases, application services, DTO contracts, service interfaces, and orchestration of business operations.
- **Infrastructure:** Entity Framework Core, SQL Server persistence, repositories, external-service integrations, caching, and storage implementations.
- **API:** HTTP controllers, middleware, authentication/authorization configuration, dependency-injection composition, and application startup.

### Dependency direction

The architecture keeps business rules independent from infrastructure details. The API exposes application use cases, while Infrastructure provides implementations for persistence and external services.

### Patterns and implementation choices

- **Dependency Injection:** application and infrastructure services are registered through the ASP.NET Core dependency-injection container.
- **Repository and Unit of Work:** used to organize persistence access and coordinate database changes.
- **Manual mapping:** DTO-to-domain and domain-to-DTO transformations are handled through the project's manual mapping implementation (`ManualMapper`), rather than AutoMapper.
- **Options/configuration pattern:** environment-specific settings are provided through configuration and environment variables.
- **Middleware:** cross-cutting HTTP concerns, including centralized exception handling, are handled in the API pipeline.

### Detailed Project Structure

The following tree provides a more detailed view of the project's organization, including the main implementation files, application services, persistence components, and test suites.

```text
ðŸ“ BugTracker
â”œâ”€â”€ ðŸ“ .github
â”‚   â””â”€â”€ ðŸ“ workflows
â”‚       â””â”€â”€ ðŸ“„ ci.yml
â”œâ”€â”€ ðŸ“ BugTracker.API
â”‚   â”œâ”€â”€ ðŸ“ Authorization
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Handlers
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CanChangeIssueStatusHandler.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CanChangeProjectOwnerHandler.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CanDeleteAttachmentHandler.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CanDeleteCommentHandler.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CanEditCommentHandler.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CanEditIssueHandler.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CanManageProjectHandler.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CanViewProjectHandler.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ CanViewUserHandler.cs
â”‚   â”‚   â””â”€â”€ ðŸ“ Requirements
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ CanChangeIssueStatusRequirement.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ CanChangeProjectOwnerRequirement.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ CanDeleteAttachmentRequirement.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ CanDeleteCommentRequirement.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ CanEditCommentRequirement.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ CanEditIssueRequirement.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ CanManageProjectRequirement.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ CanViewProjectRequirement.cs
â”‚   â”‚       â””â”€â”€ ðŸ“„ CanViewUserRequirement.cs
â”‚   â”œâ”€â”€ ðŸ“ Controllers
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ActivityLogsController.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AttachmentsController.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuditLogsController.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuthController.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CommentsController.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ EpicsController.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssuesController.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectMembersController.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectsController.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ SprintsController.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UsersController.cs
â”‚   â”œâ”€â”€ ðŸ“ Extensions
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuthorizationConfiguration.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ HealthChecksExtensions.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ JwtBearerConfiguration.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ OpenTelemetryExtensions.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ RateLimitingExtensions.cs
â”‚   â”œâ”€â”€ ðŸ“ Middleware
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GlobalExceptionMiddleware.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ SecurityHeadersMiddleware.cs
â”‚   â”œâ”€â”€ ðŸ“ Properties
â”‚   â”‚   â””â”€â”€ ðŸ“„ launchSettings.json
â”‚   â”œâ”€â”€ ðŸ“ Services
â”‚   â”‚   â””â”€â”€ ðŸ“„ CurrentUserService.cs
â”‚   â”œâ”€â”€ ðŸ“„ appsettings.Development.json
â”‚   â”œâ”€â”€ ðŸ“„ appsettings.json
â”‚   â”œâ”€â”€ ðŸ“„ appsettings.Testing.json
â”‚   â”œâ”€â”€ ðŸ“„ BugTracker.API.csproj
â”‚   â”œâ”€â”€ ðŸ“„ BugTracker.API.http
â”‚   â”œâ”€â”€ ðŸ“„ dotnet-tools.json
â”‚   â””â”€â”€ ðŸ“„ Program.cs
â”œâ”€â”€ ðŸ“ BugTracker.Application
â”‚   â”œâ”€â”€ ðŸ“ Configuration
â”‚   â”‚   â””â”€â”€ ðŸ“„ AuthenticationSettings.cs
â”‚   â”œâ”€â”€ ðŸ“ DTOs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ ActivityLogs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ ActivityLogDto.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Attachment
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AttachmentDto.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ CreateAttachmentDto.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Audit
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuditLogDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuditLogFilterDto.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ CreateAuditLogDto.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Auth
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuthResponseDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ LoginDto.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ RefreshTokenDto.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Comments
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CommentDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateCommentDto.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateCommentDto.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Common
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ PagedResultDto.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Epics
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangeEpicStatusDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateEpicDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ EpicDetailsDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ EpicDto.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateEpicDto.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Issues
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AssignIssueDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangeIssueStatusDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangeStoryPointsDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateIssueDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueFilterDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ MoveIssueToEpicDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ MoveIssueToSprintDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ReorderIssueItemDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ReorderIssuesDto.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateIssueDto.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ ProjectMembers
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AddProjectMemberDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangeProjectMemberRoleDto.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ ProjectMemberDto.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Projects
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangeProjectOwnerDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateProjectDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectFilterDto.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateProjectDto.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Sprints
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateSprintDto.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ SprintDto.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateSprintDto.cs
â”‚   â”‚   â””â”€â”€ ðŸ“ Users
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ AdminCreateUserDto.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ ChangePasswordDto.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ CreateUserDto.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ ResetPasswordDto.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ UpdateUserDto.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ UserDto.cs
â”‚   â”‚       â””â”€â”€ ðŸ“„ UserFilterDto.cs
â”‚   â”œâ”€â”€ ðŸ“ Exceptions
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ BusinessRuleException.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ConflictException.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ForbiddenException.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ NotFoundException.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UnauthorizedException.cs
â”‚   â”œâ”€â”€ ðŸ“ Interfaces
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Persistence
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ITransaction.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ IUnitOfWork.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Repositories
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IActivityLogRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IAttachmentRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IAuditLogRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ICommentRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IEpicRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IIssueRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IProjectMemberRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IProjectRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IRefreshTokenRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ISprintRepository.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ IUserRepository.cs
â”‚   â”‚   â””â”€â”€ ðŸ“ Services
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IActivityLogService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IAttachmentService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IAuditService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IAuthService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ ICacheService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ ICommentService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ ICurrentUserService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IEpicService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IFileStorageService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IFileValidationService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IIssueService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IPasswordHasher.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IProjectMemberService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IProjectService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IRefreshTokenGenerator.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ IRefreshTokenService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ ISprintService.cs
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ ITokenService.cs
â”‚   â”‚       â””â”€â”€ ðŸ“„ IUserService.cs
â”‚   â”œâ”€â”€ ðŸ“ Mappings
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ActivityLogMappingExtensions.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AttachmentMappingExtensions.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuditLogMappingExtensions.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CommentMappingExtensions.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ EpicMappingExtensions.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueMappingExtensions.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectMappingExtensions.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectMemberMappingExtensions.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ SprintMappingExtensions.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UserMappingExtensions.cs
â”‚   â”œâ”€â”€ ðŸ“ Models
â”‚   â”‚   â””â”€â”€ ðŸ“ Auth
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ AccessTokenResult.cs
â”‚   â”‚       â””â”€â”€ ðŸ“„ RefreshTokenResult.cs
â”‚   â”œâ”€â”€ ðŸ“ Services
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ActivityLogService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AttachmentService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuditService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuthService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CommentService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ EpicService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectMemberService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ RefreshTokenService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ SprintService.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UserService.cs
â”‚   â”œâ”€â”€ ðŸ“ Validators
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Comments
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateCommentValidator.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateCommentValidator.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Issues
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateIssueValidator.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateIssueValidator.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Projects
â”‚   â”‚   â””â”€â”€ ðŸ“ Sprints
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ CreateSprintValidator.cs
â”‚   â”‚       â””â”€â”€ ðŸ“„ UpdateSprintValidator.cs
â”‚   â”œâ”€â”€ ðŸ“„ BugTracker.Application.csproj
â”‚   â””â”€â”€ ðŸ“„ DependencyInjection.cs
â”œâ”€â”€ ðŸ“ BugTracker.Domain
â”‚   â”œâ”€â”€ ðŸ“ Common
â”‚   â”‚   â””â”€â”€ ðŸ“„ BaseEntity.cs
â”‚   â”œâ”€â”€ ðŸ“ Entities
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ActivityLog.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ Attachment.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuditLog.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ Comment.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ Epic.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ Issue.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ Project.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectMember.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ RefreshToken.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ Sprint.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ User.cs
â”‚   â”œâ”€â”€ ðŸ“ Enums
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ActivityAction.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuditAction.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ EpicStatus.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueStatus.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueType.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ Priority.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectRole.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectStatus.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ SprintStatus.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ SystemRole.cs
â”‚   â”œâ”€â”€ ðŸ“ Exceptions
â”‚   â””â”€â”€ ðŸ“„ BugTracker.Domain.csproj
â”œâ”€â”€ ðŸ“ BugTracker.Infrastructure
â”‚   â”œâ”€â”€ ðŸ“ Configurations
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ JwtSettings.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ RefreshTokenSettings.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ S3Settings.cs
â”‚   â”œâ”€â”€ ðŸ“ Extensions
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuthenticationConfiguration.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ DatabaseInitializerExtensions.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ RedisCacheExtensions.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ S3Configuration.cs
â”‚   â”œâ”€â”€ ðŸ“ Migrations
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ 20260803200019_InitialCreate.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ 20260803200019_InitialCreate.Designer.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ 20260805202850_AddEpicStatus.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ 20260805202850_AddEpicStatus.Designer.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ 20261002180150_AddAuditLog.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ 20261002180150_AddAuditLog.Designer.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ BugTrackerDbContextModelSnapshot.cs
â”‚   â”œâ”€â”€ ðŸ“ Persistence
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Configurations
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ActivityLogConfiguration.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AttachmentConfiguration.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuditLogConfiguration.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CommentConfiguration.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ EpicConfiguration.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueConfiguration.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectConfiguration.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectMemberConfiguration.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ RefreshTokenConfiguration.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ SprintConfiguration.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ UserConfiguration.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Repositories
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ActivityLogRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AttachmentRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuditLogRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CommentRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ EpicRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectMemberRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ RefreshTokenRepository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ Repository.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ SprintRepository.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ UserRepository.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Seed
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ DatabaseSeeder.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ BugTrackerDbContext.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ EfTransaction.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UnitOfWork.cs
â”‚   â”œâ”€â”€ ðŸ“ Services
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ BcryptPasswordHasher.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ FileValidationService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ JwtTokenService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ RedisCacheService.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ RefreshTokenGenerator.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ S3FileStorageService.cs
â”‚   â”œâ”€â”€ ðŸ“„ BugTracker.Infrastructure.csproj
â”‚   â””â”€â”€ ðŸ“„ DependencyInjection.cs
â”œâ”€â”€ ðŸ“ BugTracker.IntegrationTests
â”‚   â”œâ”€â”€ ðŸ“ ActivityLogs
â”‚   â”‚   â””â”€â”€ ðŸ“„ GetByIssueTests.cs
â”‚   â”œâ”€â”€ ðŸ“ Attachments
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ DeleteAttachmentTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ DownloadAttachmentTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByIdTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByIssueTests.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UploadAttachmentTests.cs
â”‚   â”œâ”€â”€ ðŸ“ Auth
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuthTestBase.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ LoginTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ LogoutTestBase.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ RefreshTests.cs
â”‚   â”œâ”€â”€ ðŸ“ Comments
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateCommentTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ DeleteCommentTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByIdTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByIssueTests.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateCommentTests.cs
â”‚   â”œâ”€â”€ ðŸ“ Epics
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangeStatusTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateEpicTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ DeleteEpicTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetActiveByProjectTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetAllByProjectTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByIdTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByIdWithDetailsTests.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateEpicTests.cs
â”‚   â”œâ”€â”€ ðŸ“ Issues
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AssignIssueTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangeStatusTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangeStoryPointsTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateIssueTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ DeleteIssueTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByIdTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByProjectTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ MoveToEpicTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ MoveToSprintTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ReorderIssuesTests.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateIssueTests.cs
â”‚   â”œâ”€â”€ ðŸ“ ProjectMembers
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AddMemberTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangeRoleTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetMembersTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetMemberTests.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ RemoveMemberTests.cs
â”‚   â”œâ”€â”€ ðŸ“ Projects
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ActivateProjectTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ArchiveProjectTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangeOwnerTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateProjectTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ DeleteProjectTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetAllTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByIdTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByKeyTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectsTestBase.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateProjectTests.cs
â”‚   â”œâ”€â”€ ðŸ“ Sprints
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CompleteSprintTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateSprintTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ DeleteSprintTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetAllByProjectTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByIdTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ StartSprintTests.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateSprintTests.cs
â”‚   â”œâ”€â”€ ðŸ“ Users
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ActivateUserTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AdminCreateUserTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangePasswordTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ChangeSystemRoleTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateUserTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ DeactivateUserTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetActiveUsersTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetAllUsersTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetByIdTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ GetCurrentUserTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ResetPasswordTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ UnlockUserTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ UpdateUserTests.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UsersTestBase.cs
â”‚   â”œâ”€â”€ ðŸ“ Validators
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Comments
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateCommentValidator.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateCommentValidator.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Issues
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CreateIssueValidator.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ UpdateIssueValidator.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“ Projects
â”‚   â”‚   â””â”€â”€ ðŸ“ Sprints
â”‚   â”‚       â”œâ”€â”€ ðŸ“„ CreateSprintValidator.cs
â”‚   â”‚       â””â”€â”€ ðŸ“„ UpdateSprintValidator.cs
â”‚   â”œâ”€â”€ ðŸ“„ AssemblyInfo.cs
â”‚   â”œâ”€â”€ ðŸ“„ BugTracker.IntegrationTests.csproj
â”‚   â”œâ”€â”€ ðŸ“„ CustomWebApplicationFactory.cs
â”‚   â””â”€â”€ ðŸ“„ IntegrationTestBase.cs
â”œâ”€â”€ ðŸ“ BugTracker.UnitTests
â”‚   â”œâ”€â”€ ðŸ“ Services
â”‚   â”‚   â”œâ”€â”€ ðŸ“ IssueServiceTests
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueServiceAssignmentTests.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueServiceCreateTests.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueServiceEpicTests.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueServiceReadTests.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueServiceReorderDeleteTests.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueServiceSprintTests.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueServiceStatusTests.cs
â”‚   â”‚   â”‚   â”œâ”€â”€ ðŸ“„ IssueServiceTestBase.cs
â”‚   â”‚   â”‚   â””â”€â”€ ðŸ“„ IssueServiceUpdateTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ActivityLogServiceTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AttachmentServiceTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ AuthServiceTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ CommentServiceTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ EpicServiceTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectMemberServiceTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ ProjectServiceTests.cs
â”‚   â”‚   â”œâ”€â”€ ðŸ“„ SprintServiceTests.cs
â”‚   â”‚   â””â”€â”€ ðŸ“„ UserServiceTests.cs
â”‚   â””â”€â”€ ðŸ“„ BugTracker.UnitTests.csproj
â”œâ”€â”€ ðŸ“ PerformanceTests
â”‚   â”œâ”€â”€ ðŸ“„ baseline.md
â”‚   â”œâ”€â”€ ðŸ“„ baseline-reads.js
â”‚   â””â”€â”€ ðŸ“„ issues-test.js
â”œâ”€â”€ ðŸ“„ .dockerignore
â”œâ”€â”€ ðŸ“„ .env
â”œâ”€â”€ ðŸ“„ .env.prod
â”œâ”€â”€ ðŸ“„ .gitignore
â”œâ”€â”€ ðŸ“„ BugTracker.sln
â”œâ”€â”€ ðŸ“„ docker-compose.prod.yml
â”œâ”€â”€ ðŸ“„ docker-compose.yml
â”œâ”€â”€ ðŸ“„ Dockerfile
â””â”€â”€ ðŸ“„ issues-test.js
```

## Architecture and technical diagrams

The diagrams below are intended to complement the written documentation. They are reserved for the visual documentation of the implemented system. Add the exported images under `docs/diagrams/` and keep the filenames below so that the references remain stable.

### 1. Global architecture â€” Clean Architecture

```mermaid
flowchart TB
subgraph Presentation
API[BugTracker.API<br/>Controllers Â· Middleware Â· Auth]
end

    subgraph Application
        APP[BugTracker.Application<br/>Services Â· DTOs Â· Validators Â· Interfaces]
    end

    subgraph Domain
        DOM[BugTracker.Domain<br/>Entities Â· Enums]
    end

    subgraph Infrastructure
        INF[BugTracker.Infrastructure<br/>EF Core Â· Redis Â· S3/MinIO Â· Repositories]
    end

    API --> APP
    APP --> DOM
    INF --> APP
    INF --> DOM
    API --> INF
```
The diagram illustrates the four main application projects,
their responsibilities, and the dependency direction.
Unit and integration test projects are kept separate
from the runtime application layers.

### 2. System context â€” local environment vs. production

```mermaid
flowchart LR
    Client[Client / Swagger / Frontend]

    subgraph Runtime
        API[API .NET 8]
        SQL[(SQL Server / Azure SQL)]
        REDIS[(Redis)]
        FILES[MinIO local<br/>ou Backblaze B2 prod]
    end

    Client -->|HTTPS + JWT| API
    API --> SQL
    API --> REDIS
    API --> FILES
```

Show the API and its external dependencies in both environments:

- **Local:** API, SQL Server, Redis, and MinIO, with the relevant Docker Compose/network boundaries.
- **Production:** API hosted on Back4app, Azure SQL Database, Redis, and Backblaze B2 through its S3-compatible API.

Make clear that MinIO and Backblaze B2 are alternative storage providers selected through environment-specific configuration.

### 3. HTTP request pipeline â€” middleware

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
CTRL --> S[Services]
S --> UoW[Unit of Work / Repositories]
```
Represent the HTTP request path through the ASP.NET Core pipeline, including the configured security headers and global exception middleware, routing, rate limiting, authentication, authorization, controller execution, and the response path. Verify the exact middleware registration order in `Program.cs` before finalizing the diagram; the diagram must reflect the code rather than an assumed default order.

### 4. Business domain â€” simplified view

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
User ||--o{ AuditLog : performs

    User {
        guid Id
        string Email
        string Role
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
Show the main domain entities and relationships: `User`, `Project`, `ProjectMember`, `Sprint`, `Epic`, `Issue`, `Comment`, `Attachment`, `ActivityLog`, and `RefreshToken`. Keep the diagram readable by focusing on the principal relationships rather than reproducing every database column.

### 5. Authentication â€” JWT and refresh-token lifecycle

```mermaid
sequenceDiagram
participant C as Client
participant API as API
participant DB as SQL Server

    C->>API: POST /api/Auth/login
    API->>DB: VÃ©rifier user + password
    API-->>C: AccessToken + RefreshToken
    C->>API: Request + Bearer AccessToken
    API->>API: Valider JWT + policies
    API-->>C: 200 / 401 / 403
```
Show login, credential verification, access-token issuance, the client's Bearer-token request, JWT validation for protected endpoints, and the refresh-token flow. Include logout/revocation only according to the behavior implemented by the API.

### 6. CI pipeline â€” GitHub Actions
```mermaid
flowchart LR
Push[Push / PR] --> Build[Build]
Build --> Unit[Unit Tests]
Unit --> Int[Integration Tests]
Int --> Docker[Docker Build]
Docker --> GHCR[Push image GHCR]
GHCR --> Deploy[Deploy manuel<br/>Back4app]
```
Show the workflow from a Git push through restore/build, unit and integration tests, Docker image build, and publication to GitHub Container Registry (GHCR). Distinguish this automated CI pipeline from the currently manual redeployment step on Back4app; do not label the current process as fully automated CD.


### 7. Attachment upload â€” consistency between database and object storage

```mermaid
sequenceDiagram
participant C as Client
participant API as API
participant DB as SQL
participant S3 as MinIO / B2

    C->>API: POST attachment
    API->>S3: Upload fichier
    alt Upload OK
        API->>DB: Insert mÃ©tadonnÃ©es
        alt DB OK
            API-->>C: 201 Created
        else DB KO
            API->>S3: Compensation delete
            API-->>C: 500
        end
    else Upload KO
        API-->>C: Erreur stockage
    end
```
Show the upload flow across the API, application attachment service, file validation, SQL Server metadata, and S3-compatible object storage. Make the distinction between the attachment metadata stored in SQL Server and the binary object stored in MinIO locally or Backblaze B2 in production. If the diagram describes failure handling or compensation, ensure it matches the actual implementation.

When the diagrams are ready, replace each placeholder comment with an image reference, for example:

```markdown
![Clean Architecture](docs/diagrams/01-clean-architecture.png)
```

---

## DTOs and data flow

DTOs (Data Transfer Objects) define the data exchanged through the API.
They keep HTTP request/response contracts separate from EF Core entities
and prevent persistence models from becoming the public API contract.

The application uses request and response DTOs for the main modules:

- **Authentication and users:** registration, login, token, and user
  data contracts.
- **Projects:** create/update requests, project responses, and project
  filtering.
- **Members:** membership and project-role operations.
- **Sprints and epics:** create/update requests and response
  representations.
- **Issues:** creation, update, assignment, status/priority changes,
  filtering, and issue responses.
- **Comments:** comment creation, update, and response data.
- **Attachments:** attachment metadata and upload/download-related
  responses.
- **Activity logs:** read-only activity representations.

Filter DTOs carry query parameters such as pagination and filtering
criteria. For example, `ProjectFilterDto` provides project-list
filtering and pagination parameters.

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

This keeps API contracts explicit and allows the application to evolve
without exposing its database entities directly.

---

## Authentication and authorization

Authentication answers **who is making the request**. Authorization
determines **what that authenticated user is allowed to do**.

### JWT authentication

Protected endpoints use the JWT bearer authentication scheme. After a
successful login, the client sends the access token in the HTTP header:

```http
Authorization: Bearer <access-token>
```

Refresh-token operations support renewing access without asking the user
to enter credentials for every token expiration. Token lifecycle and
revocation are handled by the backend.

### Two authorization levels

BugTracker distinguishes:

1.  **System-level roles**, which apply across the platform.
2.  **Project-level roles**, which apply only within a specific project.

Authorization is not based only on the presence of `[Authorize]`. The
application also checks resource access, project membership, ownership,
and the permissions associated with the operation.

Examples of authorization policies/handlers include:

- `CanViewProject`
- `CanManageProject`
- `CanViewUser`

A platform administrator can have broader access, while a regular user
must satisfy the applicable project-level rules. The project membership
model prevents a user from accessing another project's resources merely
by knowing an identifier.

---

## Request validation

Request validation is handled through dedicated validator classes in the Application layer. This keeps input constraints close to the application use cases and avoids relying exclusively on the client to send valid data.

The current project tree contains validators for:

- **Comments:** `CreateCommentValidator` and `UpdateCommentValidator`.
- **Issues:** `CreateIssueValidator` and `UpdateIssueValidator`.
- **Sprints:** `CreateSprintValidator` and `UpdateSprintValidator`.

The corresponding validator test classes are organized in `BugTracker.IntegrationTests/Validators/`. The project tree currently shows no validator files under the `Projects` validator folder, so this README does not claim that project validators have already been implemented.

Validation complements, but does not replace, business-rule checks and authorization. A structurally valid request can still be rejected when it violates a business rule or when the authenticated user is not allowed to perform the operation.

---

## Rate limiting

The API includes ASP.NET Core rate limiting to control request frequency and reduce the impact of excessive traffic on application endpoints and supporting services.

The configuration is centralized in `BugTracker.API/Extensions/RateLimitingExtensions.cs`. The API also applies endpoint-specific rate-limiting policies where configured, including the attachment-upload route. Requests that exceed an applicable limit are rejected with HTTP `429 Too Many Requests`.

The current global policy is configured for **100 requests per minute per client IP**, with a `Retry-After`-style response detail (`retryAfterSeconds`) indicating when a retry can be attempted. Uploads have a separate policy so that resource-intensive file operations can be controlled independently of ordinary API requests. The effective limits should always be checked against the current configuration before being changed or documented as deployment guarantees.

Rate limiting is an additional protection layer. It does not replace authentication, authorization, input validation, file validation, or infrastructure-level traffic controls.

---

## Technology stack

---

Category Technology Purpose

---

Language C# Main development
language

Framework ASP.NET Core 8 REST API

ORM Entity Framework Core 8 Data access and
persistence

Database SQL Server Relational data store

Authentication JWT Bearer API authentication

Authorization ASP.NET Core policies Role-, membership-, and
and handlers resource-based access

Validation Application validators Validate incoming DTOs
before use-case execution

Rate limiting ASP.NET Core Control request rates
through configured policies

Mapping ManualMapper DTO/entity
transformations

Cache Redis Distributed cache

Local object storage MinIO S3-compatible local
file storage

Production object Backblaze B2 S3-compatible file
storage storage

Containers Docker, Docker Compose Local environment and
API image

CI GitHub Actions Build and test
automation

Container registry GitHub Container Docker image publishing
Registry

Hosting Back4app Production API hosting

Database hosting Azure SQL Database Production relational
database

Performance testing Grafana k6 Load and response-time
testing

API exploration Postman, Manual API testing and
Swagger/OpenAPI development
documentation

Logging/diagnostics Serilog, ASP.NET Core Application logs and
health checks service health

---

---

## Infrastructure and storage

### Local environment

The local environment uses Docker to run the API and its supporting
services. Redis provides the cache, while MinIO provides an
S3-compatible object-storage service for local development.

SQL Server is used as the relational database. The local connection
configuration depends on the developer's SQL Server instance and the
Docker networking setup.

A local Compose environment is used to bring up the required containers
and connect them through the Docker network.

### Production environment

The deployed API uses managed/external services:

Component Production service

---

API hosting Back4app
Relational database Azure SQL Database
Cache Redis
Object storage Backblaze B2

### Switching between MinIO and Backblaze B2

The application uses an S3-compatible storage integration. The storage
implementation is configured through settings rather than hard-coding a
provider into the attachment workflow.

- **Development:** the S3-compatible endpoint points to MinIO.
- **Production:** the endpoint, region, bucket, and credentials point
  to Backblaze B2.

This means the application can keep the same high-level upload/download
logic while changing the storage provider through environment-specific
configuration.

Attachment metadata (such as the original filename, MIME type, size, and
storage key) is stored in SQL Server. The actual file bytes are stored
in the object-storage bucket. Pre-signed URLs allow a client to download
an object for a limited period without exposing permanent storage
credentials.

**Storage note:** the production Backblaze B2 bucket is configured to
retain versions. In a versioned bucket, an object deletion can create a
delete marker while older versions remain available in the bucket's
version history. A successful API delete response should therefore not
be interpreted as proof that every historical object version has been
permanently erased.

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

Make sure SQL Server is running and that the API's local connection
string points to the correct SQL Server instance. Configure Redis and
MinIO using the local endpoints and credentials defined for your
environment.

Apply EF Core migrations using the project's configured startup and
migrations projects:

```bash
dotnet ef database update --project BugTracker.Infrastructure --startup-project BugTracker.API
```

If the solution uses a different migrations/startup arrangement in your
checked-out branch, use the corresponding project paths.

### Run the API

```bash
dotnet run --project BugTracker.API
```

The API's local address is printed by ASP.NET Core at startup. Use the
configured local Swagger UI to inspect the endpoints and request
schemas.

### Run tests

```bash
dotnet test
```

Do not use production credentials in local settings. Keep local secrets
outside source control.

---

## Configuration

The application is configured per environment. Production credentials
and connection strings must be supplied through the hosting platform's
environment-variable configuration and must never be committed to Git.

The deployment uses environment variables for the database, JWT, Redis,
and S3-compatible storage settings. The relevant setting names include:

---

Setting Purpose

---

`ASPNETCORE_ENVIRONMENT` ASP.NET Core environment

`DB_CONNECTION` SQL Server/Azure SQL connection

`JWT_SECRET` JWT signing secret

`REDIS_CONNECTION` Redis connection

`S3_SERVICEURL` S3-compatible service endpoint

`S3_PUBLICSERVICEURL` Public/base URL used for generated
storage links

`S3_ACCESSKEY` Storage access key

`S3_SECRETKEY` Storage secret key

`S3_BUCKETNAME` Object-storage bucket

`S3_REGION` S3-compatible region

---

The exact required values depend on the environment. For local
development, use local SQL Server, Redis, and MinIO settings. For
production, use the Azure SQL, Redis, and Backblaze B2 values configured
in the hosting environment.

Never publish `.env` files, connection strings, JWT signing secrets,
storage keys, access tokens, or complete pre-signed URLs.

---

## API usage

There is currently no frontend. The API can be tested with Postman or
another HTTP client.

The production API base URL is:

```text
https://bugratracker2-tdf3q7m1.back4.app
```

### Suggested first-time testing flow

A new tester can create their own regular account and use it to explore
the API. Public registration does not create an administrator account.

1.  Register a user.
2.  Log in and obtain an access token.
3.  Send the token as a Bearer token for protected endpoints.
4.  Create a project.
5.  Use the project and issue endpoints allowed by the user's
    permissions.
6.  Test comments and attachment workflows within the resources the user
    can access.

### Register

```http
POST /api/Users
Content-Type: application/json
```

Use the request body defined by the registration endpoint's API
contract.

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

The authenticated user must also satisfy the project's authorization
rules.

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

The endpoint list and request schemas should be taken from the API
controllers and the development OpenAPI/Swagger document. Swagger is not
currently enabled in production, so production testing can be performed
with Postman using the routes and DTO contracts.

---

## Testing strategy

Testing is part of the development workflow, not only a final manual
check.

### Unit tests

Unit tests focus on application behavior and business logic in
isolation. They help verify service-level rules, expected outcomes, and
error conditions without requiring a full HTTP request.

### Validator tests

Dedicated validator tests are grouped under `BugTracker.IntegrationTests/Validators/` for the currently implemented comment, issue, and sprint validators. They verify the validation rules independently from the broader endpoint workflows.

### Integration tests

Integration tests exercise the ASP.NET Core application through HTTP
using `WebApplicationFactory` and a test client. They validate
interactions across more than one layer, including routing, middleware,
authentication, authorization, controllers, application services,
persistence, and external dependencies configured for the test
environment.

The integration-test environment uses real supporting services where
required, including SQL Server, Redis, and MinIO, rather than replacing
every infrastructure dependency with an in-memory substitute.

### CI test result

The current GitHub Actions workflow reports **344 passing tests**.

### Manual production verification

After deployment, the API was manually checked through Postman. The
verification covered authentication, protected project access, project
and issue operations, and attachment upload, download, and delete
workflows against the deployed services.

---

## CI and container publishing

The GitHub Actions workflow, **BugTracker CI**, automates the main
validation and image-publishing steps.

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

The workflow runs the test suite and publishes the Docker image to
GitHub Container Registry when the pipeline succeeds.

Docker image:

```text
ghcr.io/jaouadlmchari-hub/bugtracker-api:latest
```

Package page:

[BugTracker API image on GitHub Container
Registry](https://github.com/users/jaouadlmchari-hub/packages/container/package/bugtracker-api)

**Deployment distinction:** image publishing is automated by GitHub
Actions. Redeploying the application on Back4app is currently a manual
step with the hosting plan in use. The project should therefore not be
described as having a fully automated continuous-deployment pipeline.

---

## Production deployment

The API is deployed on Back4app and uses the production services below:

- **Back4app:** hosts the ASP.NET Core API container/application.
- **Azure SQL Database:** stores relational application data.
- **Redis:** provides the cache service.
- **Backblaze B2:** stores uploaded file objects through its
  S3-compatible API.

The application receives its production configuration through
environment variables. Secrets are configured in the hosting environment
and are not stored in the repository.

The deployment was validated by exercising real API workflows after the
services were connected. This helped verify not only that the API
started, but also that it could authenticate users, access the
production database, apply authorization rules, and communicate with the
object-storage service.

---

## Performance testing

Grafana k6 was used to establish a local performance baseline with 1,
10, and 50 virtual users.

The 50-VU baseline produced the following notable result:

Measurement Result

---

Virtual users 50
HTTP request failures 0%
p95 response time 5.93 s
Initial p95 target Below 3 s

All HTTP checks passed in that run, but the p95 response-time target was
not met at 50 virtual users. This result is a **local test baseline**,
not a production benchmark. It identifies an area for further profiling
and optimization rather than proving a production capacity limit.

---

## Health checks

The API exposes health-check endpoints used to inspect application and
dependency status:

---

Endpoint Purpose

---

`/health/live` Liveness check

`/health/ready` Readiness check, including
configured dependencies such as SQL
Server and Redis

`/health` General health endpoint

---

These endpoints help distinguish an application process that is running
from one whose required dependencies are ready.

---

## Screenshots

The following screenshots provide visual evidence of BugTracker's architecture, infrastructure, API functionality, automated testing, and deployment.

### 1. Production Deployment and Infrastructure

**Back4app â€“ API Deployment**

![Back4app Deployment](docs/screenshots/deployment/01-back4app-deployment.png)

**Azure SQL Database**

![Azure SQL Database](docs/screenshots/deployment/02-01-azure-sql-database.png)

![Azure SQL Database Configuration](docs/screenshots/deployment/02-02-azure-sql-database.png)

**Backblaze B2 â€“ Object Storage**

![Backblaze B2](docs/screenshots/deployment/03-backblaze-b2-bucket.png)

**Environment Variables Configuration**

![Environment Variables](docs/screenshots/deployment/04-environment-variables.png)

### 2. CI/CD and Docker

**GitHub Actions â€“ CI Workflow**

![GitHub Actions](docs/screenshots/ci/05-github-actions.png)

**GitHub Container Registry â€“ Published Image**

![GHCR Package](docs/screenshots/ci/06-ghcr-package.png)

**Local Docker Environment**

![Docker Containers](docs/screenshots/docker/07-local-containers.png)

### 3. API Functionality

**Swagger UI â€“ API Documentation**

![Swagger UI](docs/screenshots/api/08-01-swagger-ui.jpeg)

![Swagger UI â€“ Additional Endpoints](docs/screenshots/api/08-02-swagger-ui.jpeg)

![Swagger UI â€“ Additional Endpoints](docs/screenshots/api/08-03-swagger-ui.jpeg)

**Authentication â€“ Login**

![Authentication](docs/screenshots/api/09-authentication.png)

**Projects and Issues**

![Projects and Issues](docs/screenshots/api/10-01-projects-and-issues.png)

![Projects and Issues â€“ Additional Operations](docs/screenshots/api/10-02-projects-and-issues.png)

**Attachment Upload â€“ 201 Created**

![Attachment Upload](docs/screenshots/api/11-attachment-upload.jpeg)

**Attachment Download and Delete**

![Attachment Download â€“ Not Found](docs/screenshots/api/12-01-attachment-download-when-not-found-404.png)

![Attachment Download â€“ Found](docs/screenshots/api/12-02-attachment-download-when-found.png)

![Attachment Delete â€“ Found](docs/screenshots/api/12-03-attachment-delete-when-found.png)

![Attachment Delete â€“ Not Found](docs/screenshots/api/12-04-attachment-delete-not-found.png)

### 4. Testing and Performance

**Integration Tests â€“ Local Environment**

![Local Integration Tests](docs/screenshots/tests/13-01-integration-tests-local.png)

**Integration Tests â€“ Production Environment**

![Production Integration Tests](docs/screenshots/tests/13-02-integration-tests-prod.png)

**k6 â€“ Performance Before MemoryCache**

![k6 Performance Before MemoryCache](docs/screenshots/tests/14-01-k6-performance-before-memory-cache.png)

**k6 â€“ Performance After MemoryCache**

![k6 Performance After MemoryCache](docs/screenshots/tests/14-02-k6-performance-after-memory-cache.png)

_Performance tests were executed locally. Results should be interpreted according to the tested virtual-user scenarios and configured thresholds._

### 5. System Architecture

**BugTracker â€“ System Architecture**

![BugTracker System Architecture](docs/screenshots/architecture/15-system-architecture.jpeg)

### Security Considerations

Before committing screenshots, sensitive information must be hidden, including:

- Passwords and user credentials.
- JWT access tokens and refresh tokens.
- Database connection strings.
- Storage access keys and secret keys.
- Complete pre-signed URLs.

## Current limitations

- There is no frontend application yet; the project currently exposes
  a backend REST API.
- Swagger is used for local development but is not enabled in the
  production environment.
- Production redeployment on Back4app is currently manual; GitHub
  Actions automates build, tests, and GHCR image publishing.
- The 50-VU local k6 run did not meet the initial p95 response-time
  target and requires further performance investigation.
- Backblaze B2 bucket versioning retains historical object versions;
  permanent removal of all historical versions is a separate
  storage-management operation.

---

## Project links

- **Repository:** [BugTracker](https://github.com/jaouadlmchari-hub/BugraTracker)
- **Container image:** [GHCR – BugTracker API](https://github.com/users/jaouadlmchari-hub/packages/container/package/bugtracker-api)
- **Production API:** `https://bugratracker2-tdf3q7m1.back4.app`

> **Note:** The Back4app deployment URL may change when the application is redeployed. If the URL is no longer accessible, check the latest deployment configuration on Back4app for the current API endpoint.

---

_BugTracker is an evolving backend project. This README documents the
current implementation and deployment; it should be updated when new
modules, endpoints, infrastructure components, or deployment steps are
added._

