# Project Structure

This document provides a detailed overview of the BugTracker solution structure, including the main folders and files in each project.

The solution follows Clean Architecture and is organized into four main application projects, supported by dedicated unit, integration, and performance test projects.

## Solution Tree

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

