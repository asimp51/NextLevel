/**
 * ProjectFileApprovalModal JavaScript
 * Handles document approval/rejection functionality
 * Supports all workflow types: Parallel (1), Serial (2), and Custom Workflow (3)
 */
(function ($) {
    app.modals.ProjectFileApprovalModal = function () {

        var _projectFileWorkflowsService = abp.services.app.projectFileWorkflows;
        var _projectFilesService = abp.services.app.projectFiles; // For Custom Workflows
        var _modalManager;
        var _$projectFileWorkflowInformationForm = null;

        /**
         * Initialize the approval modal
         */
        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();

            // NOTE: Don't find form here - it's in ViewComponent which loads asynchronously
            // Form will be found when button is clicked (after ViewComponent has loaded)

            // Approve Button Handler
            modal.find('#btnApprove').off('click').on('click', function () {
                handleApproval(1); // Status = 1 (Approved)
            });

            // Reject Button Handler
            modal.find('#btnReject').off('click').on('click', function () {
                handleApproval(2); // Status = 2 (Rejected)
            });
        };

        /**
         * Handle approval or rejection
         * @param {number} status - 1 for Approve, 2 for Reject
         */
        function handleApproval(status) {
            // Find form NOW (ViewComponent has loaded by the time user clicks button)
            var modal = _modalManager.getModal();
            _$projectFileWorkflowInformationForm = modal.find('form[name=ProjectFileWorkflowInformationsForm]');

            // Check if form exists
            if (_$projectFileWorkflowInformationForm.length === 0) {
                abp.message.error(app.localize('WorkflowFormNotFound'));
                return;
            }

            // Validate form
            if (!_$projectFileWorkflowInformationForm.valid()) {
                return;
            }

            var actionText = status === 1 ? app.localize('Approve') : app.localize('Reject');
            var confirmMessage = status === 1
                ? app.localize('AreYouSureYouWantToApproveThisDocument')
                : app.localize('AreYouSureYouWantToRejectThisDocument');

            abp.message.confirm(
                '',
                confirmMessage,
                function (isConfirmed) {
                    if (isConfirmed) {
                        submitApproval(status, actionText);
                    }
                }
            );
        }

        /**
         * Submit approval/rejection to backend
         * @param {number} status - 1 for Approve, 2 for Reject
         * @param {string} actionText - Text for notification
         */
        function submitApproval(status, actionText) {
            abp.ui.setBusy();

            // Get form data
            var formData = _$projectFileWorkflowInformationForm.serializeFormToObject();

            // Set status
            formData.status = status;

            // Handle file upload if present
            var fileInput = document.getElementById('fileinput');
            if (fileInput && fileInput.files.length > 0) {
                var file = fileInput.files[0];
                var reader = new FileReader();

                reader.onload = function (e) {
                    // Convert file to byte array
                    var arrayBuffer = e.target.result;
                    var bytes = new Uint8Array(arrayBuffer);
                    formData.bytes = Array.from(bytes);
                    formData.fileName = file.name;
                    formData.contentType = file.type || 'application/octet-stream';
                    var ext = file.name.lastIndexOf('.') > -1 ? file.name.substring(file.name.lastIndexOf('.')) : '';
                    formData.fileExtension = ext;

                    // Submit the approval
                    saveApproval(formData, actionText);
                };

                reader.readAsArrayBuffer(file);
            } else {
                // No file - submit directly
                saveApproval(formData, actionText);
            }
        }

        /**
         * Save the approval/rejection
         * Routes to correct backend method based on FlowType
         * @param {object} formData - Form data with status
         * @param {string} actionText - Action text for notification
         */
        function saveApproval(formData, actionText) {
            // Detect workflow type from form data
            var flowType = parseInt(formData.flow) || 1;

            if (flowType === 3) {
                // Custom Workflow - use ProcessCustomWorkflowStep method
                saveCustomWorkflowApproval(formData, actionText);
            } else {
                // Regular Workflow (Parallel or Serial) - use CreateOrEdit method
                saveRegularWorkflowApproval(formData, actionText);
            }
        }

        /**
         * Save approval for Regular Workflows (FlowType 1 and 2)
         * @param {object} formData - Form data with status
         * @param {string} actionText - Action text for notification
         */
        function saveRegularWorkflowApproval(formData, actionText) {
            _projectFileWorkflowsService.createOrEdit(formData)
                .done(function () {
                    abp.notify.success(app.localize('SavedSuccessfully'));
                    refreshViewComponents(formData.projectFileId);
                    _modalManager.close();
                    abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
                    abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: formData.projectFileId });
                })
                .fail(function (error) {
                    abp.message.error(error.message || app.localize('AnErrorOccurred'));
                })
                .always(function () {
                    abp.ui.clearBusy();
                });
        }

        /**
         * Save approval for Custom Workflows (FlowType 3)
         * Uses different backend method with different DTO structure
         * @param {object} formData - Form data with status
         * @param {string} actionText - Action text for notification
         */
        function saveCustomWorkflowApproval(formData, actionText) {
            // Build DTO for ProcessCustomWorkflowStep method
            var input = {
                workflowId: parseInt(formData.id),
                status: formData.status,
                comments: formData.comment || ''
            };

            // Include file attachment if present
            if (formData.bytes && formData.bytes.length > 0) {
                input.bytes = formData.bytes;
                input.fileName = formData.fileName || '';
                input.contentType = formData.contentType || 'application/octet-stream';
                input.fileExtension = formData.fileExtension || '';
            }

            _projectFilesService.processCustomWorkflowStep(input)
                .done(function () {
                    abp.notify.success(app.localize('SavedSuccessfully'));
                    refreshViewComponents(formData.projectFileId);
                    _modalManager.close();
                    abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
                    abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: formData.projectFileId });
                })
                .fail(function (error) {
                    abp.message.error(error.message || app.localize('AnErrorOccurred'));
                })
                .always(function () {
                    abp.ui.clearBusy();
                });
        }

        /**
         * Refresh ViewComponents after approval/rejection
         * @param {number} projectFileId - Project file ID
         */
        function refreshViewComponents(projectFileId) {
            // Refresh Decision Result ViewComponent
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/ProjectFiles/DecisionResultVC",
                data: { id: projectFileId },
                success: function (response) {
                    $("#DecisionResult").html(response);
                    $("#DecisionResult").show();
                }
            });

            // Refresh Resolution Result ViewComponent
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/ProjectFiles/ResolutionResultVC",
                data: { id: projectFileId },
                success: function (response) {
                    $("#ResolutionResult").html(response);
                }
            });

            // Refresh Workflow ViewComponent
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/ProjectFiles/WorkflowVC",
                data: { id: projectFileId },
                success: function (response) {
                    $("#Workflow").html(response);
                    // Hide form after approval/rejection
                    $("#formDiv").hide();
                }
            });
        }

    };
})(jQuery);
