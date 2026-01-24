/**
 * ViewProjectFileModal JavaScript
 * Handles document viewing, version history, workflow display, and reminders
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
         * Initialize version history DataTable (handles duplicate table IDs)
         */
        function initializeVersionHistoryTable() {
            // Note: There are multiple tables with id="FileHistoryVersion" in the view
            // Find all tables and initialize each one separately
            var tables = $('table#FileHistoryVersion');

            if (tables.length === 0) {
                console.warn('No FileHistoryVersion tables found');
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
                    emptyTable: `<div class="d-flex flex-column flex-center">
                                    <img src="${abp.appPath}wwwroot/Images/5.png" class="mw-400px" />
                                    <div class="fs-1 fw-bolder text-dark mb-4">No items found.</div>
                                    <div class="fs-6">Start creating new folders or uploading a new file!</div>
                                </div>`
                },
                conditionalPaging: true,
                'retrieve': true
            };

            // Initialize each table only if not already initialized
            tables.each(function() {
                if (!$.fn.DataTable.isDataTable(this)) {
                    try {
                        $(this).dataTable(filesListOptions);
                    } catch (error) {
                        console.error('Failed to initialize DataTable for FileHistoryVersion:', error);
                    }
                }
            });
        }

        /**
         * Generate workflow preview diagram (reuse from CreateOrEditModal)
         */
        function generateWorkflowPreview(definition) {
            if (!definition || !definition.stages || definition.stages.length === 0) {
                return '<p class="text-muted text-center">' + app.localize('NoWorkflowConfigured') + '</p>';
            }

            var workflowTypeNames = {
                1: 'Approval',
                2: 'Acknowledgement',
                3: 'Review',
                4: 'ESign',
                5: 'DocuSign',
                6: 'EID'
            };

            var previewHtml = '<div class="alert alert-info">';
            previewHtml += '<div class="mb-2"><strong>' + app.localize('WorkflowType') + ':</strong> ' +
                          app.localize(workflowTypeNames[definition.workflowType] || 'Approval') + '</div>';
            previewHtml += '<div class="workflow-diagram">';

            definition.stages.forEach(function (stage, index) {
                var executionMode = stage.isParallelStage ?
                    '<span class="badge1 badge-primary"><i class="fa fa-users"></i> Parallel</span>' :
                    '<span class="badge1 badge-secondary"><i class="fa fa-user"></i> Serial</span>';

                previewHtml += '<div class="workflow-stage mb-3 p-3 border rounded">';
                previewHtml += '<h5 class="text-primary">' +
                              '<i class="fa fa-layer-group"></i> Stage ' + stage.stageNumber + ': ' +
                              stage.stageName + ' ' + executionMode + '</h5>';
                previewHtml += '<ul class="list-unstyled ml-3">';

                stage.steps.forEach(function (step, stepIndex) {
                    var icon = stage.isParallelStage ?
                               '<i class="fa fa-circle text-success"></i>' :
                               '<i class="fa fa-arrow-right text-info"></i>';
                    previewHtml += '<li class="mb-1">' + icon + ' ' + step.userName + '</li>';
                });

                previewHtml += '</ul>';
                previewHtml += '</div>';

                // Add arrow between stages
                if (index < definition.stages.length - 1) {
                    previewHtml += '<div class="text-center mb-2"><i class="fa fa-arrow-down fa-2x text-muted"></i></div>';
                }
            });

            previewHtml += '</div></div>';
            return previewHtml;
        }

        /**
         * Load and display workflow for ALL FlowTypes (1=Parallel, 2=Serial, 3=Custom)
         */
        function loadWorkflow(projectFileId, flowType) {
            // Show loading state
            $('#customWorkflowSection').hide();
            $('#noWorkflowMessage').html('<p class="text-muted"><i class="fa fa-spinner fa-spin mr-2"></i>' + app.localize('LoadingWorkflow') + '</p>').show();

            _projectFilesService.getWorkflowDefinition(parseInt(projectFileId))
                .done(function (workflowDef) {
                    if (workflowDef && workflowDef.stages && workflowDef.stages.length > 0) {
                        var diagram = '';

                        // Generate different diagrams based on FlowType
                        if (flowType === 3) {
                            // Custom workflow with stages
                            diagram = generateWorkflowPreview(workflowDef);
                        } else if (flowType === 1) {
                            // Parallel workflow - all users act simultaneously
                            diagram = generateParallelWorkflowPreview(workflowDef);
                        } else if (flowType === 2) {
                            // Serial workflow - users act one after another
                            diagram = generateSerialWorkflowPreview(workflowDef);
                        } else {
                            diagram = '<p class="text-muted">' + app.localize('NoWorkflowConfigured') + '</p>';
                        }

                        $('#customWorkflowDiagram').html(diagram);
                        $('#customWorkflowSection').show();
                        $('#noWorkflowMessage').hide();
                    } else {
                        $('#customWorkflowSection').hide();
                        $('#noWorkflowMessage').html('<p class="text-muted">' + app.localize('NoWorkflowConfigured') + '</p>').show();
                    }
                })
                .fail(function(error) {
                    console.error('Failed to load workflow definition:', error);
                    $('#customWorkflowSection').hide();
                    $('#noWorkflowMessage').html('<p class="text-muted">' + app.localize('NoWorkflowConfigured') + '</p>').show();
                });
        }

        /**
         * Generate preview for Parallel workflow (FlowType = 1)
         */
        function generateParallelWorkflowPreview(definition) {
            var html = '<div class="alert alert-info">';
            html += '<div class="mb-2"><strong><i class="fa fa-users mr-2"></i>' + app.localize('ParallelWorkflow') + '</strong></div>';
            html += '<p class="small text-muted">' + app.localize('ParallelWorkflowDescription', 'All approvers can act simultaneously') + '</p>';
            html += '<ul class="list-unstyled ml-3">';

            // Get all users from all stages
            definition.stages.forEach(function(stage) {
                stage.steps.forEach(function(step) {
                    var statusIcon = '';
                    if (step.status === 1) {
                        statusIcon = '<i class="fa fa-check-circle text-success mr-2"></i>';
                    } else if (step.status === 2) {
                        statusIcon = '<i class="fa fa-times-circle text-danger mr-2"></i>';
                    } else {
                        statusIcon = '<i class="fa fa-circle text-muted mr-2"></i>';
                    }
                    html += '<li class="mb-1">' + statusIcon + step.userName + '</li>';
                });
            });

            html += '</ul></div>';
            return html;
        }

        /**
         * Generate preview for Serial workflow (FlowType = 2)
         */
        function generateSerialWorkflowPreview(definition) {
            var html = '<div class="alert alert-info">';
            html += '<div class="mb-2"><strong><i class="fa fa-arrow-right mr-2"></i>' + app.localize('SerialWorkflow') + '</strong></div>';
            html += '<p class="small text-muted">' + app.localize('SerialWorkflowDescription', 'Approvers act one after another in order') + '</p>';
            html += '<ol class="ml-3">';

            // Get all users from all stages in order
            definition.stages.forEach(function(stage) {
                stage.steps.forEach(function(step) {
                    var statusIcon = '';
                    var statusBadge = '';
                    if (step.status === 1) {
                        statusIcon = '<i class="fa fa-check-circle text-success mr-2"></i>';
                        statusBadge = '<span class="badge1 badge-success ml-2">' + app.localize('Approved') + '</span>';
                    } else if (step.status === 2) {
                        statusIcon = '<i class="fa fa-times-circle text-danger mr-2"></i>';
                        statusBadge = '<span class="badge1 badge-danger ml-2">' + app.localize('Rejected') + '</span>';
                    } else {
                        statusIcon = '<i class="fa fa-circle text-muted mr-2"></i>';
                        statusBadge = '<span class="badge1 badge-secondary ml-2">' + app.localize('Pending') + '</span>';
                    }
                    html += '<li class="mb-2">' + statusIcon + step.userName + statusBadge + '</li>';
                });
            });

            html += '</ol></div>';
            return html;
        }

        /**
         * Load reminders for the current document
         */
        function loadReminders(projectFileId, moduleId) {
            _remindersService.getRemindersByRecordId(parseInt(projectFileId), moduleId)
                .done(function(reminders) {
                    displayReminders(reminders);
                })
                .fail(function() {
                    $('#reminder').html('<p class="text-muted"><small>' + app.localize('NoRemindersFound') + '</small></p>');
                });
        }

        /**
         * Display reminders in the sidebar
         */
        function displayReminders(reminders) {
            if (!reminders || reminders.length === 0) {
                $('#reminder').html('<p class="text-muted"><small>' + app.localize('NoRemindersFound') + '</small></p>');
                return;
            }

            var html = '<ul class="list-unstyled">';
            reminders.forEach(function(reminder) {
                var reminderDate = moment(reminder.reminderDate).format('MMM DD, YYYY');
                var isPast = moment(reminder.reminderDate).isBefore(moment());
                var statusClass = isPast ? 'text-danger' : 'text-success';

                html += '<li class="mb-2">';
                html += '<div class="d-flex justify-content-between align-items-start">';
                html += '<div>';
                html += '<i class="fas fa-bell ' + statusClass + ' mr-1"></i>';
                html += '<small><strong>' + reminderDate + '</strong></small><br/>';
                html += '<small class="text-muted">' + (reminder.message || '') + '</small>';
                html += '</div>';
                html += '<div>';
                html += '<a href="#" class="edit-reminder text-primary mr-1" data-reminder-id="' + reminder.id + '" title="' + app.localize('Edit') + '">';
                html += '<i class="fas fa-edit"></i></a>';
                html += '<a href="#" class="delete-reminder text-danger" data-reminder-id="' + reminder.id + '" title="' + app.localize('Delete') + '">';
                html += '<i class="fas fa-trash-alt"></i></a>';
                html += '</div>';
                html += '</div>';
                html += '</li>';
            });
            html += '</ul>';

            $('#reminder').html(html);

            // Bind edit/delete handlers
            $('.edit-reminder').click(function(e) {
                e.preventDefault();
                var reminderId = $(this).data('reminder-id');
                editReminder(reminderId);
            });

            $('.delete-reminder').click(function(e) {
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
            }, function() {
                // Reload reminders after save
                loadReminders(projectFileId, moduleId);
            });
        }

        /**
         * Open reminder modal to edit existing reminder
         */
        function editReminder(reminderId) {
            _reminderModal.open({ id: reminderId }, function() {
                var projectFileId = $('input[name="id"]').val();
                var moduleId = 6; // Document Management module ID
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
                function(isConfirmed) {
                    if (isConfirmed) {
                        _remindersService.delete({ id: reminderId })
                            .done(function() {
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                var projectFileId = $('input[name="id"]').val();
                                var moduleId = 6; // Document Management module ID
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
            // Show loading state
            $('#activityHistoryBody').html('<tr><td colspan="4" class="text-center"><i class="fa fa-spinner fa-spin mr-2"></i>' + app.localize('Loading') + '</td></tr>');
            $('#activitySidebar').html('<p class="text-center text-muted"><i class="fa fa-spinner fa-spin mr-2"></i>' + app.localize('Loading') + '</p>');

            _projectFilesService.getProjectFileActivityHistory(parseInt(projectFileId))
                .done(function(activities) {
                    displayActivityHistory(activities);
                    displayActivitySidebar(activities);
                })
                .fail(function(error) {
                    console.error('Failed to load activity history:', error);
                    $('#activityHistoryBody').html('<tr><td colspan="4" class="text-center text-muted">' + app.localize('NoActivityHistory') + '</td></tr>');
                    $('#activitySidebar').html('<p class="text-muted"><small>' + app.localize('NoActivityHistory') + '</small></p>');
                });
        }

        /**
         * Display activity history in the tab (table format)
         */
        function displayActivityHistory(activities) {
            if (!activities || activities.length === 0) {
                $('#activityHistoryBody').html('<tr><td colspan="4" class="text-center text-muted">' + app.localize('NoActivityHistory') + '</td></tr>');
                return;
            }

            var html = '';
            activities.forEach(function(activity) {
                var activityDate = moment(activity.activityDate).format('MMM DD, YYYY HH:mm');
                var iconClass = 'fa ' + activity.icon + ' text-' + activity.colorClass;

                html += '<tr>';
                html += '<td><i class="' + iconClass + ' mr-2"></i>' + activityDate + '</td>';
                html += '<td>' + activity.userName + '</td>';
                html += '<td>' + activity.description;

                // Add stage info for workflow actions
                if (activity.stageName) {
                    html += ' <span class="badge1 badge-secondary ml-2">' + activity.stageName + '</span>';
                }

                html += '</td>';
                html += '<td>';

                // Show details if available
                if (activity.details) {
                    html += '<small class="text-muted">' + activity.details + '</small>';
                }

                html += '</td>';
                html += '</tr>';
            });

            $('#activityHistoryBody').html(html);
        }

        /**
         * Display activity history in the sidebar (clean card format)
         */
        function displayActivitySidebar(activities) {
            if (!activities || activities.length === 0) {
                $('#activitySidebar').html('<p class="text-muted"><small>' + app.localize('NoActivityHistory') + '</small></p>');
                return;
            }

            // Show only the last 5 activities in sidebar
            var recentActivities = activities.slice(0, 5);

            var html = '<div class="activity-sidebar-list">';

            recentActivities.forEach(function(activity, index) {
                var activityDate = moment(activity.activityDate).format('MMM DD, YYYY');
                var activityTime = moment(activity.activityDate).format('HH:mm');
                var iconClass = 'fa ' + activity.icon;
                var colorClass = activity.colorClass;
                var bgColorClass = 'bg-' + colorClass;

                // Determine activity badge color and icon background
                var badgeClass = 'badge badge-' + colorClass;

                html += '<div class="card mb-2 shadow-sm">';
                html += '<div class="card-body p-2">';

                // Header with icon and date
                html += '<div class="d-flex align-items-start mb-1">';
                html += '<div class="flex-shrink-0 mr-2">';
                html += '<span class="' + badgeClass + ' badge-pill p-2">';
                html += '<i class="' + iconClass + '"></i>';
                html += '</span>';
                html += '</div>';
                html += '<div class="flex-grow-1">';
                html += '<div class="d-flex justify-content-between align-items-center">';
                html += '<strong class="mb-0" style="font-size: 0.85rem;">' + activity.userName + '</strong>';
                html += '<small class="text-muted ml-2">' + activityTime + '</small>';
                html += '</div>';
                html += '<small class="text-muted d-block mb-1">' + activityDate + '</small>';
                html += '</div>';
                html += '</div>';

                // Activity description
                html += '<div class="pl-4">';
                html += '<div class="mb-1">';
                html += '<small><strong>' + activity.description + '</strong></small>';
                html += '</div>';

                // Details if available (truncate long details)
                if (activity.details) {
                    var details = activity.details;
                    if (details.length > 80) {
                        details = details.substring(0, 80) + '...';
                    }
                    html += '<small class="text-muted d-block" style="font-size: 0.75rem;">';
                    html += '<i class="fa fa-quote-left mr-1" style="font-size: 0.6rem;"></i>';
                    html += details;
                    html += '</small>';
                }

                // Stage badge if available
                if (activity.stageName) {
                    html += '<span class="badge1 badge-secondary mt-1" style="font-size: 0.7rem;">';
                    html += '<i class="fa fa-layer-group mr-1"></i>' + activity.stageName;
                    html += '</span>';
                }

                html += '</div>';
                html += '</div>';
                html += '</div>';
            });

            html += '</div>';

            // Add "View All" link
            html += '<div class="text-center mt-2">';
            html += '<a href="#" class="text-primary" onclick="$(\'#activity-tab\').click(); return false;">';
            html += '<small><i class="fa fa-list mr-1"></i>' + app.localize('ViewAllActivities', 'View All Activities') + '</small>';
            html += '</a>';
            html += '</div>';

            $('#activitySidebar').html(html);
        }


        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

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
            $('a.reminder').click(function(e) {
                e.preventDefault();
                var fileId = $(this).attr('id');
                addReminder(fileId, moduleId);
            });

            // Bind approval button click (Start Approval Workflow / View Approval Workflow)
            modal.find('.approval').off('click').on('click', function(e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var fileId = $(this).attr('id');
                _createOrEditModal1.open({ id: fileId });
            });

            // Event handler to open workflow modal after file save
            abp.event.on('app.ReloadProjectFileApproverModel', function (data) {
                debugger;
                // Open the workflow modal to setup approvers
                _createOrEditModal1.open({ id: data.Id });
            });

            // Bind Resubmit for Approval button click
            $('#btnResubmitDocument').off('click').on('click', function(e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var projectFileId = $(this).data('project-file-id');

                abp.message.confirm(
                    app.localize('ResubmitForApprovalConfirmMessage', 'Are you sure you want to resubmit this document for approval? This will create a new version.'),
                    app.localize('ResubmitForApproval'),
                    function(isConfirmed) {
                        if (isConfirmed) {
                            // Open the edit modal with resubmit flag
                            _createOrEditModal1.open({
                                id: projectFileId,
                                isResubmit: true
                            }, function() {
                                // Close the current modal after resubmission
                                _modalManager.close();
                                abp.event.trigger('app.viewProjectFileModalSaved');
                            });
                        }
                    }
                );
            });
        };

        this.save = function () {
            // Save functionality if needed for editable fields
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
