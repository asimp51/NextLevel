(function () {
    'use strict';

    var _inspectionsService = abp.services.app.inspections;
    var inspectionId = parseInt($('#inspectionId').val());
    var ncId = $('#ncId').val();
    var requiresRootCause = $('#requiresRootCause').val() === 'true';
    var canReviewEvidence = $('#canReviewEvidence').val() === 'true';
    var isCurrentUserAssigned = $('#isCurrentUserAssigned').val() === 'true';
    var currentUserId = $('#currentUserId').val();

    // Attachment state
    var selectedFile = null;

    // =================== SIGNALR SETUP ===================

    function initSignalR() {
        // Check if signalR hub is available
        if (abp.signalr && abp.signalr.hubs && abp.signalr.hubs.chat) {
            var chatHub = abp.signalr.hubs.chat;

            // Listen for NC communication events
            chatHub.on('getNcCommunication', function (message) {
                // Only process messages for this specific NC
                if (message.inspectionId === inspectionId && message.ncId === ncId) {
                    handleSignalRMessage(message);
                }
            });
        }
    }

    function handleSignalRMessage(message) {
        if (message.action === 'add') {
            // Add new message to chat - reload to get proper formatting
            loadCommunications();
        } else if (message.action === 'delete') {
            // Remove message from chat
            var messageElement = $('#msg-' + message.messageId);
            if (messageElement.length) {
                messageElement.fadeOut(300, function () {
                    $(this).remove();
                    // Check if no messages left
                    if ($('#chatContainer .chat-message').length === 0) {
                        $('#chatContainer').html('<div class="text-center text-muted py-4"><i class="fas fa-comments fa-2x mb-2"></i><p>' + app.localize('NoMessagesYet') + '</p></div>');
                    }
                });
            } else {
                // Fallback: reload communications if element not found
                loadCommunications();
            }
        }
    }

    // Initialize on document ready
    $(document).ready(function () {
        // Initialize SignalR
        initSignalR();

        // Load communications
        loadCommunications();

        // Load files when documents tab is clicked
        $('#documents-tab').on('shown.bs.tab', function () {
            loadFiles();
        });

        // Load root cause when tab is clicked
        $('#rootcause-tab').on('shown.bs.tab', function () {
            loadRootCause();
        });

        // Load audit trail when tab is clicked
        $('#audittrail-tab').on('shown.bs.tab', function () {
            loadAuditTrail();
        });

        // Send message button
        $('#sendMessageBtn').on('click', function () {
            sendMessage();
        });

        // Enter key to send message
        $('#messageInput').on('keypress', function (e) {
            if (e.which === 13 && !e.shiftKey) {
                e.preventDefault();
                sendMessage();
            }
        });

        // Attachment button
        $('#attachFileBtn').on('click', function () {
            $('#messageFileInput').click();
        });

        // File selected for attachment
        $('#messageFileInput').on('change', function () {
            var file = this.files[0];
            if (file) {
                if (file.size > 10 * 1024 * 1024) {
                    abp.notify.error(app.localize('FileSizeMustBeLessThan10MB'));
                    return;
                }
                selectedFile = file;
                $('#attachmentFileName').text(file.name);
                $('#attachmentPreview').show();
                $('#attachFileBtn').addClass('has-file');
            }
        });

        // Remove attachment
        $('#removeAttachmentBtn').on('click', function () {
            selectedFile = null;
            $('#messageFileInput').val('');
            $('#attachmentPreview').hide();
            $('#attachFileBtn').removeClass('has-file');
        });
    });

    // =================== COMMUNICATION ===================

    function loadCommunications() {
        _inspectionsService.getNcCommunications(inspectionId, ncId).done(function (result) {
            $('#chatLoading').hide();
            renderCommunications(result);
        }).fail(function () {
            $('#chatLoading').hide();
            $('#chatContainer').html('<div class="text-center text-danger py-4"><i class="fas fa-exclamation-circle fa-2x mb-2"></i><p>' + app.localize('FailedToLoadMessages') + '</p></div>');
        });
    }

    function renderCommunications(messages) {
        if (!messages || messages.length === 0) {
            $('#chatContainer').html('<div class="text-center text-muted py-4"><i class="fas fa-comments fa-2x mb-2"></i><p>' + app.localize('NoMessagesYet') + '</p></div>');
            return;
        }

        var html = '';
        messages.forEach(function (msg) {
            var isExternal = msg.isExternal;
            var avatarInitials = msg.userName ? msg.userName.substring(0, 2).toUpperCase() : 'U';
            var formattedDate = moment(msg.timestamp).format('MMM DD, YYYY HH:mm');
            var avatarClass = isExternal ? 'external' : 'internal';
            var isOwnMessage = !isExternal && msg.userId && msg.userId.toString() === currentUserId;

            html += '<div class="chat-message ' + (isExternal ? '' : 'sent') + '" id="msg-' + msg.id + '">';
            html += '<div class="chat-avatar ' + avatarClass + '">' + avatarInitials + '</div>';
            html += '<div class="chat-bubble">';
            html += '<div class="chat-text">' + escapeHtml(msg.message) + '</div>';

            // Show attachment if exists
            if (msg.attachmentIds && msg.attachmentIds.length > 0) {
                html += '<div class="chat-attachment"><i class="fas fa-paperclip"></i> ' + msg.attachmentIds.length + ' ' + app.localize('Attachments') + '</div>';
            }

            html += '<div class="chat-meta">';
            html += msg.userName + ' - ' + formattedDate;
            if (isExternal) {
                html += ' <span class="badge1 badge-success ml-1">' + app.localize('External') + '</span>';
            }
            // Show delete button for own messages
            if (isOwnMessage) {
                html += ' <button type="button" class="btn-delete-msg" onclick="deleteMessage(\'' + msg.id + '\')" title="' + app.localize('Delete') + '">';
                html += '<i class="fas fa-trash-alt"></i></button>';
            }
            html += '</div></div></div>';
        });

        $('#chatContainer').html(html);
        scrollToBottom();
    }

    // Delete message function
    window.deleteMessage = function (messageId) {
        abp.message.confirm(
            app.localize('AreYouSureDeleteMessage'),
            app.localize('DeleteMessage'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _inspectionsService.deleteCommunication({
                        inspectionId: inspectionId,
                        ncId: ncId,
                        communicationId: messageId,
                        isExternal: false
                    }).done(function () {
                        loadCommunications();
                        abp.notify.success(app.localize('MessageDeleted'));
                    }).fail(function () {
                        abp.notify.error(app.localize('FailedToDeleteMessage'));
                    });
                }
            }
        );
    };

    function sendMessage() {
        var message = $('#messageInput').val().trim();
        if (!message && !selectedFile) return;

        var btn = $('#sendMessageBtn');
        btn.prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i>');

        // If there's a file, upload it first along with the message
        if (selectedFile) {
            var formData = new FormData();
            formData.append('file', selectedFile);
            formData.append('inspectionId', inspectionId);
            formData.append('ncId', ncId);
            formData.append('message', message);
            formData.append('isExternal', 'false');

            $.ajax({
                url: abp.appPath + 'App/Inspections/SendMessageWithFile',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (result) {
                    btn.prop('disabled', false).html('<i class="fas fa-paper-plane"></i>');
                    if (result.success) {
                        $('#messageInput').val('');
                        clearAttachment();
                        loadCommunications();
                        abp.notify.success(app.localize('MessageSent'));
                    } else {
                        abp.notify.error(result.message || app.localize('FailedToSendMessage'));
                    }
                },
                error: function () {
                    btn.prop('disabled', false).html('<i class="fas fa-paper-plane"></i>');
                    abp.notify.error(app.localize('FailedToSendMessage'));
                }
            });
        } else {
            // No file, just send the message
            _inspectionsService.addCommunication({
                inspectionId: inspectionId,
                ncId: ncId,
                message: message,
                isExternal: false
            }).done(function () {
                btn.prop('disabled', false).html('<i class="fas fa-paper-plane"></i>');
                $('#messageInput').val('');
                loadCommunications();
                abp.notify.success(app.localize('MessageSent'));
            }).fail(function () {
                btn.prop('disabled', false).html('<i class="fas fa-paper-plane"></i>');
                abp.notify.error(app.localize('FailedToSendMessage'));
            });
        }
    }

    function clearAttachment() {
        selectedFile = null;
        $('#messageFileInput').val('');
        $('#attachmentPreview').hide();
        $('#attachFileBtn').removeClass('has-file');
    }

    function scrollToBottom() {
        var chatContainer = document.getElementById('chatContainer');
        if (chatContainer) {
            chatContainer.scrollTop = chatContainer.scrollHeight;
        }
    }

    // =================== FILE UPLOAD ===================

    function initFileUpload() {
        var fileUploadZone = document.getElementById('fileUploadZone');
        var fileInput = document.getElementById('fileInput');

        if (!fileUploadZone || !fileInput) return;

        fileUploadZone.addEventListener('click', function () {
            fileInput.click();
        });

        fileUploadZone.addEventListener('dragover', function (e) {
            e.preventDefault();
            fileUploadZone.classList.add('dragover');
        });

        fileUploadZone.addEventListener('dragleave', function (e) {
            e.preventDefault();
            fileUploadZone.classList.remove('dragover');
        });

        fileUploadZone.addEventListener('drop', function (e) {
            e.preventDefault();
            fileUploadZone.classList.remove('dragover');
            handleFiles(e.dataTransfer.files);
        });

        fileInput.addEventListener('change', function () {
            handleFiles(fileInput.files);
        });
    }

    function loadFiles() {
        _inspectionsService.getNcFiles(inspectionId, ncId).done(function (result) {
            $('#filesLoading').hide();
            renderFiles(result);
        }).fail(function () {
            $('#filesLoading').hide();
            $('#fileList').html('<div class="text-center text-danger py-4">' + app.localize('FailedToLoadFiles') + '</div>');
        });
    }

    function renderFiles(files) {
        if (!files || files.length === 0) {
            $('#fileList').html('<div class="text-center text-muted py-4"><i class="fas fa-folder-open fa-2x mb-2"></i><p>' + app.localize('NoFilesUploaded') + '</p></div>');
            return;
        }

        var html = '';
        files.forEach(function (file) {
            var iconClass = getFileIconClass(file.fileName);
            var statusClass = getStatusClass(file.status);
            var statusText = getStatusText(file.status);

            html += '<div class="file-item">';
            html += '<div class="file-icon ' + iconClass + '"><i class="fas fa-file"></i></div>';
            html += '<div class="file-info">';
            html += '<div class="file-name">' + escapeHtml(file.fileName) + '</div>';
            html += '<div class="file-meta">' + app.localize('UploadedBy') + ' ' + file.uploadedBy;
            if (file.isExternal) {
                html += ' <span class="badge1 badge-success">' + app.localize('External') + '</span>';
            }
            html += ' - ' + moment(file.uploadedAt).format('MMM DD, YYYY') + '</div>';
            html += '</div>';
            html += '<span class="file-status ' + statusClass + '">' + statusText + '</span>';
            html += '<div class="file-actions">';

            // Download button
            if (file.blobUrl) {
                html += '<a href="' + file.blobUrl + '" target="_blank" class="btn btn-sm btn-outline-primary" title="' + app.localize('Download') + '"><i class="fas fa-download"></i></a>';
            }

            // Accept/Reject buttons for pending files - ONLY for assigned users who can review
            if (file.status === 1 && canReviewEvidence) { // Pending + Has permission
                html += '<button type="button" class="btn btn-sm btn-success" onclick="acceptFile(\'' + file.id + '\')" title="' + app.localize('Accept') + '"><i class="fas fa-check"></i></button>';
                html += '<button type="button" class="btn btn-sm btn-danger" onclick="rejectFile(\'' + file.id + '\')" title="' + app.localize('Reject') + '"><i class="fas fa-times"></i></button>';
            }

            html += '</div></div>';
        });

        $('#fileList').html(html);
    }

    function handleFiles(files) {
        for (var i = 0; i < files.length; i++) {
            uploadFile(files[i]);
        }
    }

    function uploadFile(file) {
        if (file.size > 10 * 1024 * 1024) {
            abp.notify.error(app.localize('FileSizeMustBeLessThan10MB'));
            return;
        }

        var formData = new FormData();
        formData.append('file', file);
        formData.append('inspectionId', inspectionId);
        formData.append('ncId', ncId);

        // Show uploading indicator
        var tempId = 'uploading-' + Date.now();
        var uploadingHtml = '<div class="file-item uploading" id="' + tempId + '">';
        uploadingHtml += '<div class="file-icon default"><i class="fas fa-spinner fa-spin"></i></div>';
        uploadingHtml += '<div class="file-info"><div class="file-name">' + escapeHtml(file.name) + '</div><div class="file-meta">' + app.localize('Uploading') + '...</div></div>';
        uploadingHtml += '</div>';

        $('#fileList').prepend(uploadingHtml);

        $.ajax({
            url: abp.appPath + 'App/Inspections/UploadFile',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (result) {
                $('#' + tempId).remove();
                if (result.success) {
                    loadFiles();
                    abp.notify.success(app.localize('FileUploadedSuccessfully'));
                } else {
                    abp.notify.error(result.message || app.localize('FailedToUploadFile'));
                }
            },
            error: function () {
                $('#' + tempId).remove();
                abp.notify.error(app.localize('FailedToUploadFile'));
            }
        });
    }

    // Global functions for file actions
    window.acceptFile = function (fileId) {
        abp.message.confirm(
            app.localize('AreYouSureAcceptFile'),
            app.localize('Confirm'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _inspectionsService.reviewEvidence({
                        inspectionId: inspectionId,
                        ncId: ncId,
                        fileId: fileId,
                        accept: true
                    }).done(function () {
                        loadFiles();
                        abp.notify.success(app.localize('FileAccepted'));
                    }).fail(function () {
                        abp.notify.error(app.localize('FailedToAcceptFile'));
                    });
                }
            }
        );
    };

    window.rejectFile = function (fileId) {
        abp.message.confirm(
            app.localize('AreYouSureRejectFile'),
            app.localize('Confirm'),
            function (isConfirmed) {
                if (isConfirmed) {
                    // Prompt for rejection reason
                    abp.message.prompt(
                        app.localize('PleaseEnterRejectionReason'),
                        app.localize('RejectionReason'),
                        function (reason) {
                            _inspectionsService.reviewEvidence({
                                inspectionId: inspectionId,
                                ncId: ncId,
                                fileId: fileId,
                                accept: false,
                                comment: reason
                            }).done(function () {
                                loadFiles();
                                abp.notify.success(app.localize('FileRejected'));
                            }).fail(function () {
                                abp.notify.error(app.localize('FailedToRejectFile'));
                            });
                        }
                    );
                }
            }
        );
    };

    // =================== ROOT CAUSE ===================

    function loadRootCause() {
        _inspectionsService.getRootCause(inspectionId, ncId).done(function (result) {
            $('#rcLoading').hide();
            renderRootCause(result);
        }).fail(function () {
            $('#rcLoading').hide();
            $('#rootCauseContent').html('<div class="text-center text-danger py-4">' + app.localize('FailedToLoadRootCause') + '</div>');
        });
    }

    function renderRootCause(rc) {
        if (!rc || rc.status === 0) {
            // Not started - show waiting message
            $('#rootCauseContent').html(
                '<div class="text-center text-muted py-5">' +
                '<i class="fas fa-hourglass-start fa-3x mb-3"></i>' +
                '<h5>' + app.localize('AwaitingRootCauseSubmission') + '</h5>' +
                '<p>' + app.localize('RootCauseNotSubmittedYet') + '</p>' +
                '</div>'
            );
            return;
        }

        var html = '<div class="submitted-rc">';
        html += '<h5><i class="fas fa-check-circle mr-2"></i> ' + app.localize('RootCauseAnalysisSubmitted') + '</h5>';

        // Immediate Cause
        html += '<div class="rc-section">';
        html += '<div class="rc-label"><i class="fas fa-bolt mr-2"></i>' + app.localize('ImmediateCause') + '</div>';
        html += '<div class="rc-value">' + escapeHtml(rc.immediateCause || app.localize('NotProvided')) + '</div>';
        html += '</div>';

        // Underlying Cause
        html += '<div class="rc-section">';
        html += '<div class="rc-label"><i class="fas fa-sitemap mr-2"></i>' + app.localize('UnderlyingCause') + '</div>';
        html += '<div class="rc-value">' + escapeHtml(rc.underlyingCause || app.localize('NotProvided')) + '</div>';
        html += '</div>';

        // Corrective Action
        html += '<div class="rc-section">';
        html += '<div class="rc-label"><i class="fas fa-wrench mr-2"></i>' + app.localize('CorrectiveAction') + '</div>';
        html += '<div class="rc-value">' + escapeHtml(rc.correctiveAction || app.localize('NotProvided')) + '</div>';
        html += '</div>';

        // Preventive Action
        html += '<div class="rc-section">';
        html += '<div class="rc-label"><i class="fas fa-shield-alt mr-2"></i>' + app.localize('PreventiveAction') + '</div>';
        html += '<div class="rc-value">' + escapeHtml(rc.preventiveAction || app.localize('NotProvided')) + '</div>';
        html += '</div>';

        // Submission info
        if (rc.submittedBy) {
            html += '<div class="mt-3 text-muted small">';
            html += '<i class="fas fa-user mr-1"></i> ' + app.localize('SubmittedBy') + ': ' + rc.submittedBy;
            if (rc.submittedAt) {
                html += ' - ' + moment(rc.submittedAt).format('MMM DD, YYYY HH:mm');
            }
            if (rc.isExternalSubmission) {
                html += ' <span class="badge1 badge-info ml-1">' + app.localize('External') + '</span>';
            }
            html += '</div>';
        }

        // Status and actions
        if (rc.status === 1) { // Pending
            html += '<div class="review-actions mt-4">';
            html += '<h6><i class="fas fa-clock mr-2"></i>' + app.localize('PendingYourReview') + '</h6>';
            html += '<div class="action-buttons">';
            html += '<button type="button" class="btn-approve" onclick="approveRootCause()"><i class="fas fa-check mr-2"></i>' + app.localize('Approve') + '</button>';
            html += '<button type="button" class="btn-reject" onclick="rejectRootCause()"><i class="fas fa-times mr-2"></i>' + app.localize('Reject') + '</button>';
            html += '</div></div>';
        } else if (rc.status === 2) { // Approved
            html += '<div class="alert alert-success mt-3">';
            html += '<i class="fas fa-check-double mr-2"></i>' + app.localize('RootCauseApproved');
            if (rc.approvedBy) {
                html += ' by ' + rc.approvedBy;
                if (rc.approvedAt) {
                    html += ' on ' + moment(rc.approvedAt).format('MMM DD, YYYY');
                }
            }
            html += '</div>';
        } else if (rc.status === 3) { // Rejected
            html += '<div class="alert alert-danger mt-3">';
            html += '<i class="fas fa-times-circle mr-2"></i>' + app.localize('RootCauseRejected');
            if (rc.rejectedBy) {
                html += ' by ' + rc.rejectedBy;
            }
            if (rc.rejectionReason) {
                html += '<br><strong>' + app.localize('Reason') + ':</strong> ' + escapeHtml(rc.rejectionReason);
            }
            html += '</div>';
        }

        html += '</div>';
        $('#rootCauseContent').html(html);
    }

    window.approveRootCause = function () {
        abp.message.confirm(
            app.localize('AreYouSureApproveRootCause'),
            app.localize('Confirm'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _inspectionsService.reviewRootCause({
                        inspectionId: inspectionId,
                        ncId: ncId,
                        approve: true
                    }).done(function () {
                        loadRootCause();
                        abp.notify.success(app.localize('RootCauseApproved'));
                    }).fail(function () {
                        abp.notify.error(app.localize('FailedToApproveRootCause'));
                    });
                }
            }
        );
    };

    window.rejectRootCause = function () {
        abp.message.prompt(
            app.localize('PleaseEnterRejectionReason'),
            app.localize('RejectionReason'),
            function (reason) {
                if (reason) {
                    _inspectionsService.reviewRootCause({
                        inspectionId: inspectionId,
                        ncId: ncId,
                        approve: false,
                        comment: reason
                    }).done(function () {
                        loadRootCause();
                        abp.notify.success(app.localize('RootCauseRejected'));
                    }).fail(function () {
                        abp.notify.error(app.localize('FailedToRejectRootCause'));
                    });
                }
            }
        );
    };

    // =================== AUDIT TRAIL ===================

    function loadAuditTrail() {
        _inspectionsService.getAuditTrail(inspectionId, ncId).done(function (result) {
            $('#atLoading').hide();
            renderAuditTrail(result);
        }).fail(function () {
            $('#atLoading').hide();
            $('#auditTrailContent').html('<div class="text-center text-danger py-4">' + app.localize('FailedToLoadAuditTrail') + '</div>');
        });
    }

    function renderAuditTrail(entries) {
        if (!entries || entries.length === 0) {
            $('#auditTrailContent').html('<div class="text-center text-muted py-4">' + app.localize('NoAuditTrailEntries') + '</div>');
            return;
        }

        var html = '<div class="timeline">';
        entries.forEach(function (entry) {
            var iconClass = getAuditTrailIcon(entry.action);
            var formattedDate = moment(entry.timestamp).format('MMM DD, YYYY HH:mm');

            html += '<div class="timeline-item">';
            html += '<div class="timeline-icon ' + iconClass.bgClass + '"><i class="' + iconClass.icon + '"></i></div>';
            html += '<div class="timeline-content">';
            html += '<div class="timeline-header">';
            html += '<strong>' + getActionText(entry.action) + '</strong>';
            html += '<span class="text-muted ml-2">' + formattedDate + '</span>';
            html += '</div>';
            if (entry.userName) {
                html += '<div class="timeline-user text-muted small">';
                html += '<i class="fas fa-user mr-1"></i> ' + entry.userName;
                if (entry.isExternal) {
                    html += ' <span class="badge1 badge-success ml-1">' + app.localize('External') + '</span>';
                }
                html += '</div>';
            }
            if (entry.details) {
                html += '<div class="timeline-details mt-1">' + escapeHtml(entry.details) + '</div>';
            }
            html += '</div></div>';
        });
        html += '</div>';

        // Add timeline styles
        html += '<style>' +
            '.timeline { position: relative; padding-left: 30px; }' +
            '.timeline::before { content: ""; position: absolute; left: 10px; top: 0; bottom: 0; width: 2px; background: #e9ecef; }' +
            '.timeline-item { position: relative; margin-bottom: 20px; }' +
            '.timeline-icon { position: absolute; left: -30px; width: 24px; height: 24px; border-radius: 50%; display: flex; align-items: center; justify-content: center; font-size: 10px; color: #fff; }' +
            '.timeline-icon.bg-success { background: #28a745; }' +
            '.timeline-icon.bg-warning { background: #ffc107; color: #333; }' +
            '.timeline-icon.bg-danger { background: #dc3545; }' +
            '.timeline-icon.bg-info { background: #17a2b8; }' +
            '.timeline-icon.bg-primary { background: #5867dd; }' +
            '.timeline-content { background: #f8f9fa; padding: 12px 15px; border-radius: 8px; }' +
            '</style>';

        $('#auditTrailContent').html(html);
    }

    function getAuditTrailIcon(action) {
        var icons = {
            'NC_CREATED': { icon: 'fas fa-plus', bgClass: 'bg-primary' },
            'NC_STATUS_CHANGED': { icon: 'fas fa-exchange-alt', bgClass: 'bg-info' },
            'NC_CLOSED': { icon: 'fas fa-check', bgClass: 'bg-success' },
            'EXTERNAL_ACCESS_SENT': { icon: 'fas fa-paper-plane', bgClass: 'bg-info' },
            'INTERNAL_ACCESS_SENT': { icon: 'fas fa-users', bgClass: 'bg-info' },
            'COMMUNICATION_ADDED': { icon: 'fas fa-comment', bgClass: 'bg-primary' },
            'EVIDENCE_UPLOADED': { icon: 'fas fa-upload', bgClass: 'bg-info' },
            'EVIDENCE_ACCEPTED': { icon: 'fas fa-check', bgClass: 'bg-success' },
            'EVIDENCE_REJECTED': { icon: 'fas fa-times', bgClass: 'bg-danger' },
            'ROOT_CAUSE_SUBMITTED': { icon: 'fas fa-file-alt', bgClass: 'bg-info' },
            'ROOT_CAUSE_APPROVED': { icon: 'fas fa-check-double', bgClass: 'bg-success' },
            'ROOT_CAUSE_REJECTED': { icon: 'fas fa-times-circle', bgClass: 'bg-danger' }
        };
        return icons[action] || { icon: 'fas fa-circle', bgClass: 'bg-secondary' };
    }

    function getActionText(action) {
        var texts = {
            'NC_CREATED': app.localize('NcCreated'),
            'NC_STATUS_CHANGED': app.localize('StatusChanged'),
            'NC_CLOSED': app.localize('NcClosed'),
            'EXTERNAL_ACCESS_SENT': app.localize('SentToExternal'),
            'INTERNAL_ACCESS_SENT': app.localize('SentToInternal'),
            'COMMUNICATION_ADDED': app.localize('MessageAdded'),
            'EVIDENCE_UPLOADED': app.localize('EvidenceUploaded'),
            'EVIDENCE_ACCEPTED': app.localize('EvidenceAccepted'),
            'EVIDENCE_REJECTED': app.localize('EvidenceRejected'),
            'ROOT_CAUSE_SUBMITTED': app.localize('RootCauseSubmitted'),
            'ROOT_CAUSE_APPROVED': app.localize('RootCauseApproved'),
            'ROOT_CAUSE_REJECTED': app.localize('RootCauseRejected')
        };
        return texts[action] || action;
    }

    // =================== HELPERS ===================

    function getFileIconClass(fileName) {
        var ext = fileName.split('.').pop().toLowerCase();
        if (ext === 'pdf') return 'pdf';
        if (['doc', 'docx'].includes(ext)) return 'doc';
        if (['png', 'jpg', 'jpeg', 'gif'].includes(ext)) return 'image';
        return 'default';
    }

    function getStatusClass(status) {
        switch (status) {
            case 1: return 'pending';
            case 2: return 'accepted';
            case 3: return 'rejected';
            default: return 'pending';
        }
    }

    function getStatusText(status) {
        switch (status) {
            case 1: return app.localize('Pending');
            case 2: return app.localize('Accepted');
            case 3: return app.localize('Rejected');
            default: return app.localize('Pending');
        }
    }

    function escapeHtml(text) {
        if (!text) return '';
        var div = document.createElement('div');
        div.appendChild(document.createTextNode(text));
        return div.innerHTML;
    }

})();
