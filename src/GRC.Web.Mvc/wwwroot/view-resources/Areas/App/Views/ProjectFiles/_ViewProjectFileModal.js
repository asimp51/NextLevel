/**
 * ViewProjectFileModal JavaScript
 * Handles document viewing, version history, workflow display, and reminders
 * Updated with new purple theme design
 */

(function ($) {
    app.modals.ViewProjectFileModal = function () {

        var _projectFilesService = abp.services.app.projectFiles;
        var _remindersService = abp.services.app.applicationReminders;
        var _modalManager;
        var _reminderModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ApplicationReminders/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ApplicationReminders/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditApplicationReminderModal'
        });

        var _createOrEditModal1 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectFileModal'
        });

        /**
         * Initialize tab functionality
         */
        function initializeTabs() {
            $('.pf-tab-btn').off('click').on('click', function () {
                var tabId = $(this).data('tab');

                // Remove active class from all buttons and contents
                $('.pf-tab-btn').removeClass('active');
                $('.pf-tab-content').removeClass('active');

                // Add active class to clicked button and corresponding content
                $(this).addClass('active');
                $('#' + tabId + '-tab').addClass('active');
            });
        }

        /**
         * Initialize version history DataTable (handles duplicate table IDs)
         */
        function initializeVersionHistoryTable() {
            var tables = $('table#FileHistoryVersion');

            if (tables.length === 0) {
                return;
            }

            const filesListOptions = {
                "info": false,
                'order': [],
                serverSide: false,
                "deferLoading": [57, 100],
                'pageLength': 5,
                "lengthChange": false,
                'ordering': false,
                'searching': false,
                'processing': false,
                bFilter: false,
                'columns': [
                    { data: 'filename' },
                    { data: 'creationTime' },
                    { data: 'status' },
                    { data: 'restore' },
                    { data: 'action' },
                ],
                'language': {
                    emptyTable: '<div class="text-center text-muted py-4"><i class="fas fa-inbox fa-2x mb-2 d-block"></i>' + app.localize('NoRecordFound') + '</div>'
                },
                conditionalPaging: true,
                'retrieve': true
            };

            tables.each(function () {
                if (!$.fn.DataTable.isDataTable(this)) {
                    try {
                        $(this).dataTable(filesListOptions);
                    } catch (error) {
                        console.error('Failed to initialize DataTable:', error);
                    }
                }
            });
        }

        /**
         * Get initials from full name
         */
        function getInitials(name) {
            if (!name) return '?';
            var names = name.trim().split(' ');
            if (names.length >= 2) {
                return (names[0][0] + names[names.length - 1][0]).toUpperCase();
            }
            return name.substring(0, 2).toUpperCase();
        }

        /**
         * Generate avatar HTML with profile picture and initials fallback
         */
        function generateAvatarHtml(userId, userName) {
            var initials = getInitials(userName);
            var profilePicUrl = '/Profile/GetProfilePictureByUser?userId=' + userId;

            return '<div class="avatar">' +
                   '<img src="' + profilePicUrl + '" alt="' + userName + '" ' +
                   'onerror="this.style.display=\'none\'; this.nextElementSibling.style.display=\'flex\';" />' +
                   '<div class="avatar-initials" style="display:none;">' + initials + '</div>' +
                   '</div>';
        }

        /**
         * Generate workflow preview with new design (stages and approvers)
         */
        function generateWorkflowPreview(definition, flowType) {
            if (!definition || !definition.stages || definition.stages.length === 0) {
                return '<div class="empty-state-large"><i class="fas fa-sitemap"></i><p>' + app.localize('NoWorkflowConfigured') + '</p></div>';
            }

            var workflowTypeNames = {
                1: app.localize('Approval'),
                2: app.localize('Acknowledgement'),
                3: app.localize('Review'),
                4: app.localize('ESign'),
                5: app.localize('DocuSign'),
                6: app.localize('EID')
            };

            var html = '';

            definition.stages.forEach(function (stage, stageIndex) {
                var stageStatus = getStageStatus(stage);
                var statusBadgeClass = stageStatus === 'completed' ? 'pf-badge-success' :
                                       stageStatus === 'inprogress' ? 'pf-badge-warning' : 'pf-badge-secondary';
                var statusText = stageStatus === 'completed' ? app.localize('Completed') :
                                 stageStatus === 'inprogress' ? app.localize('InProgress') : app.localize('Pending');

                var stageType = stage.isParallelStage ? app.localize('ParallelApproval') : app.localize('SerialApproval');

                html += '<div class="workflow-stage">';
                html += '<div class="stage-header">';
                html += '<div>';
                html += '<div class="stage-title">' + app.localize('Stage') + ' ' + stage.stageNumber + (stage.stageName ? ': ' + stage.stageName : '') + '</div>';
                html += '<div class="stage-type">' + stageType + '</div>';
                html += '</div>';
                html += '<span class="pf-badge ' + statusBadgeClass + '">' + statusText + '</span>';
                html += '</div>';

                html += '<div class="approvers-list">';

                stage.steps.forEach(function (step) {
                    var itemClass = 'approver-item';
                    var statusText = app.localize('Pending');

                    if (step.status === 1) {
                        itemClass += ' approved';
                        statusText = app.localize('Approved');
                        if (step.actionDate) {
                            statusText += ' ' + app.localize('On') + ' ' + moment(step.actionDate).format('MMM DD, YYYY');
                        }
                    } else if (step.status === 2) {
                        itemClass += ' rejected';
                        statusText = app.localize('Rejected');
                        if (step.actionDate) {
                            statusText += ' ' + app.localize('On') + ' ' + moment(step.actionDate).format('MMM DD, YYYY');
                        }
                    } else {
                        itemClass += ' pending';
                    }

                    html += '<div class="' + itemClass + '">';
                    html += generateAvatarHtml(step.userId, step.userName);
                    html += '<div class="approver-info">';
                    html += '<div class="approver-name">' + step.userName + '</div>';
                    html += '<div class="approver-status">' + statusText + '</div>';
                    html += '</div>';
                    html += '</div>';
                });

                html += '</div>'; // approvers-list
                html += '</div>'; // workflow-stage
            });

            return html;
        }

        /**
         * Determine stage status based on step statuses
         */
        function getStageStatus(stage) {
            if (!stage.steps || stage.steps.length === 0) return 'pending';

            var allCompleted = stage.steps.every(function (step) {
                return step.status === 1 || step.status === 2;
            });

            var anyStarted = stage.steps.some(function (step) {
                return step.status === 1 || step.status === 2 || step.activateFlow === true;
            });

            if (allCompleted) return 'completed';
            if (anyStarted) return 'inprogress';
            return 'pending';
        }

        /**
         * Generate preview for Parallel workflow (FlowType = 1)
         */
        function generateParallelWorkflowPreview(definition) {
            if (!definition || !definition.stages || definition.stages.length === 0) {
                return '<div class="empty-state-large"><i class="fas fa-sitemap"></i><p>' + app.localize('NoWorkflowConfigured') + '</p></div>';
            }

            var html = '<div class="workflow-stage">';
            html += '<div class="stage-header">';
            html += '<div>';
            html += '<div class="stage-title"><i class="fas fa-users mr-2"></i>' + app.localize('AllApprovers') + '</div>';
            html += '<div class="stage-type">' + app.localize('AllApproversActSimultaneously') + '</div>';
            html += '</div>';
            html += '</div>';

            html += '<div class="approvers-list">';

            definition.stages.forEach(function (stage) {
                stage.steps.forEach(function (step) {
                    var itemClass = 'approver-item';
                    var statusText = app.localize('Pending');

                    if (step.status === 1) {
                        itemClass += ' approved';
                        statusText = app.localize('Approved');
                        if (step.actionDate) {
                            statusText += ' ' + app.localize('On') + ' ' + moment(step.actionDate).format('MMM DD, YYYY');
                        }
                    } else if (step.status === 2) {
                        itemClass += ' rejected';
                        statusText = app.localize('Rejected');
                        if (step.actionDate) {
                            statusText += ' ' + app.localize('On') + ' ' + moment(step.actionDate).format('MMM DD, YYYY');
                        }
                    } else {
                        itemClass += ' pending';
                    }

                    html += '<div class="' + itemClass + '">';
                    html += generateAvatarHtml(step.userId, step.userName);
                    html += '<div class="approver-info">';
                    html += '<div class="approver-name">' + step.userName + '</div>';
                    html += '<div class="approver-status">' + statusText + '</div>';
                    html += '</div>';
                    html += '</div>';
                });
            });

            html += '</div>'; // approvers-list
            html += '</div>'; // workflow-stage

            return html;
        }

        /**
         * Generate preview for Serial workflow (FlowType = 2)
         */
        function generateSerialWorkflowPreview(definition) {
            if (!definition || !definition.stages || definition.stages.length === 0) {
                return '<div class="empty-state-large"><i class="fas fa-sitemap"></i><p>' + app.localize('NoWorkflowConfigured') + '</p></div>';
            }

            var html = '<div class="workflow-stage">';
            html += '<div class="stage-header">';
            html += '<div>';
            html += '<div class="stage-title"><i class="fas fa-arrow-right mr-2"></i>' + app.localize('ApprovalSequence') + '</div>';
            html += '<div class="stage-type">' + app.localize('ApproversActOneAfterAnother') + '</div>';
            html += '</div>';
            html += '</div>';

            html += '<div class="approvers-list">';

            var stepNumber = 1;
            definition.stages.forEach(function (stage) {
                stage.steps.forEach(function (step) {
                    var itemClass = 'approver-item';
                    var statusText = app.localize('Pending');

                    if (step.status === 1) {
                        itemClass += ' approved';
                        statusText = app.localize('Approved');
                        if (step.actionDate) {
                            statusText += ' ' + app.localize('On') + ' ' + moment(step.actionDate).format('MMM DD, YYYY');
                        }
                    } else if (step.status === 2) {
                        itemClass += ' rejected';
                        statusText = app.localize('Rejected');
                        if (step.actionDate) {
                            statusText += ' ' + app.localize('On') + ' ' + moment(step.actionDate).format('MMM DD, YYYY');
                        }
                    } else {
                        itemClass += ' pending';
                    }

                    html += '<div class="' + itemClass + '">';
                    html += '<div class="avatar avatar-initials" style="background-color: var(--pf-primary-color);">' + stepNumber + '</div>';
                    html += '<div class="approver-info">';
                    html += '<div class="approver-name">' + step.userName + '</div>';
                    html += '<div class="approver-status">' + statusText + '</div>';
                    html += '</div>';
                    html += '</div>';

                    stepNumber++;
                });
            });

            html += '</div>'; // approvers-list
            html += '</div>'; // workflow-stage

            return html;
        }

        /**
         * Load and display workflow for ALL FlowTypes (1=Parallel, 2=Serial, 3=Custom)
         */
        function loadWorkflow(projectFileId, flowType) {
            $('#customWorkflowSection').hide();
            $('#noWorkflowMessage').html('<i class="fas fa-spinner fa-spin fa-2x mb-3 d-block"></i>' + app.localize('LoadingWorkflow')).show();

            _projectFilesService.getWorkflowDefinition(parseInt(projectFileId))
                .done(function (workflowDef) {
                    if (workflowDef && workflowDef.stages && workflowDef.stages.length > 0) {
                        var diagram = '';

                        if (flowType === 3) {
                            diagram = generateWorkflowPreview(workflowDef, flowType);
                        } else if (flowType === 1) {
                            diagram = generateParallelWorkflowPreview(workflowDef);
                        } else if (flowType === 2) {
                            diagram = generateSerialWorkflowPreview(workflowDef);
                        } else {
                            diagram = '<div class="empty-state-large"><i class="fas fa-sitemap"></i><p>' + app.localize('NoWorkflowConfigured') + '</p></div>';
                        }

                        $('#customWorkflowDiagram').html(diagram);
                        $('#customWorkflowSection').show();
                        $('#noWorkflowMessage').hide();
                    } else {
                        $('#customWorkflowSection').hide();
                        $('#noWorkflowMessage').html('<div class="empty-state-large"><i class="fas fa-sitemap"></i><p>' + app.localize('NoWorkflowConfigured') + '</p></div>').show();
                    }
                })
                .fail(function (error) {
                    console.error('Failed to load workflow definition:', error);
                    $('#customWorkflowSection').hide();
                    $('#noWorkflowMessage').html('<div class="empty-state-large"><i class="fas fa-exclamation-triangle"></i><p>' + app.localize('NoWorkflowConfigured') + '</p></div>').show();
                });
        }

        /**
         * Load reminders for the current document
         */
        function loadReminders(projectFileId, moduleId) {
            _remindersService.getRemindersByRecordId(parseInt(projectFileId), moduleId)
                .done(function (reminders) {
                    displayReminders(reminders);
                })
                .fail(function () {
                    $('#reminder').html('<div class="empty-state"><i class="far fa-bell"></i><p>' + app.localize('NoRemindersFound') + '</p></div>');
                });
        }

        /**
         * Display reminders in the footer card
         */
        function displayReminders(reminders) {
            if (!reminders || reminders.length === 0) {
                $('#reminder').html('<div class="empty-state"><i class="far fa-bell"></i><p>' + app.localize('NoRemindersFound') + '</p></div>');
                return;
            }

            var html = '';
            reminders.forEach(function (reminder) {
                var reminderDate = moment(reminder.reminderDate).format('MMM DD, YYYY');
                var isPast = moment(reminder.reminderDate).isBefore(moment());
                var statusClass = isPast ? 'text-danger' : 'text-success';

                html += '<div class="reminder-item">';
                html += '<div>';
                html += '<i class="fas fa-bell ' + statusClass + ' mr-1"></i>';
                html += '<strong>' + reminderDate + '</strong><br/>';
                html += '<small class="text-muted">' + (reminder.message || '') + '</small>';
                html += '</div>';
                html += '<div>';
                html += '<a href="#" class="edit-reminder action-link mr-1" data-reminder-id="' + reminder.id + '" title="' + app.localize('Edit') + '">';
                html += '<i class="fas fa-edit"></i></a>';
                html += '<a href="#" class="delete-reminder action-link text-danger" data-reminder-id="' + reminder.id + '" title="' + app.localize('Delete') + '">';
                html += '<i class="fas fa-trash-alt"></i></a>';
                html += '</div>';
                html += '</div>';
            });

            $('#reminder').html(html);

            // Bind edit/delete handlers
            $('.edit-reminder').off('click').on('click', function (e) {
                e.preventDefault();
                var reminderId = $(this).data('reminder-id');
                editReminder(reminderId);
            });

            $('.delete-reminder').off('click').on('click', function (e) {
                e.preventDefault();
                var reminderId = $(this).data('reminder-id');
                deleteReminder(reminderId);
            });
        }

        /**
         * Open reminder modal to add new reminder
         */
        function addReminder(projectFileId, moduleId) {
            _reminderModal.open({
                recordId: projectFileId,
                moduleId: moduleId
            }, function () {
                loadReminders(projectFileId, moduleId);
            });
        }

        /**
         * Open reminder modal to edit existing reminder
         */
        function editReminder(reminderId) {
            _reminderModal.open({ id: reminderId }, function () {
                var projectFileId = $('input[name="id"]').val();
                var moduleId = 6;
                loadReminders(projectFileId, moduleId);
            });
        }

        /**
         * Delete a reminder
         */
        function deleteReminder(reminderId) {
            abp.message.confirm(
                app.localize('ReminderDeleteWarningMessage'),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _remindersService.delete({ id: reminderId })
                            .done(function () {
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                var projectFileId = $('input[name="id"]').val();
                                var moduleId = 6;
                                loadReminders(projectFileId, moduleId);
                            });
                    }
                }
            );
        }

        /**
         * Load activity history for the current document
         */
        function loadActivityHistory(projectFileId) {
            $('#activityHistoryBody').html('<tr><td colspan="4" class="text-center"><i class="fas fa-spinner fa-spin mr-2"></i>' + app.localize('Loading') + '</td></tr>');
            $('#activitySidebar').html('<div class="text-center text-muted py-4"><i class="fas fa-spinner fa-spin fa-2x mb-3 d-block"></i>' + app.localize('Loading') + '</div>');

            _projectFilesService.getProjectFileActivityHistory(parseInt(projectFileId))
                .done(function (activities) {
                    displayActivityHistory(activities);
                    displayActivitySidebar(activities);
                })
                .fail(function (error) {
                    console.error('Failed to load activity history:', error);
                    $('#activityHistoryBody').html('<tr><td colspan="4" class="text-center text-muted">' + app.localize('NoActivityHistory') + '</td></tr>');
                    $('#activitySidebar').html('<div class="empty-state"><i class="fas fa-history"></i><p>' + app.localize('NoActivityHistory') + '</p></div>');
                });
        }

        /**
         * Display activity history in the tab (table format)
         */
        function displayActivityHistory(activities) {
            if (!activities || activities.length === 0) {
                $('#activityHistoryBody').html('<tr><td colspan="4" class="text-center text-muted"><i class="fas fa-inbox fa-2x mb-2 d-block"></i>' + app.localize('NoActivityHistory') + '</td></tr>');
                return;
            }

            var html = '';
            activities.forEach(function (activity) {
                var activityDate = moment(activity.activityDate).format('MMM DD, YYYY HH:mm');
                var iconClass = 'fas ' + activity.icon;

                html += '<tr>';
                html += '<td><i class="' + iconClass + ' text-' + activity.colorClass + ' mr-2"></i>' + activityDate + '</td>';
                html += '<td>' + activity.userName + '</td>';
                html += '<td>' + activity.description;

                if (activity.stageName) {
                    html += ' <span class="pf-badge pf-badge-secondary ml-2">' + activity.stageName + '</span>';
                }

                html += '</td>';
                html += '<td>';

                if (activity.details) {
                    html += '<small class="text-muted">' + activity.details + '</small>';
                }

                html += '</td>';
                html += '</tr>';
            });

            $('#activityHistoryBody').html(html);
        }

        /**
         * Display activity history in the sidebar (compact card format for 25% width)
         */
        function displayActivitySidebar(activities) {
            if (!activities || activities.length === 0) {
                $('#activitySidebar').html('<div class="empty-state"><i class="fas fa-history"></i><p>' + app.localize('NoActivityHistory') + '</p></div>');
                return;
            }

            var recentActivities = activities.slice(0, 5);
            var html = '';

            recentActivities.forEach(function (activity) {
                var activityDate = moment(activity.activityDate).format('MMM DD');
                var activityTime = moment(activity.activityDate).format('HH:mm');
                var iconClass = 'fas ' + activity.icon;

                var activityClass = 'activity-item';
                if (activity.colorClass === 'success') {
                    activityClass += ' approved';
                } else if (activity.colorClass === 'danger') {
                    activityClass += ' rejected';
                } else if (activity.colorClass === 'warning') {
                    activityClass += ' updated';
                } else {
                    activityClass += ' created';
                }

                var iconBgClass = 'activity-icon';
                if (activity.colorClass === 'success') {
                    iconBgClass += ' success';
                } else if (activity.colorClass === 'danger') {
                    iconBgClass += ' danger';
                } else if (activity.colorClass === 'warning') {
                    iconBgClass += ' warning';
                }

                html += '<div class="' + activityClass + '">';
                html += '<div class="' + iconBgClass + '"><i class="' + iconClass + '"></i></div>';
                html += '<div class="activity-details">';
                html += '<div class="activity-user">' + activity.userName + '</div>';
                html += '<div class="activity-time">' + activityDate + ' ' + activityTime + '</div>';
                html += '<div class="activity-action">' + activity.description + '</div>';

                if (activity.stageName) {
                    html += '<span class="activity-stage-badge"><i class="fas fa-layer-group mr-1"></i>' + activity.stageName + '</span>';
                }

                html += '</div>';
                html += '</div>';
            });

            if (activities.length > 5) {
                html += '<div class="text-center mt-2">';
                html += '<a href="#" class="action-link" onclick="$(\'.pf-tab-btn[data-tab=history]\').click(); return false;">';
                html += '<i class="fas fa-list mr-1"></i>' + app.localize('ViewAll') + ' (' + activities.length + ')';
                html += '</a>';
                html += '</div>';
            }

            $('#activitySidebar').html(html);
        }

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

            // Initialize tabs
            initializeTabs();

            // Initialize date picker
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            // Initialize version history
            initializeVersionHistoryTable();

            // Load workflow for ALL FlowTypes (1=Parallel, 2=Serial, 3=Custom)
            var flowType = parseInt($('#flowType').val());
            var projectFileId = $('input[name="id"]').val();

            if (projectFileId && flowType >= 1 && flowType <= 3) {
                loadWorkflow(projectFileId, flowType);
            }

            // Load reminders
            var moduleId = 6; // Document Management module ID
            if (projectFileId) {
                loadReminders(projectFileId, moduleId);
            }

            // Load activity history
            if (projectFileId) {
                loadActivityHistory(projectFileId);
            }

            // Bind add reminder button click
            $('a.reminder').off('click').on('click', function (e) {
                e.preventDefault();
                var fileId = $(this).attr('id');
                addReminder(fileId, moduleId);
            });

            // Bind approval button click (Start Approval Workflow / View Approval Workflow)
            modal.find('.approval').off('click').on('click', function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var fileId = $(this).attr('id');
                _createOrEditModal1.open({ id: fileId });
            });

            // Event handler to open workflow modal after file save
            abp.event.on('app.ReloadProjectFileApproverModel', function (data) {
                _createOrEditModal1.open({ id: data.Id });
            });

            // Bind Resubmit for Approval button click
            $('#btnResubmitDocument').off('click').on('click', function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var projectFileId = $(this).data('project-file-id');

                abp.message.confirm(
                    app.localize('ResubmitForApprovalConfirmMessage', 'Are you sure you want to resubmit this document for approval? This will create a new version.'),
                    app.localize('ResubmitForApproval'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _createOrEditModal1.open({
                                id: projectFileId,
                                isResubmit: true
                            }, function () {
                                _modalManager.close();
                                abp.event.trigger('app.viewProjectFileModalSaved');
                            });
                        }
                    }
                );
            });

            // Bind Restore button click - restores a previous version to become the active file
            modal.find('.restore').off('click').on('click', function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var fileId = $(this).attr('id');

                abp.message.confirm(
                    app.localize('RestoreVersionConfirmMessage', 'Are you sure you want to restore this version? This will make it the active version.'),
                    app.localize('RestoreVersion'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            abp.ui.setBusy();

                            _projectFilesService.currentFile(parseInt(fileId))
                                .done(function (result) {
                                    abp.ui.clearBusy();
                                    abp.notify.success(app.localize('VersionRestoredSuccessfully', 'Version restored successfully'));

                                    // Close and reopen modal with the restored version
                                    _modalManager.close();
                                    abp.event.trigger('app.viewProjectFileModalSaved');
                                })
                                .fail(function (error) {
                                    abp.ui.clearBusy();
                                    abp.notify.error(app.localize('ErrorRestoringVersion', 'Error restoring version'));
                                    console.error('Failed to restore version:', error);
                                });
                        }
                    }
                );
            });

            // Bind Delete button click - deletes a version (only non-parent versions can be deleted)
            modal.find('.delete').off('click').on('click', function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var fileId = $(this).attr('id');

                abp.message.confirm(
                    app.localize('DeleteVersionConfirmMessage', 'Are you sure you want to delete this version? This action cannot be undone.'),
                    app.localize('DeleteVersion'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            abp.ui.setBusy();

                            _projectFilesService.delete({ id: parseInt(fileId) })
                                .done(function () {
                                    abp.ui.clearBusy();
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));

                                    // Close and refresh
                                    _modalManager.close();
                                    abp.event.trigger('app.viewProjectFileModalSaved');
                                })
                                .fail(function (error) {
                                    abp.ui.clearBusy();
                                    abp.notify.error(app.localize('ErrorDeletingVersion', 'Error deleting version'));
                                    console.error('Failed to delete version:', error);
                                });
                        }
                    }
                );
            });
        };

        this.save = function () {
            var $form = _modalManager.getModal().find('form[name=ProjectFileInformationsForm]');

            if (!$form.valid()) {
                return;
            }

            var projectFile = $form.serializeFormToObject();

            _modalManager.setBusy(true);

            _projectFilesService.updateViewModalData(projectFile)
                .done(function () {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    _modalManager.close();
                    abp.event.trigger('app.viewProjectFileModalSaved');
                })
                .always(function () {
                    _modalManager.setBusy(false);
                });
        };
    };
})(jQuery);
