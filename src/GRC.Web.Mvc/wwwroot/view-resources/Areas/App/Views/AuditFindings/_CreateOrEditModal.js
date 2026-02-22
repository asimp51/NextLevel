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

        // AuditFindings AI Overlay Helper
        if (typeof AfAI === 'undefined') {
            var AfAI = (function () {
                var _tipInterval = null;
                var _progressInterval = null;
                var _chunkCount = 0;
                var _currentStep = 1;
                var _overlayCreated = false;

                function _ensureOverlay() {
                    if (_overlayCreated) return;
                    var overlayHtml = '<div id="AfAIOverlay" style="display:none;position:fixed;top:0;left:0;right:0;bottom:0;background:rgba(255,255,255,0.95);z-index:10500;align-items:center;justify-content:center;">' +
                        '<div style="text-align:center;padding:40px;max-width:420px;">' +
                        '<div style="position:relative;width:120px;height:120px;margin:0 auto 30px;">' +
                        '<div style="position:absolute;top:50%;left:50%;transform:translate(-50%,-50%);width:80px;height:80px;background:linear-gradient(135deg,#667eea 0%,#764ba2 100%);border-radius:50%;display:flex;align-items:center;justify-content:center;z-index:2;box-shadow:0 10px 40px rgba(102,126,234,0.4);">' +
                        '<i class="fas fa-brain" style="font-size:36px;color:white;"></i>' +
                        '</div></div>' +
                        '<h5 id="AfAITitle" style="color:#333;font-weight:600;">' + app.localize('ZakiIsThinking') + '</h5>' +
                        '<p id="AfAIStatus" class="text-muted mb-3" style="font-size:14px;">' + app.localize('AIGeneratingStatement') + '</p>' +
                        '<div style="margin-top:20px;"><div style="height:4px;background:#e9ecef;border-radius:4px;overflow:hidden;margin-bottom:20px;">' +
                        '<div id="AfAIProgressFill" style="height:100%;background:linear-gradient(90deg,#667eea 0%,#764ba2 100%);border-radius:4px;width:0%;transition:width 0.5s ease;"></div>' +
                        '</div></div>' +
                        '<div style="padding:15px;background:#f8f9fa;border-radius:8px;margin-top:15px;">' +
                        '<small class="text-muted"><i class="fas fa-lightbulb text-warning mr-1"></i> <span id="AfAITipText">' + app.localize('AITipAuditFinding') + '</span></small>' +
                        '</div></div></div>';
                    $('body').append(overlayHtml);
                    _overlayCreated = true;
                }

                var _tips = [app.localize('AITipAuditFinding'), app.localize('AITipAnalyzing'), app.localize('AIStreamingResponse')];

                function _cycleTips() {
                    var idx = 0;
                    _tipInterval = setInterval(function () {
                        idx = (idx + 1) % _tips.length;
                        $('#AfAITipText').text(_tips[idx]);
                    }, 3500);
                }

                function _autoProgress() {
                    _progressInterval = setInterval(function () {
                        if (_currentStep < 3) {
                            _currentStep++;
                            var pct = Math.min(((_currentStep - 1) / 4) * 100 + 10, 95);
                            $('#AfAIProgressFill').css('width', pct + '%');
                        } else {
                            clearInterval(_progressInterval);
                        }
                    }, 3000);
                }

                return {
                    show: function (title, statusText) {
                        _ensureOverlay();
                        _chunkCount = 0;
                        _currentStep = 1;
                        $('#AfAITitle').text(title || app.localize('ZakiIsThinking'));
                        $('#AfAIStatus').text(statusText || app.localize('AIGeneratingStatement'));
                        $('#AfAIProgressFill').css('width', '10%');
                        $('#AfAIOverlay').css('display', 'flex').hide().fadeIn(300);
                        _cycleTips();
                        _autoProgress();
                    },
                    hide: function () {
                        _currentStep = 4;
                        $('#AfAIProgressFill').css('width', '100%');
                        clearInterval(_tipInterval);
                        clearInterval(_progressInterval);
                        setTimeout(function () {
                            $('#AfAIOverlay').fadeOut(300);
                        }, 500);
                    },
                    onChunk: function (text) {
                        _chunkCount++;
                        if (_chunkCount === 1) {
                            _currentStep = 2;
                            $('#AfAIStatus').text(app.localize('AIStreamingResponse'));
                        }
                        if (_chunkCount === 5) _currentStep = 3;
                        var pct = Math.min(20 + (_chunkCount * 2), 90);
                        $('#AfAIProgressFill').css('width', pct + '%');
                    }
                };
            })();
        }

        $(document).on('click focus', '.AIbutton', function (e) {
            var standard = $("#standard option:selected").text();
            var clause = $("#AuditFinding_Requirement").val();
            var observation = $("#AuditFinding_Finding").val();
            startEventSource(standard, clause, observation);
        });

        function startEventSource(standard, clause, observation) {
            if (typeof AfAI !== 'undefined') { AfAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingStatement')); }
            var source = new EventSource(abp.appPath + "App/AuditFindings/GetStatement?standard=" + standard + "&clause=" + clause + "&observation=" + observation);
            source.onmessage = function (event) {
                if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {
                    if (typeof AfAI !== 'undefined') { AfAI.hide(); }
                    source.close();
                    return;
                }
                if (typeof AfAI !== 'undefined') { AfAI.onChunk(event.data); }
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
                } else {
                    CKEDITOR.instances['nCStatement'].insertHtml(event.data);
                }
            };
            source.onerror = function () {
                if (typeof AfAI !== 'undefined') { AfAI.hide(); }
                source.close();
            };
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