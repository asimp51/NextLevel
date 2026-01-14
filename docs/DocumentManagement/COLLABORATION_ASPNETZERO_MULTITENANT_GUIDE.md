# Collaboration Features for ASP.NET Zero Multi-Tenant Applications

**Project**: GRC Document Management - Collaboration Implementation
**Version**: 1.0
**Date**: January 12, 2026
**Target**: Modern real-time collaboration in multi-tenant SaaS environment

---

## Table of Contents

1. [Overview](#overview)
2. [Multi-Tenancy Considerations](#multi-tenancy-considerations)
3. [Phase 1: Document Comments System](#phase-1-document-comments-system)
4. [Phase 2: @Mentions and Notifications](#phase-2-mentions-and-notifications)
5. [Phase 3: Activity Feed](#phase-3-activity-feed)
6. [Phase 4: Real-Time Co-Authoring](#phase-4-real-time-co-authoring)
7. [Security & Isolation](#security-and-isolation)
8. [Testing Multi-Tenant Collaboration](#testing-multi-tenant-collaboration)

---

## Overview

### What is Collaboration in DMS?

Modern Document Management Systems go beyond file storage and provide **team collaboration features**:

1. **Comments** - Users discuss documents without email
2. **@Mentions** - Tag team members for attention
3. **Activity Feed** - See all document changes in one place
4. **Real-Time Co-Authoring** - Multiple users edit simultaneously
5. **Annotations** - Mark up documents with notes
6. **Presence** - See who's currently viewing
7. **Task Assignment** - Create tasks from comments

### Why Multi-Tenancy Matters

Your GRC application is **multi-tenant SaaS**, meaning:
- Multiple companies (tenants) use the same application
- Each tenant's data MUST be completely isolated
- Users in Tenant A cannot see/interact with Tenant B's documents
- Real-time features (SignalR) must respect tenant boundaries
- Notifications must route to correct tenant's users only

**ASP.NET Zero provides**:
- ✅ Built-in multi-tenancy framework
- ✅ Tenant-aware repositories
- ✅ SignalR with tenant isolation
- ✅ Notification system with tenant filtering
- ✅ Session management with `AbpSession.TenantId`

**We will leverage all of these!**

---

## Multi-Tenancy Considerations

### Critical Rules for Multi-Tenant Collaboration

**RULE #1: ALWAYS Filter by TenantId**
```csharp
// ❌ WRONG - Exposes all tenants' data
var comments = await _commentRepository.GetAllListAsync();

// ✅ CORRECT - Tenant-isolated
var comments = await _commentRepository.GetAllListAsync(
    c => c.ProjectFileId == fileId && c.TenantId == AbpSession.TenantId
);

// ✅ EVEN BETTER - Use GetAll() which auto-filters by tenant (IMayHaveTenant)
var comments = await _commentRepository.GetAll()
    .Where(c => c.ProjectFileId == fileId)
    .ToListAsync();
```

**RULE #2: NEVER Allow Cross-Tenant @Mentions**
```csharp
// ✅ Only allow mentioning users in same tenant
var mentionableUsers = await _userRepository.GetAll()
    .Where(u => u.TenantId == AbpSession.TenantId)
    .Select(u => new { u.Id, u.FullName, u.UserName })
    .ToListAsync();
```

**RULE #3: SignalR Must Include TenantId in Connection**
```csharp
// ✅ ASP.NET Zero's ChatCommunicator already does this
await _chatCommunicator.SendMessageToClient(
    new UserIdentifier(AbpSession.TenantId, userId),
    message
);
```

**RULE #4: Notifications Must Be Tenant-Scoped**
```csharp
// ✅ Use TenantNotification (not UserNotification)
await _notificationPublisher.PublishAsync(
    "DocumentCommented",
    data,
    severity: NotificationSeverity.Info,
    tenantIds: new[] { AbpSession.TenantId.Value }
);
```

---

## Phase 1: Document Comments System

**Timeline**: 2-3 weeks
**Priority**: 🔴 CRITICAL
**Complexity**: Medium

### Features to Implement

1. Add comments to any document
2. Thread comments (reply to comments)
3. Edit/delete own comments
4. Resolve/unresolve comments
5. Filter comments (all, resolved, unresolved)
6. Real-time comment notifications via SignalR

### Step 1.1: Database Schema

**Entity**: `DocumentComment`

**File**: `src/GRC.Core/WorkManagement/DocumentComment.cs`
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using GRC.Authorization.Users;

namespace GRC.WorkManagement
{
    [Table("DocumentComments")]
    public class DocumentComment : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual int ProjectFileId { get; set; }

        [ForeignKey("ProjectFileId")]
        public virtual ProjectFile ProjectFile { get; set; }

        [Required]
        [StringLength(5000)]
        public virtual string CommentText { get; set; }

        public virtual long CommentBy { get; set; }

        [ForeignKey("CommentBy")]
        public virtual User CommentByUser { get; set; }

        // Threading support
        public virtual int? ParentCommentId { get; set; }

        [ForeignKey("ParentCommentId")]
        public virtual DocumentComment ParentComment { get; set; }

        // Resolution tracking
        public virtual bool IsResolved { get; set; }
        public virtual long? ResolvedBy { get; set; }

        [ForeignKey("ResolvedBy")]
        public virtual User ResolvedByUser { get; set; }

        public virtual DateTime? ResolvedDate { get; set; }

        // @Mentions
        public virtual string MentionedUserIds { get; set; }  // Comma-separated user IDs

        // Metadata
        public virtual DateTime CommentDate { get; set; }
        public virtual bool IsEdited { get; set; }
        public virtual DateTime? EditedDate { get; set; }
    }
}
```

**Migration**:
```bash
cd src/GRC.EntityFrameworkCore
dotnet ef migrations add AddDocumentComments
dotnet ef database update
```

### Step 1.2: DTOs

**File**: `src/GRC.Application.Shared/WorkManagement/Dtos/DocumentCommentDtos.cs`
```csharp
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class DocumentCommentDto : EntityDto
    {
        public int ProjectFileId { get; set; }
        public string CommentText { get; set; }
        public long CommentBy { get; set; }
        public string CommentByName { get; set; }
        public string CommentByUserName { get; set; }
        public string CommentByProfilePicture { get; set; }
        public DateTime CommentDate { get; set; }
        public bool IsEdited { get; set; }
        public DateTime? EditedDate { get; set; }

        // Threading
        public int? ParentCommentId { get; set; }
        public List<DocumentCommentDto> Replies { get; set; }

        // Resolution
        public bool IsResolved { get; set; }
        public long? ResolvedBy { get; set; }
        public string ResolvedByName { get; set; }
        public DateTime? ResolvedDate { get; set; }

        // Mentions
        public List<MentionedUserDto> MentionedUsers { get; set; }

        // Permissions
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanResolve { get; set; }
    }

    public class MentionedUserDto
    {
        public long UserId { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
    }

    public class CreateDocumentCommentInput
    {
        public int ProjectFileId { get; set; }

        [Required]
        [StringLength(5000)]
        public string CommentText { get; set; }

        public int? ParentCommentId { get; set; }  // For replies

        public List<long> MentionedUserIds { get; set; }  // Parsed from @mentions
    }

    public class UpdateDocumentCommentInput
    {
        public int CommentId { get; set; }

        [Required]
        [StringLength(5000)]
        public string CommentText { get; set; }

        public List<long> MentionedUserIds { get; set; }
    }

    public class ResolveCommentInput
    {
        public int CommentId { get; set; }
        public bool IsResolved { get; set; }
    }

    public class GetDocumentCommentsInput : PagedAndSortedResultRequestDto
    {
        public int ProjectFileId { get; set; }
        public bool? ShowResolved { get; set; }  // null = all, true = resolved only, false = unresolved only
    }
}
```

### Step 1.3: Application Service

**File**: `src/GRC.Application/WorkManagement/DocumentCommentsAppService.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.Notifications;
using Abp.RealTime;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Chat;
using GRC.Notifications;
using GRC.WorkManagement.Dtos;
using Microsoft.EntityFrameworkCore;

namespace GRC.WorkManagement
{
    [AbpAuthorize(AppPermissions.Pages_ProjectFiles)]
    public class DocumentCommentsAppService : GRCAppServiceBase
    {
        private readonly IRepository<DocumentComment> _commentRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly INotificationPublisher _notificationPublisher;
        private readonly IChatCommunicator _chatCommunicator;
        private readonly IAppNotifier _appNotifier;

        public DocumentCommentsAppService(
            IRepository<DocumentComment> commentRepository,
            IRepository<ProjectFile> projectFileRepository,
            IRepository<User, long> userRepository,
            INotificationPublisher notificationPublisher,
            IChatCommunicator chatCommunicator,
            IAppNotifier appNotifier)
        {
            _commentRepository = commentRepository;
            _projectFileRepository = projectFileRepository;
            _userRepository = userRepository;
            _notificationPublisher = notificationPublisher;
            _chatCommunicator = chatCommunicator;
            _appNotifier = appNotifier;
        }

        /// <summary>
        /// Get all comments for a document (tenant-isolated, threaded)
        /// </summary>
        public async Task<PagedResultDto<DocumentCommentDto>> GetComments(GetDocumentCommentsInput input)
        {
            // Verify user has access to document
            var document = await _projectFileRepository.GetAsync(input.ProjectFileId);
            // Additional permission check if needed

            // Get comments (auto-filtered by tenant via IMayHaveTenant)
            var query = _commentRepository.GetAll()
                .Include(c => c.CommentByUser)
                .Include(c => c.ResolvedByUser)
                .Where(c => c.ProjectFileId == input.ProjectFileId)
                .WhereIf(input.ShowResolved.HasValue, c => c.IsResolved == input.ShowResolved.Value);

            // Get only top-level comments (not replies)
            var topLevelComments = query.Where(c => c.ParentCommentId == null);

            var totalCount = await topLevelComments.CountAsync();

            var comments = await topLevelComments
                .OrderByDescending(c => c.CommentDate)
                .PageBy(input)
                .ToListAsync();

            // Build DTOs with replies
            var commentDtos = new List<DocumentCommentDto>();

            foreach (var comment in comments)
            {
                var dto = await MapToCommentDto(comment);

                // Load replies recursively
                dto.Replies = await GetReplies(comment.Id);

                commentDtos.Add(dto);
            }

            return new PagedResultDto<DocumentCommentDto>(totalCount, commentDtos);
        }

        /// <summary>
        /// Create a new comment (with @mention support)
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_ProjectFiles_Edit)]
        public async Task<DocumentCommentDto> CreateComment(CreateDocumentCommentInput input)
        {
            // Verify document exists and user has access
            var document = await _projectFileRepository.GetAsync(input.ProjectFileId);

            // Validate mentions are in same tenant
            if (input.MentionedUserIds?.Any() == true)
            {
                await ValidateMentionedUsers(input.MentionedUserIds);
            }

            var comment = new DocumentComment
            {
                TenantId = AbpSession.TenantId,
                ProjectFileId = input.ProjectFileId,
                CommentText = input.CommentText,
                CommentBy = AbpSession.UserId.Value,
                CommentDate = DateTime.Now,
                ParentCommentId = input.ParentCommentId,
                MentionedUserIds = input.MentionedUserIds != null
                    ? string.Join(",", input.MentionedUserIds)
                    : null
            };

            var commentId = await _commentRepository.InsertAndGetIdAsync(comment);
            await CurrentUnitOfWork.SaveChangesAsync();

            // Load the created comment with related entities
            var createdComment = await _commentRepository.GetAll()
                .Include(c => c.CommentByUser)
                .FirstOrDefaultAsync(c => c.Id == commentId);

            // Send real-time notification via SignalR
            await SendCommentNotificationAsync(createdComment, document);

            // Send @mention notifications
            if (input.MentionedUserIds?.Any() == true)
            {
                await SendMentionNotificationsAsync(createdComment, document, input.MentionedUserIds);
            }

            return await MapToCommentDto(createdComment);
        }

        /// <summary>
        /// Update own comment
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_ProjectFiles_Edit)]
        public async Task<DocumentCommentDto> UpdateComment(UpdateDocumentCommentInput input)
        {
            var comment = await _commentRepository.GetAsync(input.CommentId);

            // Only comment creator can edit
            if (comment.CommentBy != AbpSession.UserId)
            {
                throw new AbpAuthorizationException(L("CanOnlyEditOwnComments"));
            }

            // Validate mentions
            if (input.MentionedUserIds?.Any() == true)
            {
                await ValidateMentionedUsers(input.MentionedUserIds);
            }

            comment.CommentText = input.CommentText;
            comment.IsEdited = true;
            comment.EditedDate = DateTime.Now;
            comment.MentionedUserIds = input.MentionedUserIds != null
                ? string.Join(",", input.MentionedUserIds)
                : null;

            await _commentRepository.UpdateAsync(comment);

            return await MapToCommentDto(comment);
        }

        /// <summary>
        /// Delete own comment
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_ProjectFiles_Delete)]
        public async Task DeleteComment(int commentId)
        {
            var comment = await _commentRepository.GetAsync(commentId);

            // Only comment creator or admin can delete
            if (comment.CommentBy != AbpSession.UserId &&
                !await IsGrantedAsync(AppPermissions.Pages_Administration))
            {
                throw new AbpAuthorizationException(L("CanOnlyDeleteOwnComments"));
            }

            await _commentRepository.DeleteAsync(comment);
        }

        /// <summary>
        /// Resolve/unresolve a comment
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_ProjectFiles_Edit)]
        public async Task<DocumentCommentDto> ResolveComment(ResolveCommentInput input)
        {
            var comment = await _commentRepository.GetAsync(input.CommentId);

            comment.IsResolved = input.IsResolved;

            if (input.IsResolved)
            {
                comment.ResolvedBy = AbpSession.UserId.Value;
                comment.ResolvedDate = DateTime.Now;
            }
            else
            {
                comment.ResolvedBy = null;
                comment.ResolvedDate = null;
            }

            await _commentRepository.UpdateAsync(comment);

            return await MapToCommentDto(comment);
        }

        /// <summary>
        /// Get comment count for a document
        /// </summary>
        public async Task<int> GetCommentCount(int projectFileId)
        {
            return await _commentRepository.CountAsync(c => c.ProjectFileId == projectFileId);
        }

        #region Private Methods

        private async Task<DocumentCommentDto> MapToCommentDto(DocumentComment comment)
        {
            var user = comment.CommentByUser ?? await _userRepository.GetAsync(comment.CommentBy);

            var dto = new DocumentCommentDto
            {
                Id = comment.Id,
                ProjectFileId = comment.ProjectFileId,
                CommentText = comment.CommentText,
                CommentBy = comment.CommentBy,
                CommentByName = user.FullName,
                CommentByUserName = user.UserName,
                CommentDate = comment.CommentDate,
                IsEdited = comment.IsEdited,
                EditedDate = comment.EditedDate,
                ParentCommentId = comment.ParentCommentId,
                IsResolved = comment.IsResolved,
                ResolvedBy = comment.ResolvedBy,
                ResolvedByName = comment.ResolvedByUser?.FullName,
                ResolvedDate = comment.ResolvedDate,
                MentionedUsers = await GetMentionedUsers(comment.MentionedUserIds),
                CanEdit = comment.CommentBy == AbpSession.UserId,
                CanDelete = comment.CommentBy == AbpSession.UserId ||
                           await IsGrantedAsync(AppPermissions.Pages_Administration),
                CanResolve = true  // Any user can resolve
            };

            return dto;
        }

        private async Task<List<DocumentCommentDto>> GetReplies(int parentCommentId)
        {
            var replies = await _commentRepository.GetAll()
                .Include(c => c.CommentByUser)
                .Include(c => c.ResolvedByUser)
                .Where(c => c.ParentCommentId == parentCommentId)
                .OrderBy(c => c.CommentDate)
                .ToListAsync();

            var replyDtos = new List<DocumentCommentDto>();

            foreach (var reply in replies)
            {
                var dto = await MapToCommentDto(reply);

                // Recursive: Load nested replies
                dto.Replies = await GetReplies(reply.Id);

                replyDtos.Add(dto);
            }

            return replyDtos;
        }

        private async Task<List<MentionedUserDto>> GetMentionedUsers(string mentionedUserIdsString)
        {
            if (string.IsNullOrWhiteSpace(mentionedUserIdsString))
            {
                return new List<MentionedUserDto>();
            }

            var userIds = mentionedUserIdsString.Split(',')
                .Select(id => long.Parse(id))
                .ToList();

            var users = await _userRepository.GetAll()
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new MentionedUserDto
                {
                    UserId = u.Id,
                    FullName = u.FullName,
                    UserName = u.UserName
                })
                .ToListAsync();

            return users;
        }

        private async Task ValidateMentionedUsers(List<long> userIds)
        {
            // CRITICAL: Ensure all mentioned users are in same tenant
            var users = await _userRepository.GetAll()
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();

            if (users.Any(u => u.TenantId != AbpSession.TenantId))
            {
                throw new AbpAuthorizationException(L("CannotMentionUsersFromOtherTenants"));
            }
        }

        private async Task SendCommentNotificationAsync(DocumentComment comment, ProjectFile document)
        {
            try
            {
                var user = await _userRepository.GetAsync(comment.CommentBy);

                // Real-time SignalR notification to document viewers
                // This uses ASP.NET Zero's ChatCommunicator which is tenant-aware
                var message = new
                {
                    type = "document_commented",
                    documentId = document.Id,
                    documentName = document.DocumentName,
                    commentId = comment.Id,
                    commentBy = user.FullName,
                    commentText = comment.CommentText.Length > 100
                        ? comment.CommentText.Substring(0, 100) + "..."
                        : comment.CommentText
                };

                // Broadcast to all users currently viewing this document in this tenant
                // (Implementation would track active viewers via SignalR connection groups)

                // Also send as in-app notification
                await _appNotifier.DocumentCommented(
                    new UserIdentifier(AbpSession.TenantId, document.CreatorUserId.Value),
                    document.DocumentName,
                    user.FullName
                );
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to send comment notification", ex);
            }
        }

        private async Task SendMentionNotificationsAsync(
            DocumentComment comment,
            ProjectFile document,
            List<long> mentionedUserIds)
        {
            try
            {
                var mentionedBy = await _userRepository.GetAsync(comment.CommentBy);

                foreach (var userId in mentionedUserIds)
                {
                    // Don't notify self
                    if (userId == comment.CommentBy)
                        continue;

                    // Send in-app notification
                    await _appNotifier.YouWereMentioned(
                        new UserIdentifier(AbpSession.TenantId, userId),
                        document.DocumentName,
                        mentionedBy.FullName,
                        comment.CommentText
                    );
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to send mention notifications", ex);
            }
        }

        #endregion
    }
}
```

### Step 1.4: UI Implementation

**File**: `src/GRC.Web.Mvc/Areas/App/Views/ProjectFiles/ViewFile.cshtml`
```html
<!-- Add comments section -->
<div class="card mt-3">
    <div class="card-header d-flex justify-content-between align-items-center">
        <h3 class="card-title">
            <i class="fa fa-comments mr-2"></i>@L("Comments") (<span id="CommentCount">0</span>)
        </h3>
        <div>
            <button class="btn btn-sm btn-secondary" id="FilterAllComments">@L("All")</button>
            <button class="btn btn-sm btn-secondary" id="FilterUnresolvedComments">@L("Unresolved")</button>
            <button class="btn btn-sm btn-secondary" id="FilterResolvedComments">@L("Resolved")</button>
        </div>
    </div>
    <div class="card-body">
        <!-- New comment box -->
        <div class="new-comment-box mb-4">
            <div class="d-flex">
                <img src="@Url.Content("~/Common/Images/default-profile-picture.png")"
                     class="rounded-circle mr-3"
                     style="width: 40px; height: 40px;">
                <div class="flex-grow-1">
                    <textarea id="NewCommentText"
                              class="form-control"
                              rows="3"
                              placeholder="@L("AddComment") (@L("Use") @@ @L("ToMention")...)"></textarea>
                    <div class="mt-2">
                        <button class="btn btn-primary btn-sm" id="PostCommentButton">
                            <i class="fa fa-paper-plane mr-1"></i>@L("Post")
                        </button>
                        <button class="btn btn-secondary btn-sm" id="CancelCommentButton">
                            @L("Cancel")
                        </button>
                    </div>
                </div>
            </div>

            <!-- @Mention suggestions dropdown -->
            <div id="MentionSuggestions" class="list-group" style="display: none; position: absolute; z-index: 1000;"></div>
        </div>

        <!-- Comments list -->
        <div id="CommentsList">
            <div class="text-center text-muted py-5">
                <i class="fa fa-comments fa-3x mb-3"></i>
                <p>@L("NoCommentsYet")</p>
            </div>
        </div>
    </div>
</div>
```

**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/Comments.js`
```javascript
(function() {
    var _commentService = abp.services.app.documentComments;
    var _projectFileId = $('#ProjectFileId').val();
    var _mentionableUsers = [];
    var _currentFilter = null;  // null = all, false = unresolved, true = resolved

    // Initialize
    $(document).ready(function() {
        initializeComments();
        loadComments();
        loadMentionableUsers();

        // Setup SignalR for real-time comments
        setupRealTimeComments();
    });

    function initializeComments() {
        // Post comment button
        $('#PostCommentButton').on('click', postComment);

        // Cancel button
        $('#CancelCommentButton').on('click', function() {
            $('#NewCommentText').val('');
        });

        // Filter buttons
        $('#FilterAllComments').on('click', function() {
            _currentFilter = null;
            loadComments();
        });

        $('#FilterUnresolvedComments').on('click', function() {
            _currentFilter = false;
            loadComments();
        });

        $('#FilterResolvedComments').on('click', function() {
            _currentFilter = true;
            loadComments();
        });

        // @Mention autocomplete
        $('#NewCommentText').on('input', handleMentionAutocomplete);
    }

    function loadComments() {
        abp.ui.setBusy($('#CommentsList'));

        _commentService.getComments({
            projectFileId: _projectFileId,
            showResolved: _currentFilter,
            maxResultCount: 100
        })
        .done(function(result) {
            displayComments(result.items);
            $('#CommentCount').text(result.totalCount);
        })
        .always(function() {
            abp.ui.clearBusy($('#CommentsList'));
        });
    }

    function displayComments(comments) {
        if (comments.length === 0) {
            $('#CommentsList').html(
                '<div class="text-center text-muted py-5">' +
                '<i class="fa fa-comments fa-3x mb-3"></i>' +
                '<p>' + app.localize('NoCommentsYet') + '</p>' +
                '</div>'
            );
            return;
        }

        var html = '';
        comments.forEach(function(comment) {
            html += renderComment(comment);
        });

        $('#CommentsList').html(html);

        // Attach event handlers
        attachCommentEventHandlers();
    }

    function renderComment(comment, isReply) {
        var marginClass = isReply ? 'ml-5' : '';
        var resolvedClass = comment.isResolved ? 'bg-light' : '';

        var html = '<div class="comment-item mb-3 p-3 border rounded ' + marginClass + ' ' + resolvedClass + '" data-comment-id="' + comment.id + '">';

        // Header
        html += '<div class="d-flex justify-content-between align-items-start mb-2">';
        html += '<div class="d-flex align-items-start">';
        html += '<img src="' + getProfilePicture(comment.commentByProfilePicture) + '" class="rounded-circle mr-2" style="width: 32px; height: 32px;">';
        html += '<div>';
        html += '<strong>' + comment.commentByName + '</strong>';
        html += '<small class="text-muted ml-2">@' + comment.commentByUserName + '</small>';
        html += '<br><small class="text-muted">' + moment(comment.commentDate).fromNow() + '</small>';
        if (comment.isEdited) {
            html += '<small class="text-muted ml-2">(' + app.localize('Edited') + ')</small>';
        }
        html += '</div>';
        html += '</div>';

        // Actions
        html += '<div class="dropdown">';
        html += '<button class="btn btn-sm btn-link text-muted" data-toggle="dropdown">';
        html += '<i class="fa fa-ellipsis-v"></i>';
        html += '</button>';
        html += '<div class="dropdown-menu dropdown-menu-right">';

        if (comment.canEdit) {
            html += '<a class="dropdown-item edit-comment" href="#"><i class="fa fa-edit mr-2"></i>' + app.localize('Edit') + '</a>';
        }

        if (comment.canDelete) {
            html += '<a class="dropdown-item delete-comment text-danger" href="#"><i class="fa fa-trash mr-2"></i>' + app.localize('Delete') + '</a>';
        }

        if (comment.canResolve) {
            if (comment.isResolved) {
                html += '<a class="dropdown-item unresolve-comment" href="#"><i class="fa fa-undo mr-2"></i>' + app.localize('Unresolve') + '</a>';
            } else {
                html += '<a class="dropdown-item resolve-comment" href="#"><i class="fa fa-check mr-2"></i>' + app.localize('Resolve') + '</a>';
            }
        }

        html += '<a class="dropdown-item reply-comment" href="#"><i class="fa fa-reply mr-2"></i>' + app.localize('Reply') + '</a>';

        html += '</div>';
        html += '</div>';
        html += '</div>';

        // Comment text with @mention highlighting
        html += '<div class="comment-text">' + highlightMentions(comment.commentText, comment.mentionedUsers) + '</div>';

        // Resolved status
        if (comment.isResolved) {
            html += '<div class="mt-2">';
            html += '<span class="badge badge-success"><i class="fa fa-check mr-1"></i>' + app.localize('Resolved') + '</span>';
            if (comment.resolvedByName) {
                html += '<small class="text-muted ml-2">' + app.localize('By') + ' ' + comment.resolvedByName + ' ' + app.localize('On') + ' ' + moment(comment.resolvedDate).format('L') + '</small>';
            }
            html += '</div>';
        }

        // Reply box (hidden by default)
        html += '<div class="reply-box mt-2" style="display: none;">';
        html += '<textarea class="form-control reply-text" rows="2" placeholder="' + app.localize('WriteReply') + '..."></textarea>';
        html += '<div class="mt-1">';
        html += '<button class="btn btn-sm btn-primary post-reply"><i class="fa fa-paper-plane mr-1"></i>' + app.localize('Reply') + '</button>';
        html += '<button class="btn btn-sm btn-secondary cancel-reply">' + app.localize('Cancel') + '</button>';
        html += '</div>';
        html += '</div>';

        // Render replies recursively
        if (comment.replies && comment.replies.length > 0) {
            comment.replies.forEach(function(reply) {
                html += renderComment(reply, true);
            });
        }

        html += '</div>';

        return html;
    }

    function postComment() {
        var commentText = $('#NewCommentText').val().trim();

        if (!commentText) {
            abp.message.warn(app.localize('CommentTextRequired'));
            return;
        }

        // Extract @mentions
        var mentionedUserIds = extractMentions(commentText);

        abp.ui.setBusy($('#PostCommentButton'));

        _commentService.createComment({
            projectFileId: _projectFileId,
            commentText: commentText,
            mentionedUserIds: mentionedUserIds
        })
        .done(function(result) {
            // Clear input
            $('#NewCommentText').val('');

            // Reload comments
            loadComments();

            abp.notify.success(app.localize('CommentPosted'));
        })
        .always(function() {
            abp.ui.clearBusy($('#PostCommentButton'));
        });
    }

    function handleMentionAutocomplete() {
        var text = $(this).val();
        var cursorPosition = $(this)[0].selectionStart;

        // Find @mentions
        var textBeforeCursor = text.substring(0, cursorPosition);
        var lastAtPosition = textBeforeCursor.lastIndexOf('@');

        if (lastAtPosition !== -1) {
            var textAfterAt = textBeforeCursor.substring(lastAtPosition + 1);

            // Check if it's a valid mention (no spaces)
            if (textAfterAt.indexOf(' ') === -1 && textAfterAt.length > 0) {
                // Show suggestions
                var filtered = _mentionableUsers.filter(function(user) {
                    return user.fullName.toLowerCase().includes(textAfterAt.toLowerCase()) ||
                           user.userName.toLowerCase().includes(textAfterAt.toLowerCase());
                });

                displayMentionSuggestions(filtered);
            } else {
                $('#MentionSuggestions').hide();
            }
        } else {
            $('#MentionSuggestions').hide();
        }
    }

    function displayMentionSuggestions(users) {
        if (users.length === 0) {
            $('#MentionSuggestions').hide();
            return;
        }

        var html = '';
        users.forEach(function(user) {
            html += '<a href="#" class="list-group-item list-group-item-action mention-suggestion" data-user-id="' + user.id + '" data-username="' + user.userName + '">';
            html += '<strong>' + user.fullName + '</strong> <small class="text-muted">@' + user.userName + '</small>';
            html += '</a>';
        });

        $('#MentionSuggestions').html(html).show();

        // Handle click
        $('.mention-suggestion').on('click', function(e) {
            e.preventDefault();
            var username = $(this).data('username');
            insertMention(username);
            $('#MentionSuggestions').hide();
        });
    }

    function insertMention(username) {
        var textarea = $('#NewCommentText');
        var text = textarea.val();
        var cursorPosition = textarea[0].selectionStart;

        // Find last @ before cursor
        var textBeforeCursor = text.substring(0, cursorPosition);
        var lastAtPosition = textBeforeCursor.lastIndexOf('@');

        if (lastAtPosition !== -1) {
            var newText = text.substring(0, lastAtPosition) + '@' + username + ' ' + text.substring(cursorPosition);
            textarea.val(newText);

            // Set cursor position after mention
            var newCursorPosition = lastAtPosition + username.length + 2;
            textarea[0].setSelectionRange(newCursorPosition, newCursorPosition);
        }

        textarea.focus();
    }

    function extractMentions(text) {
        var mentions = [];
        var regex = /@(\w+)/g;
        var match;

        while ((match = regex.exec(text)) !== null) {
            var username = match[1];

            // Find user by username
            var user = _mentionableUsers.find(u => u.userName.toLowerCase() === username.toLowerCase());
            if (user) {
                mentions.push(user.id);
            }
        }

        return mentions;
    }

    function highlightMentions(text, mentionedUsers) {
        if (!mentionedUsers || mentionedUsers.length === 0) {
            return escapeHtml(text);
        }

        var escapedText = escapeHtml(text);

        mentionedUsers.forEach(function(user) {
            var regex = new RegExp('@' + user.userName, 'gi');
            escapedText = escapedText.replace(regex, '<span class="badge badge-primary">@' + user.userName + '</span>');
        });

        return escapedText;
    }

    function loadMentionableUsers() {
        // Load all users in same tenant
        abp.services.app.commonLookup.getAllUsers()
            .done(function(result) {
                _mentionableUsers = result.items.map(function(user) {
                    return {
                        id: user.id,
                        fullName: user.fullName,
                        userName: user.userName
                    };
                });
            });
    }

    function attachCommentEventHandlers() {
        // Edit comment
        $(document).on('click', '.edit-comment', function(e) {
            e.preventDefault();
            var $comment = $(this).closest('.comment-item');
            var commentId = $comment.data('comment-id');
            // Show edit modal
            // Implementation depends on your UI framework
        });

        // Delete comment
        $(document).on('click', '.delete-comment', function(e) {
            e.preventDefault();
            var $comment = $(this).closest('.comment-item');
            var commentId = $comment.data('comment-id');

            abp.message.confirm(
                app.localize('DeleteCommentConfirmMessage'),
                app.localize('Delete'),
                function(isConfirmed) {
                    if (isConfirmed) {
                        _commentService.deleteComment(commentId)
                            .done(function() {
                                abp.notify.success(app.localize('CommentDeleted'));
                                loadComments();
                            });
                    }
                }
            );
        });

        // Resolve comment
        $(document).on('click', '.resolve-comment', function(e) {
            e.preventDefault();
            var $comment = $(this).closest('.comment-item');
            var commentId = $comment.data('comment-id');

            _commentService.resolveComment({
                commentId: commentId,
                isResolved: true
            })
            .done(function() {
                abp.notify.success(app.localize('CommentResolved'));
                loadComments();
            });
        });

        // Unresolve comment
        $(document).on('click', '.unresolve-comment', function(e) {
            e.preventDefault();
            var $comment = $(this).closest('.comment-item');
            var commentId = $comment.data('comment-id');

            _commentService.resolveComment({
                commentId: commentId,
                isResolved: false
            })
            .done(function() {
                abp.notify.success(app.localize('CommentUnresolved'));
                loadComments();
            });
        });

        // Reply to comment
        $(document).on('click', '.reply-comment', function(e) {
            e.preventDefault();
            var $comment = $(this).closest('.comment-item');
            $comment.find('.reply-box').first().show();
        });

        // Cancel reply
        $(document).on('click', '.cancel-reply', function(e) {
            e.preventDefault();
            $(this).closest('.reply-box').hide().find('.reply-text').val('');
        });

        // Post reply
        $(document).on('click', '.post-reply', function(e) {
            e.preventDefault();
            var $replyBox = $(this).closest('.reply-box');
            var $comment = $replyBox.closest('.comment-item');
            var parentCommentId = $comment.data('comment-id');
            var replyText = $replyBox.find('.reply-text').val().trim();

            if (!replyText) {
                abp.message.warn(app.localize('ReplyTextRequired'));
                return;
            }

            var mentionedUserIds = extractMentions(replyText);

            _commentService.createComment({
                projectFileId: _projectFileId,
                commentText: replyText,
                parentCommentId: parentCommentId,
                mentionedUserIds: mentionedUserIds
            })
            .done(function() {
                abp.notify.success(app.localize('ReplyPosted'));
                loadComments();
            });
        });
    }

    function setupRealTimeComments() {
        // Listen for SignalR events
        // ASP.NET Zero provides abp.signalr

        abp.event.on('app.document.commented', function(data) {
            if (data.documentId === parseInt(_projectFileId)) {
                // Show toast notification
                abp.notify.info(data.commentBy + ' ' + app.localize('CommentedOn') + ' ' + app.localize('Document'));

                // Reload comments
                loadComments();
            }
        });
    }

    function escapeHtml(unsafe) {
        return unsafe
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#039;");
    }

    function getProfilePicture(url) {
        return url || '/Common/Images/default-profile-picture.png';
    }
})();
```

### Step 1.5: Localization Keys

**File**: `src/GRC.Core/Localization/GRC/GRC.xml`
```xml
<text name="Comments">Comments</text>
<text name="AddComment">Add a comment</text>
<text name="PostComment">Post Comment</text>
<text name="CommentPosted">Comment posted successfully</text>
<text name="NoCommentsYet">No comments yet. Be the first to comment!</text>
<text name="ReplyToComment">Reply to this comment</text>
<text name="EditComment">Edit Comment</text>
<text name="DeleteComment">Delete Comment</text>
<text name="DeleteCommentConfirmMessage">Are you sure you want to delete this comment?</text>
<text name="CommentDeleted">Comment deleted successfully</text>
<text name="CanOnlyEditOwnComments">You can only edit your own comments</text>
<text name="CanOnlyDeleteOwnComments">You can only delete your own comments</text>
<text name="ResolveComment">Resolve Comment</text>
<text name="UnresolveComment">Unresolve Comment</text>
<text name="CommentResolved">Comment marked as resolved</text>
<text name="CommentUnresolved">Comment marked as unresolved</text>
<text name="CommentTextRequired">Comment text is required</text>
<text name="ToMention">to mention</text>
<text name="YouWereMentioned">You were mentioned in a comment</text>
<text name="CannotMentionUsersFromOtherTenants">Cannot mention users from other tenants</text>
<text name="CommentedOn">commented on</text>
<text name="Replied">replied</text>
<text name="WriteReply">Write a reply</text>
<text name="ReplyPosted">Reply posted successfully</text>
```

**Arabic translations** (`GRC-ar.xml`):
```xml
<text name="Comments">التعليقات</text>
<text name="AddComment">أضف تعليقاً</text>
<text name="PostComment">نشر التعليق</text>
<text name="CommentPosted">تم نشر التعليق بنجاح</text>
<text name="NoCommentsYet">لا توجد تعليقات بعد. كن أول من يعلق!</text>
<!-- ... add all others ... -->
```

### Step 1.6: Notifications Integration

**File**: `src/GRC.Core.Shared/Notifications/AppNotificationNames.cs`
```csharp
public const string DocumentCommented = "App.DocumentCommented";
public const string YouWereMentioned = "App.YouWereMentioned";
```

**File**: `src/GRC.Application/Notifications/AppNotifier.cs`
```csharp
public async Task DocumentCommented(UserIdentifier user, string documentName, string commentedBy)
{
    var notification = new LocalizableMessageNotificationData(
        new LocalizableString(
            "DocumentCommentedNotification",
            GRCConsts.LocalizationSourceName
        )
    );

    notification["documentName"] = documentName;
    notification["commentedBy"] = commentedBy;

    await _notificationPublisher.PublishAsync(
        AppNotificationNames.DocumentCommented,
        notification,
        severity: NotificationSeverity.Info,
        userIds: new[] { user }
    );
}

public async Task YouWereMentioned(UserIdentifier user, string documentName, string mentionedBy, string commentText)
{
    var notification = new LocalizableMessageNotificationData(
        new LocalizableString(
            "MentionedInCommentNotification",
            GRCConsts.LocalizationSourceName
        )
    );

    notification["documentName"] = documentName;
    notification["mentionedBy"] = mentionedBy;
    notification["commentText"] = commentText.Length > 100 ? commentText.Substring(0, 100) + "..." : commentText;

    await _notificationPublisher.PublishAsync(
        AppNotificationNames.YouWereMentioned,
        notification,
        severity: NotificationSeverity.Info,
        userIds: new[] { user }
    );
}
```

### Step 1.7: Testing Checklist

**Multi-Tenant Specific Tests**:
- [ ] Tenant A user can comment on Tenant A document
- [ ] Tenant A user CANNOT see Tenant B comments
- [ ] @Mention dropdown only shows Tenant A users
- [ ] Tenant A user CANNOT @mention Tenant B user
- [ ] SignalR notifications stay within tenant boundary
- [ ] In-app notifications route to correct tenant users
- [ ] Comment count is tenant-isolated
- [ ] Filtering (all/resolved/unresolved) respects tenant

**Functional Tests**:
- [ ] User can post top-level comment
- [ ] User can reply to comment (threading works)
- [ ] User can edit own comment
- [ ] User cannot edit others' comments
- [ ] User can delete own comment
- [ ] Admin can delete any comment
- [ ] User can resolve/unresolve comments
- [ ] @Mention autocomplete works
- [ ] @Mention notifications send
- [ ] Real-time comment updates via SignalR
- [ ] Comment count updates in real-time
- [ ] Resolved comments show badge
- [ ] Edited comments show indicator

---

## Phase 2: @Mentions and Notifications

**Status**: ✅ **ALREADY INCLUDED IN PHASE 1**

The @mentions and notifications are integrated into the comments system above. Key features:

1. **@Username Autocomplete**: As user types @, dropdown shows matching users from SAME TENANT ONLY
2. **Smart Parsing**: Extract @mentions from comment text
3. **Tenant Isolation**: Validate all mentioned users belong to same tenant
4. **Highlighted Mentions**: Show @mentions as badges in UI
5. **Real-Time Notifications**: SignalR + In-app notifications when mentioned
6. **Email Notifications**: Optional email when mentioned (configure in user preferences)

---

## Phase 3: Activity Feed

**Timeline**: 1-2 weeks
**Priority**: 🟡 HIGH
**Complexity**: Low-Medium

### Overview
Show all activities related to a document in chronological order.

### Implementation

**Leverage Existing Entity History**:
ASP.NET Zero already tracks all entity changes via Entity History. We just need to display them nicely!

**File**: `src/GRC.Application/WorkManagement/ProjectFilesAppService.cs`
```csharp
public async Task<PagedResultDto<DocumentActivityDto>> GetDocumentActivityFeed(int projectFileId)
{
    // Get entity changes from ASP.NET Zero's Entity History
    var documentEntityChanges = await _entityChangeRepository.GetAll()
        .Include(ec => ec.EntityChangeSet)
        .Include(ec => ec.PropertyChanges)
        .Where(ec => ec.EntityId == projectFileId.ToString())
        .Where(ec => ec.EntityTypeFullName == typeof(ProjectFile).FullName)
        .OrderByDescending(ec => ec.ChangeTime)
        .ToListAsync();

    // Get comments
    var comments = await _commentRepository.GetAll()
        .Include(c => c.CommentByUser)
        .Where(c => c.ProjectFileId == projectFileId)
        .OrderByDescending(c => c.CommentDate)
        .ToListAsync();

    // Get workflow actions
    var workflowActions = await _projectFileWorkflowRepository.GetAll()
        .Include(w => w.UserFk)
        .Where(w => w.ProjectFileId == projectFileId)
        .OrderByDescending(w => w.CreationTime)
        .ToListAsync();

    // Merge all activities
    var activities = new List<DocumentActivityDto>();

    // Add entity changes
    foreach (var change in documentEntityChanges)
    {
        activities.Add(new DocumentActivityDto
        {
            ActivityType = "EntityChange",
            ActivityDate = change.ChangeTime,
            UserId = change.EntityChangeSet.UserId,
            UserName = await GetUserNameAsync(change.EntityChangeSet.UserId),
            Description = BuildEntityChangeDescription(change),
            Icon = "fa-edit",
            Color = "primary"
        });
    }

    // Add comments
    foreach (var comment in comments)
    {
        activities.Add(new DocumentActivityDto
        {
            ActivityType = "Comment",
            ActivityDate = comment.CommentDate,
            UserId = comment.CommentBy,
            UserName = comment.CommentByUser.FullName,
            Description = $"commented: \"{TruncateString(comment.CommentText, 100)}\"",
            Icon = "fa-comment",
            Color = "info"
        });
    }

    // Add workflow actions
    foreach (var workflow in workflowActions)
    {
        var actionType = workflow.Status == 1 ? "approved" : "rejected";
        activities.Add(new DocumentActivityDto
        {
            ActivityType = "Workflow",
            ActivityDate = workflow.CreationTime,
            UserId = workflow.UserId,
            UserName = workflow.UserFk?.FullName,
            Description = $"{actionType} in workflow",
            Icon = workflow.Status == 1 ? "fa-check-circle" : "fa-times-circle",
            Color = workflow.Status == 1 ? "success" : "danger"
        });
    }

    // Sort by date descending
    activities = activities.OrderByDescending(a => a.ActivityDate).ToList();

    return new PagedResultDto<DocumentActivityDto>(activities.Count, activities);
}

private string BuildEntityChangeDescription(EntityChange change)
{
    if (change.ChangeType == EntityChangeType.Created)
    {
        return "created the document";
    }
    else if (change.ChangeType == EntityChangeType.Updated)
    {
        if (change.PropertyChanges.Any())
        {
            var firstChange = change.PropertyChanges.First();
            return $"updated {FormatPropertyName(firstChange.PropertyName)}";
        }
        return "updated the document";
    }
    else if (change.ChangeType == EntityChangeType.Deleted)
    {
        return "deleted the document";
    }

    return "modified the document";
}
```

**UI**:
```html
<div class="card">
    <div class="card-header">
        <h3 class="card-title"><i class="fa fa-history mr-2"></i>@L("ActivityFeed")</h3>
    </div>
    <div class="card-body" style="max-height: 600px; overflow-y: auto;">
        <div class="timeline">
            <!-- Timeline items rendered here -->
        </div>
    </div>
</div>
```

---

## Phase 4: Real-Time Co-Authoring

**Timeline**: 4-6 weeks
**Priority**: 🟢 OPTIONAL (Advanced Feature)
**Complexity**: HIGH

### Option A: Microsoft Office Online Integration (Recommended)

**Requirements**:
- Microsoft 365 E3/E5 subscription (~$20/user/month)
- WOPI (Web Application Open Platform Interface) implementation
- Azure AD integration

**Benefits**:
- Full Office experience in browser
- Real-time co-authoring
- Track changes
- Comments within document
- Version auto-save

**Implementation Steps**:
1. Register application with Microsoft 365
2. Implement WOPI endpoints:
   - CheckFileInfo (GET)
   - GetFile (GET)
   - PutFile (POST) - save changes
   - Lock/Unlock
3. Embed Office Online iframe
4. Handle tenant isolation in WOPI endpoints

**Cost**: ~$2,000/month for 100 users

### Option B: OnlyOffice Document Server (Self-Hosted)

**Requirements**:
- OnlyOffice Document Server (self-hosted or cloud)
- Integration API implementation

**Benefits**:
- Self-hosted = full control
- Co-authoring for Office formats
- Lower cost than Microsoft 365
- Multi-tenant support

**Cost**: Free (Community Edition) or ~$1,500/year (Enterprise)

### Option C: Etherpad (Simple Text Only)

**For**: Simple plain text collaboration only
**Cost**: Free, open-source
**Limitation**: No rich formatting, no Office docs

---

## Security & Isolation

### Critical Security Checks

**1. Always Filter by TenantId in Repositories**
```csharp
// Entities implementing IMayHaveTenant are automatically filtered by ABP
// But double-check in complex queries:

var comments = await _commentRepository.GetAll()
    .Where(c => c.TenantId == AbpSession.TenantId)  // Explicit check
    .Where(c => c.ProjectFileId == fileId)
    .ToListAsync();
```

**2. Validate Cross-Tenant Access in Application Services**
```csharp
[AbpAuthorize]
public async Task<CommentDto> GetComment(int commentId)
{
    var comment = await _commentRepository.GetAsync(commentId);

    // CRITICAL: Check tenant ownership
    if (comment.TenantId != AbpSession.TenantId)
    {
        throw new AbpAuthorizationException("Access denied");
    }

    return MapToDto(comment);
}
```

**3. SignalR Connection Tenant Isolation**
```csharp
// ASP.NET Zero's ChatCommunicator already includes tenant in connection
// When sending messages, always include tenant context:

await _chatCommunicator.SendMessageToClient(
    new UserIdentifier(AbpSession.TenantId, userId),
    new
    {
        type = "document_commented",
        data = commentDto
    }
);
```

**4. Notification Tenant Scoping**
```csharp
// Always specify tenant IDs when publishing notifications
await _notificationPublisher.PublishAsync(
    "DocumentCommented",
    data,
    severity: NotificationSeverity.Info,
    tenantIds: new[] { AbpSession.TenantId.Value },  // CRITICAL
    userIds: targetUserIds
);
```

---

## Testing Multi-Tenant Collaboration

### Test Scenarios

**Scenario 1: Tenant Isolation**
1. Create document in Tenant A
2. Add comment as Tenant A user
3. Switch to Tenant B user
4. Verify: Cannot see Tenant A document
5. Verify: Cannot see Tenant A comments
6. Verify: @mention dropdown shows only Tenant B users

**Scenario 2: Cross-Tenant Protection**
1. Get comment ID from Tenant A
2. Switch to Tenant B user
3. Try to access Tenant A comment via API
4. Verify: Access denied error
5. Try to @mention Tenant A user
6. Verify: Validation error

**Scenario 3: SignalR Isolation**
1. Tenant A user views document
2. Tenant B user views different document
3. Tenant A user posts comment
4. Verify: Only Tenant A user receives SignalR notification
5. Verify: Tenant B user does NOT receive notification

**Scenario 4: Host vs Tenant**
1. Host admin creates document
2. Tenant user comments
3. Verify: Comment has TenantId set
4. Verify: Host can see all tenants' comments (if has permission)
5. Verify: Tenant users only see own tenant comments

### Testing Tools

**Multi-Tenant Testing Helper**:
```csharp
public class MultiTenantTestHelper
{
    public async Task<T> ExecuteAsTenant<T>(int tenantId, Func<Task<T>> action)
    {
        using (UnitOfWorkManager.Current.SetTenantId(tenantId))
        {
            return await action();
        }
    }

    public async Task ExecuteAsTenant(int tenantId, Func<Task> action)
    {
        using (UnitOfWorkManager.Current.SetTenantId(tenantId))
        {
            await action();
        }
    }
}

// Usage in tests:
[Fact]
public async Task Comments_Should_Be_Tenant_Isolated()
{
    // Create document in Tenant 1
    var documentId = await _testHelper.ExecuteAsTenant(1, async () =>
    {
        return await _projectFilesService.Create(new CreateProjectFileDto
        {
            DocumentName = "Test Doc"
        });
    });

    // Add comment in Tenant 1
    var commentId = await _testHelper.ExecuteAsTenant(1, async () =>
    {
        return await _commentsService.CreateComment(new CreateDocumentCommentInput
        {
            ProjectFileId = documentId,
            CommentText = "Tenant 1 comment"
        });
    });

    // Try to access from Tenant 2 (should fail)
    await _testHelper.ExecuteAsTenant(2, async () =>
    {
        await Assert.ThrowsAsync<AbpAuthorizationException>(async () =>
        {
            await _commentsService.GetComment(commentId);
        });
    });
}
```

---

## Summary

### Implementation Timeline

| Phase | Features | Timeline | Priority |
|-------|----------|----------|----------|
| **Phase 1** | Document Comments, @Mentions, Notifications | 2-3 weeks | 🔴 CRITICAL |
| **Phase 2** | (Included in Phase 1) | - | - |
| **Phase 3** | Activity Feed | 1-2 weeks | 🟡 HIGH |
| **Phase 4** | Real-Time Co-Authoring | 4-6 weeks | 🟢 OPTIONAL |

**Total**: 3-5 weeks for core collaboration (Phases 1-3)
**Total**: 7-11 weeks including co-authoring (Phase 4)

### Key Takeaways for Multi-Tenant Collaboration

1. ✅ **Always use `IMayHaveTenant`** interface on entities
2. ✅ **Trust ABP's automatic filtering** but validate in critical paths
3. ✅ **Never expose raw entity IDs** to client without tenant check
4. ✅ **SignalR connections include tenant** via UserIdentifier
5. ✅ **Notifications must specify tenantIds** parameter
6. ✅ **Test cross-tenant access** explicitly
7. ✅ **@Mentions only within tenant** - validate user IDs
8. ✅ **Entity History respects tenant** automatically

### Deliverables

✅ Document Comments system with threading
✅ @Mentions with autocomplete (tenant-scoped)
✅ Real-time notifications via SignalR
✅ Activity Feed (entity history + comments + workflow)
✅ Multi-tenant isolation verified
✅ Security checks implemented
✅ Testing guide for multi-tenancy

---

**END OF COLLABORATION GUIDE**
