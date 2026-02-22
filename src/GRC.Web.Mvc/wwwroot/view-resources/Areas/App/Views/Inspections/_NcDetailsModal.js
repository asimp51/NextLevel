(function ($) {
    app.modals.NcDetailsModal = function () {
        var _inspectionsService = abp.services.app.inspections;
        var _modalManager;
        var _inspectionId;
        var _ncId;
        var _originalTitle;
        var _originalDescription;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var $modal = _modalManager.getModal();

            _inspectionId = parseInt($modal.find('#NcModal_InspectionId').val());
            _ncId = $modal.find('#NcModal_NcId').val();
            _originalTitle = $modal.find('#NcModal_Title').val();
            _originalDescription = $modal.find('#NcModal_Description').val();

            initEditButtons($modal);
            initActionButtons($modal);
            initTabs($modal);
            loadCommunications($modal);
        };

        // Initialize Edit/Save/Cancel buttons
        function initEditButtons($modal) {
            // Edit button
            $modal.find('#btnEditNc').on('click', function () {
                $modal.find('#ncViewMode').hide();
                $modal.find('#ncEditMode').show();
                $modal.find('#ncEditButtons').hide();
                $modal.find('#ncSaveButtons').show();
            });

            // Cancel button
            $modal.find('#btnCancelEditNc').on('click', function () {
                // Restore original values
                $modal.find('#NcModal_Title').val(_originalTitle);
                $modal.find('#NcModal_Description').val(_originalDescription);

                $modal.find('#ncEditMode').hide();
                $modal.find('#ncViewMode').show();
                $modal.find('#ncSaveButtons').hide();
                $modal.find('#ncEditButtons').show();
            });

            // Save button
            $modal.find('#btnSaveNc').on('click', function () {
                var newTitle = $modal.find('#NcModal_Title').val().trim();
                var newDescription = $modal.find('#NcModal_Description').val().trim();

                if (!newTitle) {
                    abp.message.warn(app.localize('TitleRequired'));
                    return;
                }

                abp.ui.setBusy($modal);
                _inspectionsService.updateNonConformity({
                    inspectionId: _inspectionId,
                    ncId: _ncId,
                    title: newTitle,
                    description: newDescription
                }).done(function () {
                    abp.ui.clearBusy($modal);
                    abp.notify.success(app.localize('SavedSuccessfully'));

                    // Update display
                    $modal.find('#ncTitleDisplay').text(newTitle);
                    $modal.find('#ncDescriptionDisplay').text(newDescription || '-');
                    _originalTitle = newTitle;
                    _originalDescription = newDescription;

                    // Switch back to view mode
                    $modal.find('#ncEditMode').hide();
                    $modal.find('#ncViewMode').show();
                    $modal.find('#ncSaveButtons').hide();
                    $modal.find('#ncEditButtons').show();

                    // Trigger event for parent to refresh if needed
                    $modal.trigger('ncUpdated', { inspectionId: _inspectionId, ncId: _ncId });
                }).fail(function () {
                    abp.ui.clearBusy($modal);
                });
            });
        }

        // Initialize action buttons
        function initActionButtons($modal) {
            // Send to External button
            $modal.find('.btn-send-external-modal').on('click', function () {
                _modalManager.getModal().modal('hide');
                // Open send to external modal
                if (window._sendToExternalModal) {
                    window._sendToExternalModal.open({ inspectionId: _inspectionId, ncId: _ncId });
                }
            });

            // Send to Internal button
            $modal.find('.btn-send-internal-modal').on('click', function () {
                _modalManager.getModal().modal('hide');
                // Open send to internal modal
                if (window._sendToInternalModal) {
                    window._sendToInternalModal.open({ inspectionId: _inspectionId, ncId: _ncId });
                }
            });

            // Close NC button
            $modal.find('.btn-close-nc-modal').on('click', function () {
                closeNonConformity($modal);
            });

            // Send message button
            $modal.find('#ncModal_SendMessageBtn').on('click', function () {
                sendMessage($modal);
            });

            // Enter key to send message
            $modal.find('#ncModal_MessageInput').on('keypress', function (e) {
                if (e.which === 13) {
                    sendMessage($modal);
                }
            });
        }

        // Initialize tabs
        function initTabs($modal) {
            $modal.find('#ncModalTabs a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
                var target = $(e.target).attr('href');
                switch (target) {
                    case '#ncModal-comm':
                        // Already loaded on init
                        break;
                    case '#ncModal-docs':
                        loadDocuments($modal);
                        break;
                    case '#ncModal-rc':
                        loadRootCause($modal);
                        break;
                    case '#ncModal-audit':
                        loadAuditTrail($modal);
                        break;
                }
            });
        }

        // Load communications
        function loadCommunications($modal) {
            _inspectionsService.getNcCommunications(_inspectionId, _ncId).done(function (data) {
                var $container = $modal.find('#ncModal_ChatContainer');

                if (!data || data.length === 0) {
                    $container.html('<div class="text-center text-muted py-3"><i class="fas fa-comments fa-2x mb-2"></i><br>' + app.localize('NoMessagesYet') + '</div>');
                    return;
                }

                var html = '';
                data.forEach(function (msg) {
                    var messageClass = msg.isExternal ? 'external' : 'internal';
                    var senderLabel = msg.isExternal ? app.localize('External') : app.localize('Internal');
                    html += '<div class="chat-message ' + messageClass + '">' +
                        '<div class="message-header">' +
                        '<strong>' + (msg.userName || senderLabel) + '</strong> - ' +
                        moment(msg.timestamp).format('MMM DD, YYYY HH:mm') +
                        '</div>' +
                        '<div class="message-text">' + msg.message + '</div>' +
                        '</div>';
                });
                $container.html(html);
                $container.scrollTop($container[0].scrollHeight);
            }).fail(function () {
                $modal.find('#ncModal_ChatContainer').html('<div class="alert alert-danger">' + app.localize('ErrorLoadingData') + '</div>');
            });
        }

        // Load documents
        function loadDocuments($modal) {
            _inspectionsService.getNcFiles(_inspectionId, _ncId).done(function (data) {
                var $container = $modal.find('#ncModal_FileList');

                if (!data || data.length === 0) {
                    $container.html('<div class="text-center text-muted py-3"><i class="fas fa-folder-open fa-2x mb-2"></i><br>' + app.localize('NoFilesUploaded') + '</div>');
                    return;
                }

                var html = '';
                data.forEach(function (file) {
                    var icon = getFileIcon(file.fileExtension);
                    var statusBadge = getStatusBadge(file.status);
                    html += '<div class="file-item">' +
                        '<i class="' + icon + ' file-icon"></i>' +
                        '<div class="file-info">' +
                        '<div class="file-name">' + file.fileName + '</div>' +
                        '<div class="file-meta">' +
                        formatFileSize(file.fileSize) + ' - ' +
                        moment(file.uploadedAt).format('MMM DD, YYYY') +
                        ' ' + statusBadge +
                        '</div>' +
                        '</div>' +
                        '<a href="' + file.blobUrl + '" target="_blank" class="btn btn-sm btn-outline-primary">' +
                        '<i class="fas fa-download"></i>' +
                        '</a>' +
                        '</div>';
                });
                $container.html(html);
            }).fail(function () {
                $modal.find('#ncModal_FileList').html('<div class="alert alert-danger">' + app.localize('ErrorLoadingData') + '</div>');
            });
        }

        // Load root cause
        function loadRootCause($modal) {
            _inspectionsService.getRootCause(_inspectionId, _ncId).done(function (data) {
                var $container = $modal.find('#ncModal_RootCauseContent');

                if (!data || !data.immediateCause) {
                    $container.html('<div class="text-center text-muted py-3"><i class="fas fa-search-plus fa-2x mb-2"></i><br>' + app.localize('RootCauseNotSubmitted') + '</div>');
                    return;
                }

                var html = '<div class="row">' +
                    '<div class="col-md-6 mb-3">' +
                    '<label class="font-weight-bold">' + app.localize('ImmediateCause') + '</label>' +
                    '<p class="border p-2 rounded bg-light">' + (data.immediateCause || '-') + '</p>' +
                    '</div>' +
                    '<div class="col-md-6 mb-3">' +
                    '<label class="font-weight-bold">' + app.localize('UnderlyingCause') + '</label>' +
                    '<p class="border p-2 rounded bg-light">' + (data.underlyingCause || '-') + '</p>' +
                    '</div>' +
                    '<div class="col-md-6 mb-3">' +
                    '<label class="font-weight-bold">' + app.localize('CorrectiveAction') + '</label>' +
                    '<p class="border p-2 rounded bg-light">' + (data.correctiveAction || '-') + '</p>' +
                    '</div>' +
                    '<div class="col-md-6 mb-3">' +
                    '<label class="font-weight-bold">' + app.localize('PreventiveAction') + '</label>' +
                    '<p class="border p-2 rounded bg-light">' + (data.preventiveAction || '-') + '</p>' +
                    '</div>' +
                    '</div>';
                $container.html(html);
            }).fail(function () {
                $modal.find('#ncModal_RootCauseContent').html('<div class="alert alert-danger">' + app.localize('ErrorLoadingData') + '</div>');
            });
        }

        // Load audit trail
        function loadAuditTrail($modal) {
            _inspectionsService.getAuditTrail(_inspectionId, _ncId).done(function (data) {
                var $container = $modal.find('#ncModal_AuditTrailContent');

                if (!data || !data.entries || data.entries.length === 0) {
                    $container.html('<div class="text-center text-muted py-3"><i class="fas fa-history fa-2x mb-2"></i><br>' + app.localize('NoAuditTrailEntries') + '</div>');
                    return;
                }

                var html = '';
                data.entries.forEach(function (entry) {
                    html += '<div class="audit-item">' +
                        '<div class="audit-action">' +
                        '<i class="fas fa-circle fa-xs mr-2 text-primary"></i>' +
                        entry.actionDescription +
                        '</div>' +
                        '<div class="audit-meta">' +
                        '<i class="far fa-clock mr-1"></i>' + moment(entry.timestamp).format('MMM DD, YYYY HH:mm') +
                        ' - <i class="far fa-user mr-1"></i>' + entry.userName +
                        '</div>' +
                        '</div>';
                });
                $container.html(html);
            }).fail(function () {
                $modal.find('#ncModal_AuditTrailContent').html('<div class="alert alert-danger">' + app.localize('ErrorLoadingData') + '</div>');
            });
        }

        // Send message
        function sendMessage($modal) {
            var message = $modal.find('#ncModal_MessageInput').val().trim();
            if (!message) return;

            abp.ui.setBusy($modal);
            _inspectionsService.addCommunication({
                inspectionId: _inspectionId,
                ncId: _ncId,
                message: message,
                isExternal: false
            }).done(function () {
                abp.ui.clearBusy($modal);
                $modal.find('#ncModal_MessageInput').val('');
                loadCommunications($modal);
            }).fail(function () {
                abp.ui.clearBusy($modal);
            });
        }

        // Close NC
        function closeNonConformity($modal) {
            abp.message.confirm(
                app.localize('AreYouSureToCloseNc'),
                app.localize('CloseNonConformity'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.message.prompt(app.localize('EnterClosureComment'), app.localize('ClosureComment'), function (comment) {
                            if (comment) {
                                abp.ui.setBusy($modal);
                                _inspectionsService.closeNc({
                                    inspectionId: _inspectionId,
                                    ncId: _ncId,
                                    closureComment: comment
                                }).done(function () {
                                    abp.ui.clearBusy($modal);
                                    abp.notify.success(app.localize('NcClosedSuccessfully'));
                                    _modalManager.close();
                                    // Trigger event for parent to refresh
                                    $(document).trigger('ncClosed', { inspectionId: _inspectionId, ncId: _ncId });
                                }).fail(function () {
                                    abp.ui.clearBusy($modal);
                                });
                            }
                        });
                    }
                }
            );
        }

        // Helper: Get file icon
        function getFileIcon(ext) {
            ext = (ext || '').toLowerCase().replace('.', '');
            switch (ext) {
                case 'pdf': return 'fas fa-file-pdf text-danger';
                case 'doc': case 'docx': return 'fas fa-file-word text-primary';
                case 'xls': case 'xlsx': return 'fas fa-file-excel text-success';
                case 'ppt': case 'pptx': return 'fas fa-file-powerpoint text-warning';
                case 'jpg': case 'jpeg': case 'png': case 'gif': return 'fas fa-file-image text-info';
                default: return 'fas fa-file text-secondary';
            }
        }

        // Helper: Format file size
        function formatFileSize(bytes) {
            if (!bytes) return '0 B';
            var k = 1024;
            var sizes = ['B', 'KB', 'MB', 'GB'];
            var i = Math.floor(Math.log(bytes) / Math.log(k));
            return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
        }

        // Helper: Get status badge
        function getStatusBadge(status) {
            switch (status) {
                case 1: return '<span class="badge1 badge-warning">' + app.localize('Pending') + '</span>';
                case 2: return '<span class="badge1 badge-success">' + app.localize('Accepted') + '</span>';
                case 3: return '<span class="badge1 badge-danger">' + app.localize('Rejected') + '</span>';
                default: return '';
            }
        }
    };
})(jQuery);
