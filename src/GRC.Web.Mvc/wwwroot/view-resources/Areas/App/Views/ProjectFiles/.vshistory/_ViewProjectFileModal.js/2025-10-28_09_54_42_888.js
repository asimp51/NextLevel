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

        /**
         * Initialize version history DataTable (only once)
         */
        function initializeVersionHistoryTable() {
            var table = document.querySelector('#FileHistoryVersion');

            // Check if table exists and not already initialized
            if (!table || $.fn.DataTable.isDataTable(table)) {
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
                conditionalPaging: true
            };

            $(table).dataTable(filesListOptions);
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
                    '<span class="badge badge-primary"><i class="fa fa-users"></i> Parallel</span>' :
                    '<span class="badge badge-secondary"><i class="fa fa-user"></i> Serial</span>';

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
         * Load and display custom workflow if exists
         */
        function loadCustomWorkflow(projectFileId) {
            _projectFilesService.getWorkflowDefinition(parseInt(projectFileId))
                .done(function (workflowDef) {
                    if (workflowDef && workflowDef.flowType === 3) {
                        var diagram = generateWorkflowPreview(workflowDef);
                        $('#customWorkflowDiagram').html(diagram);
                        $('#customWorkflowSection').show();
                        $('#noWorkflowMessage').hide();
                    } else {
                        $('#customWorkflowSection').hide();
                        $('#noWorkflowMessage').html('<p class="text-muted">' + app.localize('NoWorkflowConfigured') + '</p>');
                    }
                })
                .fail(function() {
                    // Silently fail - workflow may not exist for older documents
                    $('#customWorkflowSection').hide();
                    $('#noWorkflowMessage').html('<p class="text-muted">' + app.localize('NoWorkflowConfigured') + '</p>');
                });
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
                                var moduleId = 1; // Document Management module ID
                                loadReminders(projectFileId, moduleId);
                            });
                    }
                }
            );
        }

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();

            // Initialize date picker
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            // Initialize version history table
            initializeVersionHistoryTable();

            // Load custom workflow if FlowType = 3
            var flowType = parseInt($('#flowType').val());
            var projectFileId = $('input[name="id"]').val();

            if (flowType === 3 && projectFileId) {
                loadCustomWorkflow(projectFileId);
            }

            // Load reminders
            var moduleId = 1; // Document Management module ID (adjust as needed)
            if (projectFileId) {
                loadReminders(projectFileId, moduleId);
            }

            // Bind add reminder button click
            $('a.reminder').click(function(e) {
                e.preventDefault();
                var fileId = $(this).attr('id');
                addReminder(fileId, moduleId);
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
