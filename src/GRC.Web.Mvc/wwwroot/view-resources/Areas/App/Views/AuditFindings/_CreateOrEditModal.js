(function ($) {
    app.modals.CreateOrEditAuditFindingModal = function () {

        var _auditFindingsService = abp.services.app.auditFindings;

        var _modalManager;
        var _$auditFindingInformationForm = null;
        var _selectedFiles = []; // Store selected files for new upload design
		        var _AuditFindingchecklistQuestionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/ChecklistQuestionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_AuditFindingChecklistQuestionLookupTableModal.js',
            modalClass: 'ChecklistQuestionLookupTableModal'
        });        var _AuditFindingorganizationProcessLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/OrganizationProcessLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_AuditFindingOrganizationProcessLookupTableModal.js',
            modalClass: 'OrganizationProcessLookupTableModal'
        });        var _AuditFindingorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_AuditFindingOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
        var _createReportModal = new app.XLModalManager({
            viewUrl: abp.appPath + "App/InternalAuditSchedules/GetReport",
            //  scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InernalAuditSchedule/_GetAuditPlanChecklistModel.js",
            modalClass: "GetAuditCharts"
        });
        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            // Make modal draggable so user can move it to see NC info behind
            var $dialog = modal.find('.modal-dialog');
            if ($dialog.length && $.fn.draggable) {
                $dialog.draggable({
                    handle: '.modal-header',
                    containment: 'window',
                    cursor: 'move'
                });
                // Add visual indicator that modal is draggable
                modal.find('.modal-header').css('cursor', 'move');
            }

            _$auditFindingInformationForm = _modalManager.getModal().find('form[name=AuditFindingInformationsForm]');
            _$auditFindingInformationForm.validate();

            // Initialize new file upload design with drag-and-drop
            initFileUploadZone(modal);
        };

        // File Upload Zone Initialization
        function initFileUploadZone(modal) {
            var $uploadArea = modal.find('#uploadDropArea');
            var $fileInput = modal.find('#findingEvidenceFiles');
            var $uploadBtn = modal.find('#uploadFindingFilesBtn');
            var $filesContainer = modal.find('#findingUploadedFilesCard');
            var $filesList = modal.find('#findingFilesList');
            var $gridViewBtn = modal.find('#findingGridViewBtn');
            var $listViewBtn = modal.find('#findingListViewBtn');
            var $filesContainerWrapper = modal.find('#findingFilesContainer');

            // Clear selected files array
            _selectedFiles = [];

            // Drag and drop events
            $uploadArea.on('dragenter dragover', function(e) {
                e.preventDefault();
                e.stopPropagation();
                $(this).addClass('drag-over');
            });

            $uploadArea.on('dragleave drop', function(e) {
                e.preventDefault();
                e.stopPropagation();
                $(this).removeClass('drag-over');
            });

            $uploadArea.on('drop', function(e) {
                var files = e.originalEvent.dataTransfer.files;
                handleFileSelection(files, $filesContainer, $filesList);
            });

            // Click to browse
            $uploadArea.on('click', function(e) {
                if (!$(e.target).hasClass('custom-file-input') && !$(e.target).hasClass('custom-file-label')) {
                    $fileInput.trigger('click');
                }
            });

            // File input change
            $fileInput.on('change', function() {
                var files = this.files;
                handleFileSelection(files, $filesContainer, $filesList);
                // Update the label text
                if (files.length > 0) {
                    $(this).next('.custom-file-label').text(files.length + ' ' + app.localize('FilesSelected'));
                } else {
                    $(this).next('.custom-file-label').text(app.localize('ChooseFiles'));
                }
            });

            // Grid/List view toggle
            $gridViewBtn.on('click', function() {
                $gridViewBtn.addClass('active');
                $listViewBtn.removeClass('active');
                $filesContainerWrapper.removeClass('finding-files-list').addClass('finding-files-grid');
            });

            $listViewBtn.on('click', function() {
                $listViewBtn.addClass('active');
                $gridViewBtn.removeClass('active');
                $filesContainerWrapper.removeClass('finding-files-grid').addClass('finding-files-list');
            });

            // Load existing files if in edit mode
            var findingId = modal.find('#id').val();
            if (findingId) {
                loadExistingFiles(findingId, $filesContainer, $filesList);
            }
        }

        // Handle file selection
        function handleFileSelection(files, $filesContainer, $filesList) {
            if (files.length === 0) return;

            // Add files to the selected files array
            for (var i = 0; i < files.length; i++) {
                var file = files[i];
                // Check file size (10MB max)
                if (file.size > 10 * 1024 * 1024) {
                    abp.notify.error(app.localize('FileSizeExceeds10MB') + ': ' + file.name);
                    continue;
                }
                _selectedFiles.push(file);
            }

            // Show files container if hidden
            if (_selectedFiles.length > 0) {
                $filesContainer.show();
                renderSelectedFiles($filesList);
            }
        }

        // Render selected files in grid/list
        function renderSelectedFiles($filesList) {
            var html = '';
            _selectedFiles.forEach(function(file, index) {
                var fileIcon = getFileIcon(file.name);
                var isImage = /\.(jpg|jpeg|png|gif)$/i.test(file.name);
                var previewHtml = '';

                if (isImage) {
                    // Create preview for images
                    var reader = new FileReader();
                    reader.onload = function(e) {
                        $filesList.find('.file-item[data-index="' + index + '"] .file-preview').html(
                            '<img src="' + e.target.result + '" alt="preview" />'
                        );
                    };
                    reader.readAsDataURL(file);
                    previewHtml = '<i class="' + fileIcon + '"></i>';
                } else {
                    previewHtml = '<i class="' + fileIcon + '"></i>';
                }

                html += '<div class="file-item" data-index="' + index + '">' +
                        '<div class="file-preview">' + previewHtml + '</div>' +
                        '<div class="file-name" title="' + file.name + '">' + file.name + '</div>' +
                        '<div class="file-actions">' +
                        '<button type="button" class="btn btn-xs btn-danger remove-file-btn" data-index="' + index + '" title="' + app.localize('Delete') + '">' +
                        '<i class="fas fa-times"></i>' +
                        '</button>' +
                        '</div>' +
                        '</div>';
            });

            $filesList.html(html);

            // Bind remove button events
            $filesList.find('.remove-file-btn').on('click', function(e) {
                e.stopPropagation();
                var idx = $(this).data('index');
                _selectedFiles.splice(idx, 1);
                renderSelectedFiles($filesList);
                // Update file input label
                var $fileInput = $('#findingEvidenceFiles');
                if (_selectedFiles.length > 0) {
                    $fileInput.next('.custom-file-label').text(_selectedFiles.length + ' ' + app.localize('FilesSelected'));
                } else {
                    $fileInput.next('.custom-file-label').text(app.localize('ChooseFiles'));
                    $('#findingUploadedFilesCard').hide();
                }
            });
        }

        // Get file icon based on extension
        function getFileIcon(fileName) {
            var ext = fileName.split('.').pop().toLowerCase();
            switch (ext) {
                case 'pdf':
                    return 'fas fa-file-pdf text-danger';
                case 'doc':
                case 'docx':
                    return 'fas fa-file-word text-primary';
                case 'xls':
                case 'xlsx':
                    return 'fas fa-file-excel text-success';
                case 'ppt':
                case 'pptx':
                    return 'fas fa-file-powerpoint text-warning';
                case 'jpg':
                case 'jpeg':
                case 'png':
                case 'gif':
                    return 'fas fa-file-image text-info';
                default:
                    return 'fas fa-file text-secondary';
            }
        }

        // Load existing files for edit mode
        function loadExistingFiles(findingId, $filesContainer, $filesList) {
            // Existing files are already loaded in the table from server-side
            // This function can be used if we want to load them via AJAX
        }

		          $('#OpenChecklistQuestionLookupTableButton').click(function () {

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();

            _AuditFindingchecklistQuestionLookupTableModal.open({ id: auditFinding.checklistQuestionId, displayName: auditFinding.checklistQuestionQuestion }, function (data) {
                _$auditFindingInformationForm.find('input[name=checklistQuestionQuestion]').val(data.displayName); 
                _$auditFindingInformationForm.find('input[name=checklistQuestionId]').val(data.id); 
            });
        });

        $(document).on('click focus', '.AIbutton', function (e) {
            debugger;
            //   abp.ui.setBusy();
           
            var standard = $("#standard option:selected").text(); 
            var clause = $("#AuditFinding_Requirement").val();
            var observation = $("#AuditFinding_Finding").val();
         

            startEventSource(standard, clause, observation);
      




        });

        function startEventSource(standard, clause, observation) {
            var source = new EventSource(abp.appPath + "App/AuditFindings/GetStatement?standard=" + standard + "&clause=" + clause + "&observation=" + observation);
            source.onmessage = function (event) {
                debugger;
                if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {
                    source.close(); // stop retry  
                }
                if (event.data == ":") {
                    CKEDITOR.instances['nCStatement'].insertHtml(event.data);
                    CKEDITOR.instances['nCStatement'].insertHtml("<br>");
                } else if (event.data.indexOf("Recomme") != -1) {
                    CKEDITOR.instances['nCStatement'].insertHtml("<br>");
                    CKEDITOR.instances['nCStatement'].insertHtml("<br>");
                    CKEDITOR.instances['nCStatement'].insertHtml(event.data);
                } else if ($.isNumeric(event.data)) {
                    CKEDITOR.instances['nCStatement'].insertHtml("<br>");
                    CKEDITOR.instances['nCStatement'].insertHtml(event.data);
                } else if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {
                    // Do nothing, as the source will be closed  
                } else {
                    CKEDITOR.instances['nCStatement'].insertHtml(event.data);
                }
            }
        }






        // Old Dropzone code removed - using new file upload design
		$('#ClearChecklistQuestionQuestionButton').click(function () {
                _$auditFindingInformationForm.find('input[name=checklistQuestionQuestion]').val(''); 
                _$auditFindingInformationForm.find('input[name=checklistQuestionId]').val(''); 
        });
		
        $('#OpenOrganizationProcessLookupTableButton').click(function () {

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();

            _AuditFindingorganizationProcessLookupTableModal.open({ id: auditFinding.organizationProcessId, displayName: auditFinding.organizationProcessOrganizationProcessName }, function (data) {
                _$auditFindingInformationForm.find('input[name=organizationProcessOrganizationProcessName]').val(data.displayName); 
                _$auditFindingInformationForm.find('input[name=organizationProcessId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationProcessOrganizationProcessNameButton').click(function () {
                _$auditFindingInformationForm.find('input[name=organizationProcessOrganizationProcessName]').val(''); 
                _$auditFindingInformationForm.find('input[name=organizationProcessId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();

            _AuditFindingorganizationUnitLookupTableModal.open({ id: auditFinding.organizationUnitId, displayName: auditFinding.organizationUnitDisplayName }, function (data) {
                _$auditFindingInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$auditFindingInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$auditFindingInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$auditFindingInformationForm.find('input[name=organizationUnitId]').val(''); 
        });

        $(document).on('click', '.save-button', function (e) {
            debugger;

            e.preventDefault();
            e.stopImmediatePropagation();
            debugger;
            if (!_$auditFindingInformationForm.valid()) {
                         return;
                     }
                     if ($('#AuditFinding_ChecklistQuestionId').prop('required') && $('#AuditFinding_ChecklistQuestionId').val() == '') {
                         abp.message.error(app.localize('{0}IsRequired', app.localize('ChecklistQuestion')));
                         return;
                     }
                     if ($('#AuditFinding_OrganizationProcessId').prop('required') && $('#AuditFinding_OrganizationProcessId').val() == '') {
                         abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationProcess')));
                         return;
                     }
                     if ($('#AuditFinding_OrganizationUnitId').prop('required') && $('#AuditFinding_OrganizationUnitId').val() == '') {
                         abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                         return;
                     }

                   var isReport=  $('#isReportRefresh').val();

            _modalManager.setBusy(true);

            // IMPORTANT: Extract CKEditor content before creating FormData
            // CKEditor doesn't automatically update the textarea, so we must do it manually
            if (CKEDITOR.instances['nCStatement']) {
                var ncStatementContent = CKEDITOR.instances['nCStatement'].getData();
                $('#nCStatement').val(ncStatementContent);
            }

            let Form = new FormData($('form[name=AuditFindingInformationsForm]')[0]);

            // Append selected files from new upload design
            _selectedFiles.forEach(function(file, i) {
                Form.append('findingEvidenceFiles[' + i + ']', file);
            });


            console.log('Saving audit finding, files count:', _selectedFiles.length);

            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/AuditFindings/UploadFile",
                datatype: 'Json',
                data: Form,
                processData: false,
                contentType: false,

            }).done(function (response) {
                console.log('Save response:', response);
                abp.notify.info(app.localize('SavedSuccessfully'));
                $(".isviewFinding").show();
                $("#isviewFinding").show();

                _modalManager.close();

                abp.event.trigger('app.createOrEditAuditFindingModalSaved');
            }).fail(function (xhr, status, error) {
                console.error('Save failed:', { xhr, status, error, responseText: xhr.responseText });
                abp.notify.error(app.localize('ErrorSavingData') + ': ' + (xhr.responseText || error));
            }).always(function () {
                _modalManager.setBusy(false);
            });


            
        });
        $(document).on('click', '.delFile', function () {

            var id = this.id;
            var $this = $(this);
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        debugger

                        $.ajax({
                            type: "POST",
                            dataType: 'json',
                            url: abp.appPath + 'App/AuditFindings/DeleteFile',
                            data: { url: id },
                            success: function (response) {
                                debugger;
                                abp.ui.clearBusy();
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                $this.closest('tr').remove();

                            },
                            error: function (e) {
                                abp.ui.clearBusy();

                            }
                        });

                    }
                }
            );
        });


   //     this.save = function () {
   //         if (!_$auditFindingInformationForm.valid()) {
   //             return;
   //         }
   //         if ($('#AuditFinding_ChecklistQuestionId').prop('required') && $('#AuditFinding_ChecklistQuestionId').val() == '') {
   //             abp.message.error(app.localize('{0}IsRequired', app.localize('ChecklistQuestion')));
   //             return;
   //         }
   //         if ($('#AuditFinding_OrganizationProcessId').prop('required') && $('#AuditFinding_OrganizationProcessId').val() == '') {
   //             abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationProcess')));
   //             return;
   //         }
   //         if ($('#AuditFinding_OrganizationUnitId').prop('required') && $('#AuditFinding_OrganizationUnitId').val() == '') {
   //             abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
   //             return;
   //         }
            
   //       var isReport=  $('#isReportRefresh').val();
   //         var auditFinding = _$auditFindingInformationForm.serializeFormToObject();
			
			// _modalManager.setBusy(true);
			// _auditFindingsService.createOrEdit(
			//	auditFinding
			// ).done(function () {
   //              abp.notify.info(app.localize('SavedSuccessfully'));
   //              abp.event.trigger('app.createOrEditAuditFindingModalSaved');

   //              _modalManager.close();
   //              debugger;
   //              if (isReport != 3) {
   //                  $.ajax({
   //                      type: "POST",
   //                      url: abp.appPath + "App/InternalAuditSchedules/GetReport",
   //                      dataType: "html",
   //                      data: {
   //                          auditPlanid: $("#planIdf").val(),
   //                          Ischart: 3,
   //                          Type: $("#typef").val() ,
   //                          IsReport: 'false'
   //              },
   //              success: function (data) {
   //                  abp.ui.clearBusy();
   //                  $("#AuditReport").html("")
   //                  $("#AuditReport").html(data)
   //                  $("#generatereport").hide();
   //                  $("#getsignature").show();
   //                  $("#print").show();

   //              }
   //          });
   //              }
			// }).always(function () {
   //            _modalManager.setBusy(false);
			//});
   //     };
    };
})(jQuery);