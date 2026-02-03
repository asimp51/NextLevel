(function ($) {
    app.modals.CreateOrEditInspectionModal = function () {

        var _inspectionsService = abp.services.app.inspections;

        var _modalManager;
        var _$inspectionInformationForm = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();

            // Initialize flatpickr for datetime field
            flatpickr(modal.find('#Inspection_Date')[0], {
                enableTime: true,
                dateFormat: 'd-m-Y H:i',
                time_24hr: true,
                allowInput: true
            });

            _$inspectionInformationForm = _modalManager.getModal().find('form[name=InspectionInformationsForm]');
            _$inspectionInformationForm.validate();

            // Initialize Select2 dropdowns
            $("#organizationUnitId, #inspectionTypeId, #inspectionLocationId").select2();

            // Initialize Select2 with tagging for InternalUser
            $("#Inspection_InternalUser").select2({
                tags: true,
                tokenSeparators: [','],
                createTag: function (params) {
                    var term = params.term;
                    var $element = $(this.$element); // Get the current Select2 element
                    var elementId = $element.attr('id'); // Get the ID of the Select2 element
                    // Check if the term contains an '@' symbol
                    if (term.indexOf('@') !== -1) {
                        // Remove the '@' symbol from the term
                        var cleanTerm = term.replace('@', '');

                        // Get the select2 element's ID
                        // Check if the term already exists in the options of the current select2 element
                        var exists = false;
                        $("#" + elementId + " option").each(function () {
                            if ($.trim($(this).text()) === cleanTerm) {
                                exists = true; return false; // Exit the loop
                            }
                        }); // Return null if the term already exists to avoid duplication
                        if (exists) { return null; }
                        // Return the cleaned term as the new tag
                        return {
                            id: cleanTerm,
                            text: cleanTerm
                        };
                    }

                    // Return null to disable tag creation if '@' is not present
                    return null;
                }
            });

            // Add pre-selected tags to Select2
            if (typeof preselectedInternalUsers !== 'undefined' && preselectedInternalUsers != null) {
                preselectedInternalUsers.forEach(function (tag) {
                    var option = new Option(tag, tag, true, true);
                    $('#Inspection_InternalUser').append(option).trigger('change');
                });
            }

            // Remove duplicates on select
            $("#Inspection_InternalUser").on("select2:select", function (e) {
                removeDuplicates(this);
            });

            // File upload disabled - commented out
            // if (typeof inspectionId !== 'undefined' && inspectionId !== null) {
            //     setupInspectionFileUpload(inspectionId);
            //     initializeDeleteFileButtons(inspectionId);
            // }
        };

        function removeDuplicates(selectElement) {
            var selectedOptions = []; $(selectElement).find('option').each(function () {
                var optionText = $.trim($(this).text()).toLowerCase(); if (selectedOptions.indexOf(optionText) > -1) {
                    $(this).remove(); // Remove the duplicate option
                } else {
                    selectedOptions.push(optionText); // Add to the list of selected options
                }
            });
        }

        /* File upload functions - Hidden
        function setupInspectionFileUpload(inspectionId) {
            var $area = $('#inspectionUploadArea');
            var $input = $('#inspectionFileInput');

            if (!$area.length) return;

            // Prevent recursion: stop click bubbling from input to area
            $input.on('click', function (e) {
                e.stopPropagation();
            });

            // Click on area opens file browser
            $area.on('click', function () {
                $input.click();
            });

            // Drag and drop handlers
            $area.on('dragover', function (e) {
                e.preventDefault();
                $area.addClass('highlight');
            });

            $area.on('dragleave', function () {
                $area.removeClass('highlight');
            });

            $area.on('drop', function (e) {
                e.preventDefault();
                $area.removeClass('highlight');
                var files = Array.from(e.originalEvent.dataTransfer.files);
                uploadFiles(files, inspectionId);
            });

            // File input change handler
            $input.on('change', function () {
                var files = Array.from(this.files);
                uploadFiles(files, inspectionId);
                // Clear the input so the same file can be selected again
                $input.val('');
            });
        }

        function uploadFiles(files, inspectionId) {
            if (!files || files.length === 0) return;

            var MAX_SIZE = 50 * 1024 * 1024; // 50MB
            var validFiles = [];

            files.forEach(function (file) {
                if (!isValidFileType(file)) {
                    abp.notify.warn(app.localize('FileTypeNotAllowed') || 'File type not allowed: ' + file.name);
                    return;
                }
                if (file.size > MAX_SIZE) {
                    abp.notify.warn(app.localize('FileTooLarge') || 'File too large (max 50MB): ' + file.name);
                    return;
                }
                validFiles.push(file);
            });

            // Upload each valid file
            validFiles.forEach(function (file) {
                uploadSingleFile(file, inspectionId);
            });
        }

        function uploadSingleFile(file, inspectionId) {
            var formData = new FormData();
            formData.append('file', file);

            // Show file preview immediately (like MOC pattern)
            var tempFileId = 'temp_' + Date.now() + '_' + Math.random().toString(36).substr(2, 9);
            displayPendingFile(file, tempFileId);

            abp.ui.setBusy('#inspectionUploadArea');

            $.ajax({
                url: abp.appPath + 'App/Inspections/UploadInspectionFile?inspectionId=' + inspectionId,
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (response) {
                    abp.ui.clearBusy('#inspectionUploadArea');
                    // Remove temp preview
                    $('#' + tempFileId).remove();

                    if (response.success) {
                        abp.notify.success(app.localize('FileUploadedSuccessfully') || 'File uploaded successfully');
                        // Refresh to get the actual file from server
                        refreshInspectionFiles(inspectionId);
                    } else {
                        abp.notify.error(response.message || app.localize('FileUploadFailed'));
                    }
                },
                error: function () {
                    abp.ui.clearBusy('#inspectionUploadArea');
                    // Remove temp preview on error
                    $('#' + tempFileId).remove();
                    abp.notify.error(app.localize('FileUploadFailed') || 'File upload failed');
                }
            });
        }

        // Display a pending file preview (before upload completes)
        function displayPendingFile(file, fileId) {
            var $container = $('#inspectionFilesList');
            var iconClass = getFileIconClass('.' + file.name.toLowerCase().split('.').pop());
            var isImage = file.type.startsWith('image/');
            var fileName = file.name;
            var displayName = fileName.length > 20 ? fileName.substring(0, 17) + '...' : fileName;

            var previewHtml = isImage
                ? '<img src="' + URL.createObjectURL(file) + '" alt="' + fileName + '" />'
                : '<i class="' + iconClass + '"></i>';

            var fileHtml =
                '<div class="file-item uploading" id="' + fileId + '">' +
                    '<div class="upload-indicator"><i class="fas fa-spinner fa-spin"></i></div>' +
                    '<div class="file-preview">' + previewHtml + '</div>' +
                    '<span class="file-name" title="' + fileName + '">' + displayName + '</span>' +
                '</div>';

            // Hide no files message
            $('#noFilesMessage').hide();

            $container.append(fileHtml);
        }

        function isValidFileType(file) {
            var allowedExtensions = {
                'pdf': true, 'doc': true, 'docx': true,
                'xls': true, 'xlsx': true, 'ppt': true, 'pptx': true,
                'jpg': true, 'jpeg': true, 'png': true, 'gif': true,
                'txt': true, 'zip': true, 'rar': true
            };
            var extension = file.name.toLowerCase().split('.').pop();
            return allowedExtensions[extension] === true;
        }

        function initializeDeleteFileButtons(inspectionId) {
            $(document).off('click', '.btn-delete-file').on('click', '.btn-delete-file', function (e) {
                e.preventDefault();
                var $btn = $(this);
                var fileName = $btn.data('filename');

                abp.message.confirm(
                    app.localize('AreYouSureYouWantToDeleteThisFile') || 'Are you sure you want to delete this file?',
                    app.localize('AreYouSure') || 'Are you sure?',
                    function (isConfirmed) {
                        if (isConfirmed) {
                            abp.ui.setBusy();
                            $.ajax({
                                url: abp.appPath + 'App/Inspections/DeleteInspectionFile',
                                type: 'POST',
                                data: {
                                    inspectionId: inspectionId,
                                    fileName: fileName
                                },
                                success: function (response) {
                                    abp.ui.clearBusy();
                                    if (response.success) {
                                        abp.notify.success(app.localize('FileDeletedSuccessfully') || 'File deleted successfully');
                                        refreshInspectionFiles(inspectionId);
                                    } else {
                                        abp.notify.error(response.message || app.localize('ErrorDeletingFile'));
                                    }
                                },
                                error: function () {
                                    abp.ui.clearBusy();
                                    abp.notify.error(app.localize('ErrorDeletingFile') || 'Error deleting file');
                                }
                            });
                        }
                    }
                );
            });
        }

        function refreshInspectionFiles(inspectionId) {
            $.ajax({
                url: abp.appPath + 'App/Inspections/GetInspectionFiles',
                type: 'GET',
                data: { inspectionId: inspectionId },
                success: function (response) {
                    console.log('GetInspectionFiles response:', response);
                    if (response.success) {
                        renderInspectionFiles(response.files);
                    } else {
                        console.error('Failed to get inspection files:', response.message);
                    }
                },
                error: function (xhr, status, error) {
                    console.error('Error fetching inspection files:', error);
                }
            });
        }

        function renderInspectionFiles(files) {
            var $container = $('#inspectionFilesList');
            $container.empty();

            if (!files || files.length === 0) {
                $('#noFilesMessage').show();
                return;
            }

            $('#noFilesMessage').hide();

            files.forEach(function (file) {
                // Handle both camelCase and PascalCase property names
                var ext = (file.fileExtension || file.FileExtension || '').toLowerCase();
                var fileName = file.fileName || file.FileName || '';
                var blobUrl = file.blobUrl || file.BlobUrl || '';

                var isImage = ['.jpg', '.jpeg', '.png', '.gif', '.bmp', '.webp'].indexOf(ext) !== -1;
                var iconClass = getFileIconClass(ext);
                var displayName = fileName.length > 20 ? fileName.substring(0, 17) + '...' : fileName;

                var previewHtml = isImage
                    ? '<img src="' + blobUrl + '" alt="' + fileName + '" />'
                    : '<i class="' + iconClass + '"></i>';

                var fileHtml =
                    '<div class="file-item" data-url="' + blobUrl + '" data-filename="' + fileName + '">' +
                        '<div class="dropdown">' +
                            '<button class="btn dropdown-toggle" type="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">⋮</button>' +
                            '<div class="dropdown-menu dropdown-menu-right">' +
                                '<a class="dropdown-item" href="' + blobUrl + '" target="_blank"><i class="fas fa-eye mr-2"></i>' + (app.localize('View') || 'View') + '</a>' +
                                '<a class="dropdown-item" href="' + blobUrl + '" download><i class="fas fa-download mr-2"></i>' + (app.localize('Download') || 'Download') + '</a>' +
                                '<div class="dropdown-divider"></div>' +
                                '<a href="#" class="dropdown-item text-danger btn-delete-file" data-filename="' + fileName + '"><i class="fas fa-trash-alt mr-2"></i>' + (app.localize('Delete') || 'Delete') + '</a>' +
                            '</div>' +
                        '</div>' +
                        '<div class="file-preview">' + previewHtml + '</div>' +
                        '<span class="file-name" title="' + fileName + '">' + displayName + '</span>' +
                    '</div>';

                $container.append(fileHtml);
            });
        }

        function getFileIconClass(ext) {
            switch (ext) {
                case '.pdf': return 'fas fa-file-pdf text-danger';
                case '.doc':
                case '.docx': return 'fas fa-file-word text-primary';
                case '.xls':
                case '.xlsx': return 'fas fa-file-excel text-success';
                case '.ppt':
                case '.pptx': return 'fas fa-file-powerpoint text-warning';
                case '.txt': return 'fas fa-file-alt text-muted';
                case '.zip':
                case '.rar': return 'fas fa-file-archive text-info';
                case '.jpg':
                case '.jpeg':
                case '.png':
                case '.gif':
                case '.bmp':
                case '.webp': return 'fas fa-file-image text-info';
                default: return 'fas fa-file text-secondary';
            }
        }
        */

        this.save = function () {
            if (!_$inspectionInformationForm.valid()) {
                return;
            }

            var inspection = _$inspectionInformationForm.serializeFormToObject();

            // Get selected InternalUsers as comma-separated string
            var selectedInternalUsers = $('#Inspection_InternalUser').select2('data');
            if (selectedInternalUsers && selectedInternalUsers.length > 0) {
                inspection.internalUser = selectedInternalUsers.map(function (item) {
                    return item.text;
                }).join(',');
            } else {
                inspection.internalUser = '';
            }

            _modalManager.setBusy(true);
            _inspectionsService.createOrEdit(
                inspection
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditInspectionModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };


    };
})(jQuery);
