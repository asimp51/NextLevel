(function ($) {
    app.modals.MOCApprovalReportModal = function () {

        var _projectFileWorkflowsService = abp.services.app.projectFileWorkflows;
        var _projectFilesService = abp.services.app.projectFiles;
        var _modalManager;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

            // Approve button
            modal.find('#btnApproveMOC').off('click').on('click', function () {
                handleApproval(1);
            });

            // Reject button
            modal.find('#btnRejectMOC').off('click').on('click', function () {
                handleApproval(2);
            });

            // Document view buttons
            modal.find('.btn-view-moc-file').off('click').on('click', function () {
                var url = $(this).data('url');
                var ext = $(this).data('ext');
                var viewUrl = abp.appPath + 'App/ManagementOfChanges/ViewFile?url=' + encodeURIComponent(url) + '&ext=' + encodeURIComponent(ext || '');
                window.open(viewUrl, '_blank');
            });
        };

        function handleApproval(status) {
            var modal = _modalManager.getModal();

            // Find the workflow form from the Workflow ViewComponent
            var _$form = modal.find('form[name=ProjectFileWorkflowInformationsForm]');

            if (_$form.length === 0) {
                abp.message.warn(app.localize('NoActiveWorkflowStepForYou'));
                return;
            }

            if (!_$form.valid()) {
                return;
            }

            var confirmMessage = status === 1
                ? app.localize('AreYouSureYouWantToApproveThisDocument')
                : app.localize('AreYouSureYouWantToRejectThisDocument');

            abp.message.confirm(
                '',
                confirmMessage,
                function (isConfirmed) {
                    if (isConfirmed) {
                        submitApproval(status, _$form);
                    }
                }
            );
        }

        function submitApproval(status, form) {
            abp.ui.setBusy();

            var formData = form.serializeFormToObject();
            formData.status = status;

            var flowType = parseInt(formData.flow) || 1;

            // Handle file upload
            var fileInput = document.getElementById('fileinput');
            if (fileInput && fileInput.files.length > 0) {
                var file = fileInput.files[0];
                var reader = new FileReader();

                reader.onload = function (e) {
                    var arrayBuffer = e.target.result;
                    var bytes = new Uint8Array(arrayBuffer);
                    formData.bytes = Array.from(bytes);
                    formData.fileName = file.name;
                    formData.contentType = file.type || 'application/octet-stream';
                    var dotIndex = file.name.lastIndexOf('.');
                    formData.fileExtension = dotIndex >= 0 ? file.name.substring(dotIndex) : '';
                    saveApproval(formData, flowType);
                };

                reader.readAsArrayBuffer(file);
            } else {
                saveApproval(formData, flowType);
            }
        }

        function saveApproval(formData, flowType) {
            if (flowType === 3) {
                // Custom Workflow
                var input = {
                    workflowId: parseInt(formData.id),
                    status: formData.status,
                    comments: formData.comment || '',
                    bytes: formData.bytes || null,
                    fileName: formData.fileName || null,
                    contentType: formData.contentType || null,
                    fileExtension: formData.fileExtension || null
                };

                _projectFilesService.processCustomWorkflowStep(input)
                    .done(function () {
                        onSuccess(formData);
                    })
                    .fail(function (error) {
                        abp.message.error(error.message || app.localize('AnErrorOccurred'));
                    })
                    .always(function () {
                        abp.ui.clearBusy();
                    });
            } else {
                // Regular Workflow (Parallel or Serial)
                _projectFileWorkflowsService.createOrEdit(formData)
                    .done(function () {
                        onSuccess(formData);
                    })
                    .fail(function (error) {
                        abp.message.error(error.message || app.localize('AnErrorOccurred'));
                    })
                    .always(function () {
                        abp.ui.clearBusy();
                    });
            }
        }

        function onSuccess(formData) {
            abp.notify.success(app.localize('SavedSuccessfully'));
            _modalManager.close();
            abp.event.trigger('app.mocApprovalProcessed');
            abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
            abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: formData.projectFileId });
        }

    };
})(jQuery);
