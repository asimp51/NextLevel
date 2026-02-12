(function () {
    $(function () {
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;
        var _auditQuestionsService = abp.services.app.auditQuestions;
        var _auditFindingsService = abp.services.app.auditFindings;

        // Pagination state variables
        var currentPage = 1;
        var totalPages = 0;
        var compliantPages = [];  // FindingId = 1 (Green)
        var nonCompliantPages = [];  // FindingId = 2 (Red)
        var notApplicablePages = [];  // FindingId = 4 (Blue)
        var notAuditedPages = [];  // FindingId = 3 (Yellow)
        var communicationPages = [];  // Pages with communication messages
        var isLoadingAnsweredPages = false; // Flag to prevent concurrent AJAX calls
        var isNavigating = false; // Flag to prevent concurrent navigation calls

        // Sub-clause tracking - initialized from hidden fields, kept in sync
        // Hidden fields are the source of truth: #ChecklistSubClauseId and #OldChecklistSubClauseId
        var currentSubClauseId = 0;
        var previousSubClauseId = 0;

        // Initialize sub-clause IDs from hidden fields on page load
        $(document).ready(function () {
            currentSubClauseId = parseInt($("#ChecklistSubClauseId").val()) || 0;
            previousSubClauseId = parseInt($("#OldChecklistSubClauseId").val()) || 0;
            console.log('âœ… Clause-based audit initialized:', { currentSubClauseId, previousSubClauseId });

            // Initialize drag-and-drop file upload zone
            initEvidenceUploadZone();
        });

        // ===== Drag-and-Drop File Upload Zone =====
        function initEvidenceUploadZone() {
            var $uploadArea = $('#evidenceDropArea');

            if (!$uploadArea.length) return;

            // Unbind previous events to prevent stacking on re-init
            $uploadArea.off('dragenter dragover dragleave drop click');

            // Drag and drop events
            $uploadArea.on('dragenter dragover', function(e) {
                e.preventDefault();
                e.stopPropagation();
                $(this).addClass('drag-over');
            });

            $uploadArea.on('dragleave', function(e) {
                e.preventDefault();
                e.stopPropagation();
                $(this).removeClass('drag-over');
            });

            $uploadArea.on('drop', function(e) {
                e.preventDefault();
                e.stopPropagation();
                $(this).removeClass('drag-over');
                var files = e.originalEvent.dataTransfer.files;
                if (files.length > 0) {
                    var input = document.getElementById('evidenceFiles');
                    input.files = files;
                    $(input).trigger('change');
                }
            });

            // Click anywhere in upload area to trigger file input
            // Exclude: browse button (has own handler), file input itself (prevents re-trigger loop), clear button
            $uploadArea.on('click', function(e) {
                var $target = $(e.target);
                if ($target.is('input[type="file"]') || $target.is('button') || $target.closest('button').length) {
                    return;
                }
                var input = document.getElementById('evidenceFiles');
                if (input) input.click();
            });

            // Browse button click - bind directly since initEvidenceUploadZone is called after each reload
            var $browseBtn = $('#evidenceBrowseBtn');
            if ($browseBtn.length) {
                $browseBtn.off('click').on('click', function(e) {
                    e.preventDefault();
                    e.stopPropagation();
                    var input = document.getElementById('evidenceFiles');
                    if (input) input.click();
                });
            }
        }

        // ===== Multiple Evidence Files Event Handlers =====

        // File input change handler - show selected files count
        $(document).on('change', '#evidenceFiles', function() {
            var filesCount = this.files ? this.files.length : 0;
            if (filesCount > 0) {
                $('#evidenceFileCount').text(filesCount + ' ' + app.localize('FilesSelected'));
                $('#evidenceSelectedFiles').show();
            } else {
                $('#evidenceSelectedFiles').hide();
            }
        });

        // Clear selected files button
        $(document).on('click', '#evidenceClearBtn', function(e) {
            e.preventDefault();
            e.stopPropagation();
            var input = document.getElementById('evidenceFiles');
            if (input) {
                input.value = '';
            }
            $('#evidenceSelectedFiles').hide();
            $('#evidenceFileCount').text('');
        });

        // Upload files button click handler
        $(document).on('click', '#uploadFilesBtn', function(e) {
            e.preventDefault();
            var fileInput = document.getElementById('evidenceFiles');

            if (!fileInput || !fileInput.files || fileInput.files.length === 0) {
                abp.notify.warn(app.localize('PleaseSelectFiles'));
                return;
            }

            // Validate files
            var maxSize = 10 * 1024 * 1024; // 10MB
            var allowedTypes = ['.pdf', '.doc', '.docx', '.xls', '.xlsx', '.jpg', '.jpeg', '.png'];

            for (var i = 0; i < fileInput.files.length; i++) {
                var file = fileInput.files[i];
                var fileExtension = '.' + file.name.split('.').pop().toLowerCase();

                if (file.size > maxSize) {
                    abp.notify.error(file.name + ': ' + app.localize('FileSizeExceeds10MB'));
                    return;
                }

                if (allowedTypes.indexOf(fileExtension) === -1) {
                    abp.notify.error(file.name + ': ' + app.localize('InvalidFileType'));
                    return;
                }
            }

            // Prepare FormData
            var formData = new FormData();
            for (var i = 0; i < fileInput.files.length; i++) {
                formData.append('files', fileInput.files[i]);
            }

            // Get tracking info
            var auditQuestionId = $("#currentAuditQuestionId").val();
            var questionGuid = $("#QuestionGuid").val() || $("#currentQuestionGuid").val();
            var checklistId = $("#InternalAuditPlanChecklistId").val() || $("#currentInternalAuditPlanChecklistId").val();
            var isJsonBased = $("#isJsonBasedChecklist").val() === "true" || (questionGuid && questionGuid.length > 0);

            formData.append('auditQuestionId', auditQuestionId || '');
            formData.append('questionGuid', questionGuid || '');
            formData.append('internalAuditPlanChecklistId', checklistId || '');
            formData.append('isJsonBased', isJsonBased);

            // Upload files
            abp.ui.setBusy();
            $.ajax({
                url: abp.appPath + 'App/InternalAuditPlans/UploadMultipleEvidenceFiles',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function(result) {
                    console.log('Upload response:', result);
                    if (result.success) {
                        abp.notify.success(app.localize('FilesUploadedSuccessfully'));

                        // Clear file input
                        $('#evidenceFiles').val('');
                        $('#evidenceSelectedFiles').hide();

                        // Reload files list with a small delay to ensure backend has processed
                        setTimeout(function() {
                            loadEvidenceFiles();
                        }, 300);
                    } else {
                        abp.notify.error(result.message || app.localize('FileUploadFailed'));
                    }
                },
                error: function(xhr, status, error) {
                    console.error('Upload failed:', { xhr, status, error });
                    abp.notify.error(app.localize('FileUploadFailed'));
                },
                complete: function() {
                    abp.ui.clearBusy();
                }
            });
        });

        // Load evidence files list
        function loadEvidenceFiles() {
            // Try multiple ID sources to ensure we get the right values
            var auditQuestionId = $("#currentAuditQuestionId").val() || $("#Id").val() || $("#QuestionId").val();
            var questionGuid = $("#QuestionGuid").val() || $("#currentQuestionGuid").val();
            var checklistId = $("#InternalAuditPlanChecklistId").val() || $("#currentInternalAuditPlanChecklistId").val() || $("#InternalAuditPlanChecklistId1").val();
            var isJsonBased = $("#isJsonBasedChecklist").val() === "true" || (questionGuid && questionGuid.length > 0);

            console.log('loadEvidenceFiles called with:', { auditQuestionId, questionGuid, checklistId, isJsonBased });

            if (!auditQuestionId && !questionGuid) {
                console.log('No question ID or GUID found - skipping file load');
                return;
            }

            $.ajax({
                url: abp.appPath + 'App/InternalAuditPlans/GetEvidenceFiles',
                type: 'GET',
                data: {
                    auditQuestionId: auditQuestionId || null,
                    questionGuid: questionGuid || null,
                    internalAuditPlanChecklistId: checklistId || null,
                    isJsonBased: isJsonBased
                },
                success: function(result) {
                    console.log('GetEvidenceFiles response:', result);
                    if (result && result.result && result.result.files) {
                        renderEvidenceFilesList(result.result.files);
                    } else if (result && result.files) {
                        // Handle case where response structure is different
                        renderEvidenceFilesList(result.files);
                    } else {
                        console.log('No files in response');
                        renderEvidenceFilesList([]);
                    }
                },
                error: function(xhr, status, error) {
                    console.error('GetEvidenceFiles failed:', { xhr, status, error });
                }
            });
        }

        // View toggle button handlers
        $(document).on('click', '#evidenceGridViewBtn', function() {
            $('#evidenceGridViewBtn').addClass('active');
            $('#evidenceListViewBtn').removeClass('active');
            $('#evidenceFilesContainer').removeClass('evidence-files-list').addClass('evidence-files-grid');
            localStorage.setItem('evidenceFilesViewMode', 'grid');
        });

        $(document).on('click', '#evidenceListViewBtn', function() {
            $('#evidenceListViewBtn').addClass('active');
            $('#evidenceGridViewBtn').removeClass('active');
            $('#evidenceFilesContainer').removeClass('evidence-files-grid').addClass('evidence-files-list');
            localStorage.setItem('evidenceFilesViewMode', 'list');
        });

        // Initialize view mode from localStorage
        function initializeViewMode() {
            var savedMode = localStorage.getItem('evidenceFilesViewMode') || 'grid';
            if (savedMode === 'list') {
                $('#evidenceListViewBtn').addClass('active');
                $('#evidenceGridViewBtn').removeClass('active');
                $('#evidenceFilesContainer').removeClass('evidence-files-grid').addClass('evidence-files-list');
            } else {
                $('#evidenceGridViewBtn').addClass('active');
                $('#evidenceListViewBtn').removeClass('active');
                $('#evidenceFilesContainer').removeClass('evidence-files-list').addClass('evidence-files-grid');
            }
        }

        // Render evidence files with grid/list view support
        function renderEvidenceFilesList(files) {
            var $filesList = $('#evidenceFilesList');
            $filesList.empty();

            if (!files || files.length === 0) {
                $('#uploadedFilesCard').hide();
                $('#evidenceEmptyState').show();
                return;
            }

            $('#uploadedFilesCard').show();
            $('#evidenceEmptyState').hide();
            initializeViewMode();

            files.forEach(function(file) {
                // Get file extension (use stored or derive from filename)
                var fileExt = file.fileExtension || '';
                // Display filename (already includes extension from backend)
                var displayName = file.fileName || 'File';
                var truncatedName = displayName.length > 18 ? displayName.substring(0, 15) + '...' : displayName;
                // Get file icon and color based on extension
                var fileIcon = getFileIcon(fileExt);
                var iconColor = getFileIconColor(fileExt);
                // Check if file is an image
                var isImage = isImageFile(fileExt);

                var previewContent = isImage
                    ? '<img src="' + file.filePath + '" alt="' + displayName + '" />'
                    : '<i class="' + fileIcon + ' ' + iconColor + '"></i>';

                var fileItem =
                    '<div class="evidence-file-item">' +
                        '<div class="file-actions">' +
                            '<div class="dropdown">' +
                                '<a href="#" class="dropdown-toggle btn btn-xs btn-icon rounded-circle" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">' +
                                    '<i class="fal fa-ellipsis-v"></i>' +
                                '</a>' +
                                '<div class="dropdown-menu dropdown-menu-right">' +
                                    '<a href="#" class="dropdown-item view-file-btn" data-filepath="' + file.filePath + '" data-filename="' + displayName + '"><i class="fas fa-eye mr-2"></i>' + app.localize('View') + '</a>' +
                                    '<a href="#" class="dropdown-item download-file-btn" data-filepath="' + file.filePath + '" data-filename="' + displayName + '"><i class="fal fa-download mr-2"></i>' + app.localize('Download') + '</a>' +
                                    '<div class="dropdown-divider"></div>' +
                                    '<a href="#" class="dropdown-item text-danger delete-file-btn" data-filepath="' + file.filePath + '"><i class="fas fa-trash-alt mr-2"></i>' + app.localize('Delete') + '</a>' +
                                '</div>' +
                            '</div>' +
                        '</div>' +
                        '<div class="file-preview">' + previewContent + '</div>' +
                        '<span class="file-name" title="' + displayName + '">' + truncatedName + '</span>' +
                    '</div>';

                $filesList.append(fileItem);
            });
        }

        // Check if file is an image
        function isImageFile(extension) {
            var ext = (extension || '').toLowerCase().replace('.', '');
            var imageExts = ['jpg', 'jpeg', 'png', 'gif', 'bmp', 'webp'];
            return imageExts.indexOf(ext) !== -1;
        }

        // Get icon color based on file extension
        function getFileIconColor(extension) {
            var ext = (extension || '').toLowerCase().replace('.', '');
            var colors = {
                'pdf': 'text-danger',
                'doc': 'text-primary',
                'docx': 'text-primary',
                'xls': 'text-success',
                'xlsx': 'text-success',
                'ppt': 'text-warning',
                'pptx': 'text-warning',
                'txt': 'text-muted',
                'zip': 'text-info',
                'rar': 'text-info'
            };
            return colors[ext] || 'text-secondary';
        }

        // Helper function to get file icon based on extension
        function getFileIcon(extension) {
            var ext = (extension || '').toLowerCase().replace('.', '');
            var icons = {
                'pdf': 'fal fa-file-pdf',
                'doc': 'fal fa-file-word',
                'docx': 'fal fa-file-word',
                'xls': 'fal fa-file-excel',
                'xlsx': 'fal fa-file-excel',
                'ppt': 'fal fa-file-powerpoint',
                'pptx': 'fal fa-file-powerpoint',
                'jpg': 'fal fa-file-image',
                'jpeg': 'fal fa-file-image',
                'png': 'fal fa-file-image',
                'gif': 'fal fa-file-image',
                'txt': 'fal fa-file-alt',
                'zip': 'fal fa-file-archive',
                'rar': 'fal fa-file-archive'
            };
            return icons[ext] || 'fal fa-file';
        }

        // View file button click handler (opens in new tab)
        $(document).on('click', '.view-file-btn', function(e) {
            e.preventDefault();
            var filePath = $(this).data('filepath');
            var fileName = $(this).data('filename');
            window.open(abp.appPath + 'App/InternalAuditPlans/ViewEvidenceFile?filePath=' + encodeURIComponent(filePath) + '&fileName=' + encodeURIComponent(fileName), '_blank');
        });

        // Download file button click handler
        $(document).on('click', '.download-file-btn', function(e) {
            e.preventDefault();
            var filePath = $(this).data('filepath');
            var fileName = $(this).data('filename');
            window.location.href = abp.appPath + 'App/InternalAuditPlans/DownloadEvidenceFile?filePath=' + encodeURIComponent(filePath) + '&fileName=' + encodeURIComponent(fileName);
        });

        // Delete file button click handler
        $(document).on('click', '.delete-file-btn', function(e) {
            e.preventDefault();
            var $btn = $(this);
            var filePath = $btn.data('filepath');

            abp.message.confirm(
                app.localize('AreYouSureYouWantToDeleteTheFile'),
                app.localize('Delete'),
                function(isConfirmed) {
                    if (isConfirmed) {
                        var auditQuestionId = $("#currentAuditQuestionId").val();
                        var questionGuid = $("#QuestionGuid").val() || $("#currentQuestionGuid").val();
                        var checklistId = $("#InternalAuditPlanChecklistId").val() || $("#currentInternalAuditPlanChecklistId").val();
                        var isJsonBased = $("#isJsonBasedChecklist").val() === "true" || (questionGuid && questionGuid.length > 0);

                        abp.ui.setBusy();
                        $.ajax({
                            url: abp.appPath + 'App/InternalAuditPlans/DeleteEvidenceFile',
                            type: 'POST',
                            data: {
                                auditQuestionId: auditQuestionId || null,
                                questionGuid: questionGuid || null,
                                internalAuditPlanChecklistId: checklistId || null,
                                isJsonBased: isJsonBased,
                                filePath: filePath
                            },
                            success: function(result) {
                                if (result.success) {
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                    loadEvidenceFiles();
                                }
                            },
                            error: function() {
                                abp.notify.error(app.localize('AnErrorOccurred'));
                            },
                            complete: function() {
                                abp.ui.clearBusy();
                            }
                        });
                    }
                }
            );
        });

        // ===== Communication Panel Initialization =====
        var communicationPanelInitialized = false;

        // Communication Timeline tab click handler
        $(document).on('shown.bs.tab', '#commTimelineTab', function(e) {
            initializeCommunicationPanel();
        });

        // Initialize communication panel with current question data
        function initializeCommunicationPanel() {
            var questionGuid = $("#QuestionGuid").val() || $("#currentQuestionGuid").val();
            var checklistId = $("#InternalAuditPlanChecklistId").val() || $("#currentInternalAuditPlanChecklistId").val();

            if (questionGuid && checklistId && typeof CommunicationPanel !== 'undefined') {
                CommunicationPanel.init(questionGuid, parseInt(checklistId));
                communicationPanelInitialized = true;
            }
        }

        // Refresh communication panel when question changes
        function refreshCommunicationPanel() {
            if (communicationPanelInitialized && typeof CommunicationPanel !== 'undefined') {
                var questionGuid = $("#QuestionGuid").val() || $("#currentQuestionGuid").val();
                var checklistId = $("#InternalAuditPlanChecklistId").val() || $("#currentInternalAuditPlanChecklistId").val();

                if (questionGuid && checklistId) {
                    CommunicationPanel.init(questionGuid, parseInt(checklistId));
                }
            }
        }

        // Update hidden fields and refresh communication when navigating
        function updateQuestionContext(questionGuid, checklistId) {
            $('#currentQuestionGuid').val(questionGuid);
            $('#currentInternalAuditPlanChecklistId').val(checklistId);

            // Refresh communication panel if it's open
            if ($('#tabCommunicationTimeline').hasClass('active')) {
                refreshCommunicationPanel();
            }
        }

        // Update communication indicators on tabs and pagination when a message is sent/received
        function updateCommunicationIndicators() {
            // Add current page to communicationPages if not already there
            if (communicationPages.indexOf(currentPage) === -1) {
                communicationPages.push(currentPage);
            }

            // Re-render pagination to show chat icon on current page
            renderPaginationControls();

            // Update vertical tab (sub-clause) indicator
            var activeVerticalTab = $('.vertical-nav .nav-link.active');
            if (activeVerticalTab.length && !activeVerticalTab.find('.comm-indicator').length) {
                activeVerticalTab.append('<i class="fal fa-comment-alt-lines comm-indicator ml-1"></i>');
                activeVerticalTab.attr('data-has-communications', 'true');
            }

            // Update horizontal tab (master clause) indicator
            var activeHorizontalTab = $('.horizontal-nav .nav-link.active');
            if (activeHorizontalTab.length && !activeHorizontalTab.find('.comm-indicator').length) {
                activeHorizontalTab.append('<i class="fal fa-comment-alt-lines comm-indicator ml-1"></i>');
                activeHorizontalTab.attr('data-has-communications', 'true');
            }
        }

        // SignalR handler for real-time communication updates
        // Event triggered from chat.signalr.js when getAuditCommunication is received
        abp.event.on('app.audit.communicationReceived', function(data) {
            var currentQuestionGuid = $("#QuestionGuid").val() || $("#currentQuestionGuid").val();
            var currentChecklistId = $("#InternalAuditPlanChecklistId").val() || $("#InternalAuditPlanChecklistId1").val();

            console.log('SignalR: Audit communication received in AuditQuestion', data);

            // If the received communication is for the current question, refresh the panel
            if (data.questionGuid === currentQuestionGuid && typeof CommunicationPanel !== 'undefined') {
                CommunicationPanel.refresh();

                // Update unread badge
                var unreadCount = CommunicationPanel.getUnreadCount ? CommunicationPanel.getUnreadCount() : 0;
                if (unreadCount > 0) {
                    $('#commUnreadBadge').text(unreadCount).show();
                }

                // Update communication indicators on tabs and pagination
                updateCommunicationIndicators();

                // Show notification toast
                abp.notify.info('New message received', 'Communication Update');
            }
        });

        // Also listen for when CommunicationPanel sends a message (local user)
        abp.event.on('app.audit.communicationSent', function() {
            updateCommunicationIndicators();
        });

        var config = {
            switchBarSimple: 'Basic',
            switchBarReach: 'Full',
            switchBarDefault: 'Basic',
            toolbar: 'Basic',
            extraPlugins: 'switchbar'
        };

        // Initialize custom tabs (no EasyResponsiveTabs)
        // Horizontal tab click handler
        $(document).on('click', '.horizontal-nav .nav-link', function() {
            // Prevent duplicate loading if already navigating
            if (isNavigating) {
                console.log('Already navigating, ignoring horizontal tab click');
                return;
            }

            var $this = $(this);
            var target = $this.data('tab-target');
            var masterId = $this.data('master-id');

            // Update active state for horizontal tabs
            $('.horizontal-nav .nav-link').removeClass('active');
            $this.addClass('active');

            // Show/hide tab content - handle ALL responsive classes
            $('.horizontal-tab-content > .tab-pane').removeClass('active resp-tab-content-active').addClass('resp-accordion-closed');
            $(target).addClass('active resp-tab-content-active').removeClass('resp-accordion-closed');

            // Also update mobile accordion headers
            $('h2.resp-accordion.master-accordion').removeClass('resp-tab-active');
            $('h2.resp-accordion.master-accordion[data-master-id="' + masterId + '"]').addClass('resp-tab-active');

            // Clear ALL Qpartial containers to prevent duplicate content
            $('[id^="Qpartial"]').empty();
            $('[id^="paginationButtons"]').empty();

            // Clear the current clause ID to force reload when auto-clicking first vertical tab
            $("#ChecklistSubClauseId").val(0);
            currentSubClauseId = 0;

            // Activate first vertical tab in this horizontal tab
            var $firstVerticalTab = $(target).find('.vertical-nav .nav-link').first();
            if ($firstVerticalTab.length) {
                // Always trigger click to load the first question, even if already marked active
                $firstVerticalTab.click();
            }
        });

        // Vertical tab click handler
        $(document).on('click', '.vertical-nav .nav-link', function() {
            // Prevent duplicate loading if already navigating
            if (isNavigating) {
                console.log('Already navigating, ignoring tab click');
                return;
            }

            var $this = $(this);
            var target = $this.data('tab-target');
            var clauseId = $this.data('clause-id');
            var clauseGuid = $this.data('clause-guid') || null;  // Get SubClause GUID for JSON-based checklists
            var clauseName = $this.data('clause-name');

            // Update active state for vertical tabs within the same container
            $this.closest('.vertical-nav').find('.nav-link').removeClass('active');
            $this.addClass('active');

            // Show/hide tab content
            $this.closest('.vertical-tabs-container').find('.vertical-tab-content > .tab-pane').removeClass('active');
            $(target).addClass('active');

            // Get current clause ID from hidden field
            var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

            // Skip if clicking the same sub-clause
            if (clauseId == currentSubClauseIdFromField) {
                console.log('Same clause clicked, skipping reload');
                return;
            }

            console.log('=== VERTICAL TAB CLICKED ===');
            console.log('Clause ID:', clauseId);
            console.log('Clause GUID:', clauseGuid);
            console.log('Current Clause ID:', currentSubClauseIdFromField);

            // Update hidden fields
            var oldClauseId = currentSubClauseIdFromField;
            $("#OldChecklistSubClauseId").val(oldClauseId);
            $("#ChecklistSubClauseId").val(clauseId);
            $("#SubClauseGuid").val(clauseGuid);  // Update SubClause GUID for JSON-based matching
            $("#SubClauseText").val(clauseName);
            previousSubClauseId = oldClauseId;
            currentSubClauseId = clauseId;

            // Clear old partial content AND the new target container to prevent duplicates
            if (oldClauseId && oldClauseId != 0) {
                $("#Qpartial" + oldClauseId).empty();
                $("#paginationButtons" + oldClauseId).empty();
            }
            // Also clear the NEW target container before loading
            $("#Qpartial" + clauseId).empty();
            $("#paginationButtons" + clauseId).empty();

            // Load first question of this sub-clause
            navigateToPage(1);
        });

        // ====================================================================
        // MOBILE ACCORDION HANDLERS (Easy Responsive Tabs style with slideUp/slideDown)
        // ====================================================================

        // Master accordion click handler (for switching between main sections on mobile)
        $(document).on('click', 'h2.resp-accordion.master-accordion', function() {
            var $this = $(this);
            var masterId = $this.data('master-id');
            var $tabContent = $this.next('.tab-pane');

            // If clicking already active accordion, close it
            if ($this.hasClass('resp-tab-active')) {
                $tabContent.slideUp('', function() {
                    $(this).addClass('resp-accordion-closed');
                });
                $this.removeClass('resp-tab-active');
                return false;
            }

            // Close all other master accordions
            $('h2.resp-accordion.master-accordion.resp-tab-active').removeClass('resp-tab-active');
            $('.horizontal-tab-content > .tab-pane').slideUp().removeClass('resp-tab-content-active').addClass('resp-accordion-closed');

            // Open this accordion with slide animation
            $this.addClass('resp-tab-active');
            $tabContent.slideDown().addClass('resp-tab-content-active').removeClass('resp-accordion-closed');

            // Also update the desktop horizontal tab
            $('.horizontal-nav .nav-link').removeClass('active');
            $('.horizontal-nav .nav-link[data-master-id="' + masterId + '"]').addClass('active');

            // Clear current clause to force reload
            $("#ChecklistSubClauseId").val(0);
            currentSubClauseId = 0;

            // Click the first clause accordion within this master (after slide completes)
            setTimeout(function() {
                var $firstClauseAccordion = $tabContent.find('h2.resp-accordion.clause-accordion').first();
                if ($firstClauseAccordion.length && !$firstClauseAccordion.hasClass('resp-tab-active')) {
                    $firstClauseAccordion.click();
                }
            }, 300);
        });

        // Clause accordion click handler (for switching between sub-sections on mobile)
        $(document).on('click', 'h2.resp-accordion.clause-accordion', function() {
            var $this = $(this);
            var clauseId = $this.data('clause-id');
            var clauseGuid = $this.data('clause-guid') || null;
            var clauseName = $this.data('clause-name');
            var $tabContent = $this.next('.clause-content');

            // If clicking already active accordion, close it
            if ($this.hasClass('resp-tab-active')) {
                $tabContent.slideUp('', function() {
                    $(this).addClass('resp-accordion-closed');
                });
                $this.removeClass('resp-tab-active');
                return false;
            }

            // Close all other clause accordions within same vertical-tab-content
            var $container = $this.closest('.vertical-tab-content');
            $container.find('h2.resp-accordion.clause-accordion.resp-tab-active').removeClass('resp-tab-active');
            $container.find('.clause-content').slideUp().removeClass('resp-tab-content-active').addClass('resp-accordion-closed');

            // Open this accordion with slide animation
            $this.addClass('resp-tab-active');
            $tabContent.slideDown().addClass('resp-tab-content-active').removeClass('resp-accordion-closed');

            // Also update the desktop vertical tab
            $this.closest('.vertical-tabs-container').find('.vertical-nav .nav-link').removeClass('active');
            $this.closest('.vertical-tabs-container').find('.vertical-nav .nav-link[data-clause-id="' + clauseId + '"]').addClass('active');

            // Get current clause ID from hidden field
            var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

            // Skip reload if clicking the same sub-clause
            if (clauseId == currentSubClauseIdFromField) {
                console.log('Same clause accordion clicked, skipping reload');
                return;
            }

            console.log('=== CLAUSE ACCORDION CLICKED ===');
            console.log('Clause ID:', clauseId);
            console.log('Clause GUID:', clauseGuid);

            // Update hidden fields
            var oldClauseId = currentSubClauseIdFromField;
            $("#OldChecklistSubClauseId").val(oldClauseId);
            $("#ChecklistSubClauseId").val(clauseId);
            $("#SubClauseGuid").val(clauseGuid);
            $("#SubClauseText").val(clauseName);
            previousSubClauseId = oldClauseId;
            currentSubClauseId = clauseId;

            // Clear old partial content
            if (oldClauseId && oldClauseId != 0) {
                $("#Qpartial" + oldClauseId).empty();
                $("#paginationButtons" + oldClauseId).empty();
            }

            // Load first question of this sub-clause
            navigateToPage(1);
        });

        // ====================================================================
        // INITIAL PAGE LOAD - Load first question of first sub-clause
        // ====================================================================
        $(document).ready(function () {
            console.log('Document ready - loading first question (Clause-Based)');

            // Small delay to ensure DOM is fully rendered
            setTimeout(function() {
                // Get the first active vertical tab (sub-clause) or the first one
                var firstSubClause = $('.vertical-nav .nav-link.active').first();
                if (firstSubClause.length === 0) {
                    firstSubClause = $('.vertical-nav .nav-link').first();
                }

                if (firstSubClause.length > 0) {
                    var subClauseId = parseInt(firstSubClause.data('clause-id')) || 0;

                    if (!subClauseId) {
                        console.error('CRITICAL: First sub-clause tab has invalid ID:', firstSubClause.data('clause-id'));
                        abp.message.error('Unable to load audit questions. Invalid sub-clause ID.');
                        return;
                    }

                    var planId = $("#InternalAuditPlanId").val();
                    // Try both field IDs (with and without the "1" suffix)
                    var planChecklistId = $("#InternalAuditPlanChecklistId").val() || $("#InternalAuditPlanChecklistId1").val();
                    var isViewMode = $("#isView").val() === "1";

                    console.log('Loading first question for subClause:', { subClauseId, planId, planChecklistId, isViewMode });

                    // Update BOTH hidden fields AND JS variables (no old ID on initial load)
                    $("#OldChecklistSubClauseId").val(0);
                    $("#ChecklistSubClauseId").val(subClauseId);
                    previousSubClauseId = 0;
                    currentSubClauseId = subClauseId;

                    $("#SubClauseText").val(firstSubClause.data('clause-name'));

                    console.log('Initial load - Current SubClause:', currentSubClauseId, 'View Mode:', isViewMode);

                    // Load page 1 of this sub-clause
                    navigateToPage(1);
                } else {
                    console.error('CRITICAL: No sub-clause tabs found in DOM');
                    abp.message.error('Unable to load audit questions. No sub-clauses found.');
                }
            }, 300); // 300ms delay to ensure tabs are initialized
        });

        // ====================================================================
        // PAGINATION FUNCTIONS
        // ====================================================================

        /* ----------------------------------------------------------------
           PAGINATION FLOW (EXECUTION ORDER):
           ----------------------------------------------------------------

           === INITIAL PAGE LOAD ===
           1. $(document).ready() - Line 51
              - Finds first sub-clause tab
              - Calls: navigateToPage(1)

           === WHEN USER CLICKS MASTER CLAUSE TAB ===
           1. $('#parentHorizontalTab li').click - Line 367
              - Finds first sub-clause of clicked master clause
              - Calls: navigateToPage(1)

           === WHEN USER CLICKS SUB-CLAUSE TAB ===
           1. $('.InnerUl li').click - Line 392
              - Gets sub-clause ID from clicked tab
              - Sets: currentSubClauseId
              - Calls: navigateToPage(1)

           === WHEN USER CLICKS PAGINATION BUTTON ===
           1. '.btn-page-num'.click - Line 348
              - Gets page number from data-page attribute
              - Calls: navigateToPage(pageNumber)

           2. '.btn-nav-prev'.click - Line 354
              - Decrements currentPage
              - Calls: navigateToPage(currentPage - 1)

           3. '.btn-nav-next'.click - Line 360
              - Increments currentPage
              - Calls: navigateToPage(currentPage + 1)

           === navigateToPage(pageNumber) - Line 230 ===
           1. Gets: currentSubClauseId, planId, internalAuditPlanChecklistId
           2. Validates required fields
           3. Makes AJAX POST to: /App/InternalAuditPlans/AddEditQuestion
              - Sends: PageNumber, ChecklistSubClauseId, InternalAuditPlanChecklistId, PlanId
           4. On Success (Line 259):
              a. Clears busy indicator
              b. Loads HTML into: $("#Qpartial" + ckId)
              c. Executes inline <script> tags from loaded HTML (Line 267-273)
                 - This triggers: $(document).trigger('auditQuestionPartialLoaded')
              d. After 100ms delay (Line 276):
                 - Destroys old CKEDITOR instance
                 - Initializes new CKEDITOR for 'description' textarea

           === 'auditQuestionPartialLoaded' Event Handler - Line 296 ===
           1. Receives pagination data from partial view
           2. Updates variables: currentPage, totalPages, currentSubClauseId
           3. Updates hidden fields: CurrentPage, TotalPages, HasPrevious, HasNext
           4. Calls: loadAnsweredPages(currentSubClauseId, planId, internalAuditPlanChecklistId, callback)

           === loadAnsweredPages() - Line 88 ===
           1. Validates parameters (checklistSubClauseId, planId, internalAuditPlanChecklistId)
           2. Makes AJAX POST to: /App/InternalAuditPlans/GetAnsweredQuestions
              - Sends: checklistSubClauseId, planId, internalAuditPlanChecklistId
           3. On Success (Line 108):
              a. Receives array of answered page numbers (e.g., [1, 3, 5])
              b. Sets: answeredPages = data
              c. Calls: renderPaginationControls()
              d. Executes callback (if provided)
           4. On Error (Line 129):
              a. Sets: answeredPages = []
              b. Calls: renderPaginationControls()
              c. Executes callback (if provided)

           === renderPaginationControls() - Line 140 ===
           1. Builds pagination HTML:
              a. Previous button (enabled/disabled based on currentPage > 1)
              b. Page number buttons (calls renderPageButton for each)
              c. Next button (enabled/disabled based on currentPage < totalPages)
           2. Injects HTML into: $('#paginationButtons' + currentSubClauseId)
              - Each sub-clause has its own pagination container
              - Prevents conflicts when switching between tabs

           === renderPageButton(pageNum) - Line 208 ===
           1. Checks: if pageNum === currentPage â†’ Blue button (active)
           2. Checks: if pageNum in answeredPages â†’ Green button with checkmark
           3. Otherwise: Gray button (unanswered)
           4. Returns HTML for button

           === bindEventHandlers(questionId, form) - Line 419 ===
           1. Called from 'auditQuestionPartialLoaded' event callback
           2. Binds form validation
           3. Binds save button click handler
           4. Binds finding toggle handlers
           5. Binds other question-specific events

           ----------------------------------------------------------------
           KEY TIMING FIX:
           - Pagination rendering happens AFTER answered pages are fetched
           - This ensures all answered questions show GREEN immediately
           ----------------------------------------------------------------
        */

        // Function to load answered pages from backend
        function loadAnsweredPages(checklistSubClauseId, planId, internalAuditPlanChecklistId, callback) {
            debugger;
            // Get SubClauseGuid for JSON-based checklists (helps with unique identification)
            var subClauseGuid = $("#SubClauseGuid").val() || null;
            console.log('loadAnsweredPages called with:', { checklistSubClauseId, planId, internalAuditPlanChecklistId, subClauseGuid, isLoadingAnsweredPages });

            // Prevent concurrent calls
            if (isLoadingAnsweredPages) {
                console.warn('loadAnsweredPages - already loading, skipping duplicate call');
                return;
            }

            if (!checklistSubClauseId || !planId || !internalAuditPlanChecklistId) {
                console.warn('loadAnsweredPages - missing required parameters, rendering pagination without answered status');
                compliantPages = [];
                nonCompliantPages = [];
                notApplicablePages = [];
                notAuditedPages = [];
                communicationPages = [];
                renderPaginationControls();
                if (callback) callback();
                return;
            }

            // Set loading flag
            isLoadingAnsweredPages = true;

            // Load answered pages FIRST, then render pagination
            $.ajax({
                url: abp.appPath + "App/InternalAuditPlans/GetAnsweredQuestions",
                type: 'POST',
                data: {
                    checklistSubClauseId: checklistSubClauseId,
                    planId: planId,
                    internalAuditPlanChecklistId: internalAuditPlanChecklistId,
                    subClauseGuid: subClauseGuid
                },
                success: function (data) {
                    console.log('GetAnsweredQuestions response:', data);
                    console.log('Response type:', typeof data);

                    // NEW: Handle AnsweredPagesStatusDto with CompliantPages, NonCompliantPages, NotApplicablePages, and NotAuditedPages
                    if (data && typeof data === 'object') {
                        // Direct response: { compliantPages: [...], nonCompliantPages: [...], notApplicablePages: [...], notAuditedPages: [...] }
                        if (Array.isArray(data.compliantPages)) {
                            compliantPages = data.compliantPages;
                        } else if (data.result && Array.isArray(data.result.compliantPages)) {
                            // ABP wrapped: { result: { compliantPages: [...], nonCompliantPages: [...], notApplicablePages: [...], notAuditedPages: [...] } }
                            compliantPages = data.result.compliantPages;
                        } else {
                            compliantPages = [];
                        }

                        if (Array.isArray(data.nonCompliantPages)) {
                            nonCompliantPages = data.nonCompliantPages;
                        } else if (data.result && Array.isArray(data.result.nonCompliantPages)) {
                            nonCompliantPages = data.result.nonCompliantPages;
                        } else {
                            nonCompliantPages = [];
                        }

                        if (Array.isArray(data.notApplicablePages)) {
                            notApplicablePages = data.notApplicablePages;
                        } else if (data.result && Array.isArray(data.result.notApplicablePages)) {
                            notApplicablePages = data.result.notApplicablePages;
                        } else {
                            notApplicablePages = [];
                        }

                        if (Array.isArray(data.notAuditedPages)) {
                            notAuditedPages = data.notAuditedPages;
                        } else if (data.result && Array.isArray(data.result.notAuditedPages)) {
                            notAuditedPages = data.result.notAuditedPages;
                        } else {
                            notAuditedPages = [];
                        }

                        if (Array.isArray(data.communicationPages)) {
                            communicationPages = data.communicationPages;
                        } else if (data.result && Array.isArray(data.result.communicationPages)) {
                            communicationPages = data.result.communicationPages;
                        } else {
                            communicationPages = [];
                        }
                    } else {
                        console.warn('GetAnsweredQuestions returned unexpected data format:', data);
                        compliantPages = [];
                        nonCompliantPages = [];
                        notApplicablePages = [];
                        notAuditedPages = [];
                        communicationPages = [];
                    }

                    console.log('Compliant pages (Green):', compliantPages);
                    console.log('Non-Compliant pages (Red):', nonCompliantPages);
                    console.log('Not Applicable pages (Blue):', notApplicablePages);
                    console.log('Not Audited pages (Yellow):', notAuditedPages);

                    // NOW render pagination with color-coded status
                    renderPaginationControls();
                    if (callback) callback();

                    // Clear loading flag
                    isLoadingAnsweredPages = false;
                },
                error: function (xhr, status, error) {
                    console.error('GetAnsweredQuestions failed:', { xhr, status, error });
                    // Render pagination without answered status
                    compliantPages = [];
                    nonCompliantPages = [];
                    notApplicablePages = [];
                    notAuditedPages = [];
                    communicationPages = [];
                    renderPaginationControls();
                    if (callback) callback();

                    // Clear loading flag
                    isLoadingAnsweredPages = false;
                }
            });
        }

        // Function to render pagination controls
        function renderPaginationControls() {
            debugger
            console.log('renderPaginationControls called - currentPage:', currentPage, 'totalPages:', totalPages);

            // Always read current sub-clause ID from hidden field
            var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

            // Use sub-clause-specific pagination container ID
            var paginationButtonsId = '#paginationButtons' + currentSubClauseIdFromField;
            console.log('Pagination container ID:', paginationButtonsId, 'exists:', $(paginationButtonsId).length);

            var paginationHtml = '';

            // Previous button
            var hasPrevious = currentPage > 1;
            if (hasPrevious) {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination btn-nav-prev">';
                paginationHtml += '<i class="fal fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination" disabled>';
                paginationHtml += '<i class="fal fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            }

            // Page numbers (show 5 pages at a time)
            var startPage = Math.max(1, currentPage - 2);
            var endPage = Math.min(totalPages, currentPage + 2);

            console.log('Page range:', { startPage, endPage });

            // First page
            if (startPage > 1) {
                paginationHtml += renderPageButton(1);
                if (startPage > 2) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
            }

            // Page numbers
            for (var i = startPage; i <= endPage; i++) {
                paginationHtml += renderPageButton(i);
            }

            // Last page
            if (endPage < totalPages) {
                if (endPage < totalPages - 1) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
                paginationHtml += renderPageButton(totalPages);
            }

            // Next button
            var hasNext = currentPage < totalPages;
            if (hasNext) {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination btn-nav-next">';
                paginationHtml += 'Next <i class="fal fa-chevron-right"></i>';
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination" disabled>';
                paginationHtml += 'Next <i class="fal fa-chevron-right"></i>';
                paginationHtml += '</button>';
            }

            console.log('Generated HTML length:', paginationHtml.length);
            console.log('First 200 chars of HTML:', paginationHtml ? paginationHtml.substring(0, 200) : 'N/A');

            // Update pagination container (sub-clause-specific)
            if ($(paginationButtonsId).length > 0) {
                $(paginationButtonsId).html(paginationHtml);
                var currentHtml = $(paginationButtonsId).html();
                console.log('After setting HTML, pagination content:', currentHtml ? currentHtml.substring(0, 200) : 'N/A');
            } else {
                console.error('Pagination container not found:', paginationButtonsId);
            }
        }

        // Function to render individual page button
        function renderPageButton(pageNum) {
            debugger;
            var isCurrentPage = (pageNum === currentPage);

            // Check if page is compliant (FindingId = 1), non-compliant (FindingId = 2), not applicable (FindingId = 4), or not audited (FindingId = 3)
            var isCompliant = false;
            var isNonCompliant = false;
            var isNotApplicable = false;
            var isNotAudited = false;

            if (Array.isArray(compliantPages)) {
                isCompliant = compliantPages.indexOf(pageNum) !== -1;
            }

            if (Array.isArray(nonCompliantPages)) {
                isNonCompliant = nonCompliantPages.indexOf(pageNum) !== -1;
            }

            if (Array.isArray(notApplicablePages)) {
                isNotApplicable = notApplicablePages.indexOf(pageNum) !== -1;
            }

            if (Array.isArray(notAuditedPages)) {
                isNotAudited = notAuditedPages.indexOf(pageNum) !== -1;
            }

            var hasCommunication = false;
            if (Array.isArray(communicationPages)) {
                hasCommunication = communicationPages.indexOf(pageNum) !== -1;
            }

            var btnClass = 'btn-default';
            var iconHtml = '';

            if (isCurrentPage) {
                // Current page - Active (primary color)
                btnClass = 'btn-primary active';
            } else if (isCompliant) {
                // Compliant (FindingId = 1) - Green with checkmark
                btnClass = 'btn-answered';
                iconHtml = '<i class="fal fa-check page-check"></i>';
            } else if (isNonCompliant) {
                // Non-Compliant (FindingId = 2) - Red with X
                btnClass = 'btn-noncompliant';
                iconHtml = '<i class="fal fa-times page-cross"></i>';
            } else if (isNotApplicable) {
                // Not Applicable (FindingId = 4) - Blue with info icon
                btnClass = 'btn-notapplicable';
                iconHtml = '<i class="fal fa-info-circle page-info"></i>';
            } else if (isNotAudited) {
                // Not Audited (FindingId = 3) - Yellow with warning icon
                btnClass = 'btn-notaudited';
                iconHtml = '<i class="fal fa-exclamation-triangle page-warning"></i>';
            }
            // else: Unanswered - Gray (btn-default)

            // Communication icon below page number
            var commHtml = hasCommunication ? '<span class="page-comm-icon"><i class="fal fa-comment-alt-lines"></i></span>' : '';

            return '<button type="button" class="btn ' + btnClass + ' btn-pagination btn-page-num" data-page="' + pageNum + '">' +
                iconHtml + pageNum + commHtml + '</button>';
        }

        // Navigate to specific page
        function navigateToPage(pageNumber) {
            debugger;

            // Prevent concurrent navigation calls
            if (isNavigating) {
                console.warn('navigateToPage - already navigating, skipping duplicate call');
                return;
            }

            // Always read from hidden field to ensure we have the correct current sub-clause ID
            var ckId = parseInt($("#ChecklistSubClauseId").val()) || 0;
            var planId = $("#InternalAuditPlanId").val();
            // Try both field IDs (with and without the "1" suffix)
            var internalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId").val() || $("#InternalAuditPlanChecklistId1").val();
            var isViewMode = $("#isView").val() === "1";
            // Get SubClauseGuid for JSON-based checklists (helps with unique identification)
            var subClauseGuid = $("#SubClauseGuid").val() || null;

            console.log('=== navigateToPage called ===');
            console.log('Page Number:', pageNumber);
            console.log('ChecklistSubClauseId (ckId):', ckId, '(from hidden field #ChecklistSubClauseId)');
            console.log('SubClauseGuid:', subClauseGuid, '(from hidden field #SubClauseGuid)');
            console.log('InternalAuditPlanId:', planId, '(from hidden field #InternalAuditPlanId)');
            console.log('InternalAuditPlanChecklistId:', internalAuditPlanChecklistId, '(from #InternalAuditPlanChecklistId or #InternalAuditPlanChecklistId1)');
            console.log('isView field value:', $("#isView").val());
            console.log('isViewMode (computed):', isViewMode);

            // Validate required fields (in view mode, planId and internalAuditPlanChecklistId are optional)
            if (!ckId) {
                console.error('âŒ VALIDATION FAILED: ChecklistSubClauseId (ckId) is missing or 0');
                console.error('Hidden field #ChecklistSubClauseId value:', $("#ChecklistSubClauseId").val());
                abp.message.error('Missing required fields for navigation: ChecklistSubClauseId is missing');
                return;
            }

            if (!isViewMode && (!planId || !internalAuditPlanChecklistId)) {
                console.error('âŒ VALIDATION FAILED: In EDIT mode but missing planId or internalAuditPlanChecklistId');
                console.error('Edit mode requires planId and internalAuditPlanChecklistId');
                console.error('Current values:', { planId: planId, internalAuditPlanChecklistId: internalAuditPlanChecklistId, isViewMode: isViewMode });
                abp.message.error('Missing required fields for navigation: planId or checklistId missing (edit mode)');
                return;
            }

            console.log('âœ… Validation passed - proceeding with navigation');

            // Set navigation lock
            isNavigating = true;

            // Clear old partial view content before loading new question
            var oldckId = parseInt($("#OldChecklistSubClauseId").val()) || 0;

            $("#Qpartial" + oldckId).empty();

            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/AddEditQuestion",
                dataType: "html",
                async: true,
                data: {
                    "PageNumber": pageNumber,
                    "ChecklistSubClauseId": ckId,
                    "InternalAuditPlanChecklistId": internalAuditPlanChecklistId || 0,
                    "PlanId": planId || 0,
                    "Id": 0,
                    "ChecklistMasterClauseId": 0,
                    "SubClauseGuid": subClauseGuid  // Pass GUID for JSON-based checklists
                },
                success: function (data) {
                    debugger
                    console.log('AddEditQuestion success - received HTML length:', data.length);
                    abp.ui.clearBusy();

                    // Load the HTML
                    $("#Qpartial" + ckId).html(data);

                    // Execute inline scripts (jQuery .html() doesn't always execute them)
                    $("#Qpartial" + ckId).find('script').each(function () {
                        try {
                            eval($(this).text());
                        } catch (e) {
                            console.error('Error executing inline script:', e);
                        }
                    });

                    // IMPORTANT: Initialize CKEditor immediately after content is loaded
                    // This fixes the issue where CKEditor doesn't work on first question load
                    setTimeout(function () {
                        console.log('Initializing CKEditor after first load...');

                        // Find form within the specific container (subClauseId)
                        var containerId = "#Qpartial" + ckId;
                        var _$auditQuestionInformationForm = $(containerId).find('form.audit-question-form');

                        console.log('Looking for form in container:', containerId, 'Found:', _$auditQuestionInformationForm.length);

                        if (_$auditQuestionInformationForm.length > 0) {
                            initializeCKEditor(ckId, _$auditQuestionInformationForm);
                        } else {
                            console.warn('Form not found in container:', containerId);
                        }

                        // Load evidence files list after form is loaded
                        loadEvidenceFiles();

                        // Re-initialize drag-and-drop upload zone for new DOM elements
                        initEvidenceUploadZone();
                    }, 200);

                    // Release navigation lock after a short delay to prevent rapid re-triggering
                    setTimeout(function () {
                        isNavigating = false;
                        console.log('Navigation lock released');
                    }, 500);
                },
                error: function (xhr, status, error) {
                    console.error('AddEditQuestion failed:', { xhr, status, error, responseText: xhr.responseText });
                    abp.ui.clearBusy();
                    abp.message.error('Failed to load question. Error: ' + error + ' - ' + xhr.status);

                    // Release navigation lock on error
                    isNavigating = false;
                }
            });
        }

        // ====================================================================
        // CKEDITOR INITIALIZATION
        // ====================================================================

        // Initialize CKEDITOR for the description field within the loaded form
        function initializeCKEditor(ckId, $form) {
            console.log('CKEDITOR initialization starting for ckId:', ckId);

            // Check if CKEDITOR is available
            if (typeof CKEDITOR === 'undefined') {
                console.error('CKEDITOR library not loaded!');
                return;
            }

            // Find description textarea within this specific form
            var $descriptionField = $form.find('textarea#description');
            console.log('Description field found:', $descriptionField.length, 'ID:', $descriptionField.attr('id'));

            if ($descriptionField.length > 0) {
                var descriptionId = $descriptionField.attr('id');

                // Destroy existing instance if it exists
                if (CKEDITOR.instances[descriptionId]) {
                    console.log('Destroying existing CKEDITOR instance:', descriptionId);
                    try {
                        CKEDITOR.instances[descriptionId].destroy(true);
                    } catch (e) {
                        console.error('Error destroying CKEDITOR:', e);
                    }
                }

                // Initialize CKEDITOR for this specific textarea
                try {
                    // Detect RTL mode from HTML dir attribute or lang attribute
                    var isRTL = $('html').attr('dir') === 'rtl' ||
                               $('html').attr('lang') === 'ar' ||
                               $('html').attr('lang') === 'ar-SA';

                    var editor = CKEDITOR.replace($descriptionField[0], {
                        height: '100px',
                        contentsLangDirection: isRTL ? 'rtl' : 'ltr',  // Set text direction based on page language
                        // Simplified toolbar with only essential tools
                        toolbar: [
                            { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline'] },
                            { name: 'paragraph', items: ['NumberedList', 'BulletedList'] },
                            { name: 'links', items: ['Link'] },
                            { name: 'tools', items: ['Maximize'] }
                        ],
                        removeButtons: '',
                        removePlugins: 'elementspath',
                        resize_enabled: false
                    });
                    console.log('CKEDITOR initialized successfully for:', descriptionId, 'Editor:', editor, 'Direction:', isRTL ? 'RTL' : 'LTR');

                    // Auto-save on blur (when user clicks outside the editor)
                    editor.on('blur', function() {
                        console.log('CKEditor blur event - auto-saving...');

                        // Check if in view mode - don't save
                        var isViewMode = $("#isView").val() === "1";
                        if (isViewMode) {
                            console.log('View mode - skipping auto-save on blur');
                            return;
                        }

                        // Get current finding ID from checked radio button
                        var currentFindingId = $("input[name='findingId']:checked").val();
                        if (!currentFindingId) {
                            console.log('No finding selected - skipping auto-save on blur');
                            return;
                        }

                        // Get question ID from hidden field
                        var questionId = $("#QuestionId").val();
                        if (questionId && typeof window['save' + questionId] === 'function') {
                            window['save' + questionId](currentFindingId);
                        }
                    });
                } catch (e) {
                    console.error('Error initializing CKEDITOR:', e);
                }
            } else {
                console.warn('Description textarea not found within form. Looking for all textareas:');
                $form.find('textarea').each(function () {
                    console.log('  Found textarea:', $(this).attr('id'), $(this).attr('name'));
                });
            }
        }

        // ====================================================================
        // EVENT HANDLERS
        // ====================================================================

        // Listen for partial view loaded event
        $(document).on('auditQuestionPartialLoaded', function (event, paginationData) {
            console.log('Event received - auditQuestionPartialLoaded:', paginationData);
            debugger;

            var isViewMode = paginationData.isView === "1";

            // Update pagination state
            currentPage = paginationData.currentPage;
            totalPages = paginationData.totalPages;
            // DO NOT update currentSubClauseId here - it's already set correctly before navigateToPage() is called
            // If we update it here, it causes issues when the server returns data for a different subclause
            // currentSubClauseId = paginationData.checklistSubClauseId;

            console.log('Pagination state:', { currentPage: currentPage, totalPages: totalPages, currentSubClauseId: currentSubClauseId, isViewMode: isViewMode });

            // Update hidden fields
            $("#CurrentPage").val(currentPage);
            $("#TotalPages").val(totalPages);
            $("#HasPrevious").val(paginationData.hasPrevious ? "1" : "0");
            $("#HasNext").val(paginationData.hasNext ? "1" : "0");

            // Update communication context for the new question
            var questionGuid = paginationData.questionGuid || $("#QuestionGuid").val();
            var checklistId = paginationData.checklistId || $("#InternalAuditPlanChecklistId").val();
            if (questionGuid && checklistId) {
                updateQuestionContext(questionGuid, checklistId);
            }

            if (isViewMode) {
                // In view mode, render simple pagination without color-coding
                console.log('View mode - rendering simple pagination without colors');

                // Hide the legend in view mode
                $("#paginationLegend" + currentSubClauseId).hide();

                compliantPages = [];
                nonCompliantPages = [];
                notApplicablePages = [];
                notAuditedPages = [];
                renderPaginationControls();

                // Find form within the specific container (subClauseId)
                var containerId = "#Qpartial" + currentSubClauseId;
                var _$auditQuestionInformationForm = $(containerId).find('form.audit-question-form');

                console.log('View Mode - Looking for form in container:', containerId, 'Found:', _$auditQuestionInformationForm.length);

                if (_$auditQuestionInformationForm.length > 0) {
                    _$auditQuestionInformationForm.validate();
                    initializeCKEditor(currentSubClauseId, _$auditQuestionInformationForm);
                    bindEventHandlers(paginationData.questionId, _$auditQuestionInformationForm);
                }
            } else {
                // Edit mode - load answered pages and render with color-coding
                var planId = $("#InternalAuditPlanId").val();
                var internalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId").val();

                // Always read current sub-clause ID from hidden field
                var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

                console.log('Calling loadAnsweredPages with:', { currentSubClauseId: currentSubClauseIdFromField, planId: planId, internalAuditPlanChecklistId: internalAuditPlanChecklistId });
                debugger;
                loadAnsweredPages(currentSubClauseIdFromField, planId, internalAuditPlanChecklistId, function () {
                    console.log('Pagination rendered successfully');

                    // Find form within the specific container (subClauseId)
                    var containerId = "#Qpartial" + currentSubClauseId;
                    var _$auditQuestionInformationForm = $(containerId).find('form.audit-question-form');

                    console.log('Edit Mode - Looking for form in container:', containerId, 'Found:', _$auditQuestionInformationForm.length);

                    if (_$auditQuestionInformationForm.length > 0) {
                        _$auditQuestionInformationForm.validate();

                        // Initialize CKEDITOR after partial view is fully loaded
                        initializeCKEditor(currentSubClauseId, _$auditQuestionInformationForm);

                        // Bind event handlers
                        bindEventHandlers(paginationData.questionId, _$auditQuestionInformationForm);
                    }
                });
            }
        });

        // Pagination button click handler
        $(document).on('click', '.btn-page-num', function () {
            var pageNumber = $(this).data('page');
            navigateToPage(pageNumber);
        });

        $(document).on('click', '.btn-nav-prev', function () {
            if (currentPage > 1) {
                navigateToPage(currentPage - 1);
            }
        });

        $(document).on('click', '.btn-nav-next', function () {
            if (currentPage < totalPages) {
                navigateToPage(currentPage + 1);
            }
        });

        // OLD TAB HANDLERS REMOVED - Using custom tab system in the initialization section above

        // ====================================================================
        // BIND EVENT HANDLERS FOR EACH QUESTION
        // ====================================================================
        function bindEventHandlers(questionId, _$auditQuestionInformationForm) {
            var ChecklistSubClauseId = $("#ChecklistSubClauseId1").val();
            var InternalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId").val();

            //// Event: ChecklistProgress
            //abp.event.on('app.ChecklistProgress', function (data) {
            //    debugger;
            //    abp.ui.setBusy();
            //    $.ajax({
            //        url: abp.appPath + "App/InternalAuditPlans/ChecklistProgress",
            //        type: 'POST',
            //        datatype: 'html',
            //        data: { ChecklistSubClauseId: data.ChecklistSubClauseId, InternalAuditPlanChecklistId: data.InternalAuditPlanChecklistId, isProcess: data.isProcess, isOverall: data.isOverall },
            //        success: function (dataR) {
            //            abp.ui.clearBusy();
            //            if (dataR) {
            //                $("#chkqProg").html(dataR);
            //            }
            //        }
            //    });
            //});

            //// Event: AuditQuestionProfile
            //abp.event.on('app.AuditQuestionProfile', function (data) {
            //    debugger;
            //    abp.ui.setBusy();
            //    $.ajax({
            //        url: abp.appPath + "App/InternalAuditPlans/AuditQuestionProfile",
            //        type: 'POST',
            //        datatype: 'html',
            //        data: { Id: data.Id, ChecklistSubClauseId: data.ChecklistSubClauseId, InternalAuditPlanChecklistId: data.InternalAuditPlanChecklistId, IsProcess: data.IsProcess },
            //        success: function (dataR) {
            //            abp.ui.clearBusy();
            //            if (dataR) {
            //                $("#auditQ").html(dataR);
            //            }
            //        }
            //    });
            //});

            // Save function
            window['save' + questionId] = function (id) {
                if (!_$auditQuestionInformationForm.valid()) {
                    return;
                }

                // Find CKEDITOR instance scoped to this form
                var $descriptionField = _$auditQuestionInformationForm.find('#description');
                var descriptionId = $descriptionField.attr('id');
                var editorInstance = CKEDITOR.instances[descriptionId];

                if (!editorInstance) {
                    console.error('CKEDITOR instance not found for:', descriptionId);
                    abp.notify.error('Editor not initialized');
                    return;
                }

                var messageLength = editorInstance.getData().replace(/<[^>]*>/gi, '').length;
                if (!messageLength) {
                    abp.notify.warn(app.localize('DescriptionIsRequired'));
                    return;
                }

                $descriptionField.val(editorInstance.getData());
                $("#InternalAuditPlanChecklistId").val($("#InternalAuditPlanChecklistId1").val())

                abp.ui.setBusy();

                // Check if a new file is selected
                var fileInput = document.getElementById('evidenceFile');
                var hasNewFile = fileInput && fileInput.files && fileInput.files.length > 0;

                // If there's a new file, upload it first
                if (hasNewFile) {
                    var formData = new FormData();
                    formData.append('file', fileInput.files[0]);
                    formData.append('folderName', 'AuditQuestions');

                    $.ajax({
                        url: abp.appPath + 'api/services/app/AuditQuestions/UploadQuestionEvidenceFile',
                        type: 'POST',
                        data: formData,
                        processData: false,
                        contentType: false,
                        success: function(fileUrl) {
                            // File uploaded successfully, now save the question
                            var fileName = fileInput.files[0].name;
                            var fileExtension = '.' + fileName.split('.').pop();
                            var fileNameWithoutExt = fileName.substring(0, fileName.lastIndexOf('.'));

                            // Update form fields with file info
                            $('#existingFilePath').val(fileUrl);
                            $('#existingFileName').val(fileNameWithoutExt);
                            $('#existingFileExtension').val(fileExtension);

                            // Serialize form and save
                            var auditQuestion = _$auditQuestionInformationForm.serializeFormToObject();
                            auditQuestion.filePath = fileUrl;
                            auditQuestion.fileName = fileNameWithoutExt;
                            auditQuestion.fileExtension = fileExtension;

                            saveQuestion(auditQuestion);
                        },
                        error: function() {
                            abp.notify.error(app.localize('FileUploadFailed'));
                            abp.ui.clearBusy();
                        }
                    });
                } else {
                    // No new file, just save the question
                    var auditQuestion = _$auditQuestionInformationForm.serializeFormToObject();
                    saveQuestion(auditQuestion);
                }

                // Helper function to save question
                function saveQuestion(auditQuestion) {
                    _auditQuestionsService.createOrEdit(auditQuestion).done(function (data) {
                        $("#Id").val(data);
                        abp.notify.success(app.localize('SavedSuccessfully'));

                        // reportFinding is now set BEFORE save (in findingId change handler), so no need to set it here

                        //  abp.event.trigger('app.ChecklistProgress', { ChecklistSubClauseId: ChecklistSubClauseId, InternalAuditPlanChecklistId: InternalAuditPlanChecklistId, isProcess: false, isOverall: false });
                        //  abp.event.trigger('app.AuditQuestionProfile', { Id: data, ChecklistSubClauseId: ChecklistSubClauseId, InternalAuditPlanChecklistId: InternalAuditPlanChecklistId, isProcess: false, isOverall: false });

                        // Option B: Reload the current page to show saved data fresh from database
                        // This will update the form, progress bar, and pagination status (green button)
                        console.log('Save successful - reloading current page:', currentPage);
                        navigateToPage(currentPage);
                    }).always(function () {
                        abp.ui.clearBusy();
                    });
                }
            };

            // Finding ID change handler
            $("input[name = 'findingId']").off('click').on('click', function (e) {
                e.stopImmediatePropagation();

                // Check if in view mode - prevent saving
                var isViewMode = $("#isView").val() === "1";
                if (isViewMode) {
                    console.log('View mode - preventing save on findingId change');
                    e.preventDefault();
                    return false;
                }
                debugger
                var id = this.value;

                // Find CKEDITOR instance scoped to this form
                var $descriptionField = _$auditQuestionInformationForm.find('#description');
                var descriptionId = $descriptionField.attr('id');
                var editorInstance = CKEDITOR.instances[descriptionId];

                if (!editorInstance) {
                    console.error('CKEDITOR instance not found for finding handler:', descriptionId);
                    return;
                }

                // Show Report Finding toggle for Compliant and Non-Compliant
                if (id == 1 || id == 2) {
                    $("#isFinding").show();
                    window.reportFindingChangedProgrammatically = true;
                    $("input[name='reportFinding']").prop("checked", true);

                    // Only track pending finding for Non-Compliant (id == 2)
                    if (id == 2) {
                        window.pendingFindingForCompliantNonCompliant = true;
                        window.findingWasSavedForQuestion = false;
                    } else {
                        // Compliant - no pending finding modal needed
                        window.pendingFindingForCompliantNonCompliant = false;
                    }

                    var messageLength = editorInstance.getData().replace(/<[^>]*>/gi, '').length;
                    if (!messageLength) {
                        editorInstance.setData($(this).data("label"));
                    }
                } else {
                    $("#isFinding").hide();
                    // Set reportFinding = false when not Compliant or Non-Compliant
                    window.reportFindingChangedProgrammatically = true;
                    $("input[name='reportFinding']").prop("checked", false);
                    window.pendingFindingForCompliantNonCompliant = false;

                    var messageLength = editorInstance.getData().replace(/<[^>]*>/gi, '').length;
                    if (!messageLength) {
                        editorInstance.setData($(this).data("label"));
                    }
                }

                // For Non-Compliant: Temporarily set reportFinding to false before save (will be set true only after finding is saved)
                // For Compliant: Save with reportFinding = true directly
                var originalReportFindingState = $("input[name='reportFinding']").prop("checked");
                if (id == 2) {
                    // Non-Compliant: save as false first, will be true after finding modal saves
                    window.reportFindingChangedProgrammatically = true;
                    $("input[name='reportFinding']").prop("checked", false);
                }

                // Save the question
                window['save' + questionId](id);

                // Restore the visual state for Non-Compliant
                if (id == 2) {
                    window.reportFindingChangedProgrammatically = true;
                    $("input[name='reportFinding']").prop("checked", originalReportFindingState);
                }

                // ONLY for Non-Compliant (id == 2), open finding modal after save
                if (id == 2) {
                    // Open finding modal after a small delay to ensure save completes
                    setTimeout(function() {
                        var planId = $("#InternalAuditPlanId").val();
                        var qId = $("#QuestionId").val();
                        var SubClauseText = $("#SubClauseText").val();
                        var AuditScheduleId = $("#AuditScheduleId").val();
                        var ChecklistType = $("#ChecklistType").val();
                        var InternalAuditChecklistId = $("#InternalAuditPlanChecklistId").val();
                        var questionGuid = $("#QuestionGuid").val() || "";

                        _createOrEditModal.open({
                            planId: planId,
                            InternalAuditChecklistId: InternalAuditChecklistId,
                            qId: qId,
                            SubClauseText: SubClauseText,
                            AuditScheduleId: AuditScheduleId,
                            ChecklistType: ChecklistType,
                            questionGuid: questionGuid
                        });
                    }, 500);
                }
            });

            // Finish button handler
            $("button[name = 'isfinish']").off('click').on('click', function (e) {
                var Id = this.id;
                e.stopImmediatePropagation()
                abp.ui.setBusy();
                $.ajax({
                    type: "POST",
                    url: abp.appPath + "App/InternalAuditPlans/IsFinish",
                    dataType: "html",
                    data: {
                        "AuditTypeId": $("#InternalAuditPlanId").val(),
                        "IsProcess": false,
                    },
                    success: function (data) {
                        debugger;
                        abp.ui.clearBusy();
                        var obj = JSON.parse(data);
                        total = (parseInt(obj.result.clq) - parseInt(obj.result.aq));
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSureToFinish') + " " + total + " " + app.localize('outof') + " " + obj.result.clq + " " + app.localize('questionsarenotanswered'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    _internalAuditSchedulesService.createOrEdit({
                                        id: Id,
                                        status: 6
                                    }).done(function (data) {
                                        abp.ui.clearBusy();
                                        window.location = "/App/InternalAuditSchedules/";
                                    })
                                }
                            }
                        );
                    }
                });
            });

            // Report finding change handler - using XLModalManager for full screen option
            var _createOrEditModal = new app.XLModalManager({
                viewUrl: abp.appPath + 'App/AuditFindings/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditAuditFindingModal'
            });

            // Track if finding modal was opened by user clicking checkbox (not by Non-Compliant selection)
            var findingModalOpenedByCheckbox = false;
            var findingWasSaved = false;

            $(document).off('change', "input[name='reportFinding']").on('change', "input[name='reportFinding']", function (event, state) {
                debugger;
                event.stopImmediatePropagation();

                // Skip if this change was triggered programmatically (not by user click)
                if (window.reportFindingChangedProgrammatically) {
                    window.reportFindingChangedProgrammatically = false;
                    return;
                }

                var planId = $("#InternalAuditPlanId").val()
                var id = $("#Id").val()  // Database-based AuditQuestion ID
                var qId = $("#QuestionId").val()  // Checklist Question ID
                var SubClauseText = $("#SubClauseText").val()
                var AuditScheduleId = $("#AuditScheduleId").val()
                var ChecklistType = $("#ChecklistType").val()
                var InternalAuditChecklistId = $("#InternalAuditPlanChecklistId").val()

                // For JSON-based checklists, check QuestionGuid instead of database Id
                var questionGuid = $("#QuestionGuid").val() || "";
                var isJsonBased = questionGuid != "";

                // Check if question has been answered (either database-based or JSON-based)
                if (id != "" || isJsonBased) {
                    if (event.target.checked) {
                        // Track that modal was opened by checkbox click
                        findingModalOpenedByCheckbox = true;
                        findingWasSaved = false;

                        _createOrEditModal.open({
                            planId: planId,
                            InternalAuditChecklistId: InternalAuditChecklistId,
                            qId: qId,
                            SubClauseText: SubClauseText,
                            AuditScheduleId: AuditScheduleId,
                            ChecklistType: ChecklistType,
                            questionGuid: questionGuid  // ✅ Pass questionGuid for JSON-based checklists
                        });
                    } else {
                        var id = $("#QuestionId").val();
                        deleteAuditFinding(id);
                    }
                } else {
                    $("input[name='reportFinding']").prop("checked", false)
                }
            });

            // Listen for Bootstrap modal hidden event to detect if modal was closed without saving
            $(document).off('hidden.bs.modal', '.CreateOrEditAuditFindingModal').on('hidden.bs.modal', '.CreateOrEditAuditFindingModal', function () {
                // If finding wasn't saved (either from checkbox click or Compliant/Non-Compliant selection), revert toggle
                if ((findingModalOpenedByCheckbox || window.pendingFindingForCompliantNonCompliant) && !findingWasSaved && !window.findingWasSavedForQuestion) {
                    console.log('Finding modal closed without saving - reverting reportFinding to false');
                    window.reportFindingChangedProgrammatically = true;
                    $("input[name='reportFinding']").prop("checked", false);
                }
                findingModalOpenedByCheckbox = false;
                window.pendingFindingForCompliantNonCompliant = false;
            });

            function deleteAuditFinding(auditFinding) {
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _auditFindingsService.delete({
                                id: auditFinding
                            }).done(function () {
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        } else {
                            $("input[name='reportFinding']").prop("checked", true)
                        }
                    }
                );
            }

            $(".findingview").off('click').on('click', function () {
                debugger;
                var planId = $("#InternalAuditPlanId").val()
                var qId = $("#QuestionId").val()
                var SubClauseText = $("#SubClauseText").val()
                var AuditScheduleId = $("#AuditScheduleId").val()
                var ChecklistType = $("#ChecklistType").val()
                var InternalAuditChecklistId = $("#InternalAuditPlanChecklistId").val()
                var questionGuid = $("#QuestionGuid").val() || "";  // ✅ Get QuestionGuid for JSON-based checklists

                _createOrEditModal.open({ id: this.id, InternalAuditChecklistId: InternalAuditChecklistId, planId: planId, qId: qId, SubClauseText: SubClauseText, AuditScheduleId: AuditScheduleId, ChecklistType: ChecklistType, questionGuid: questionGuid, Isview: true });
            });

            // ✅ Listen for finding modal save event - only then set reportFinding = true and save
            abp.event.on('app.createOrEditAuditFindingModalSaved', function () {
                console.log('Finding saved - now saving question with reportFinding = true');

                // Mark that finding was saved (so modal close handler doesn't revert toggle)
                findingWasSaved = true;
                window.findingWasSavedForQuestion = true;

                // Set reportFinding checkbox to true (without triggering change event)
                window.reportFindingChangedProgrammatically = true;
                $("input[name='reportFinding']").prop("checked", true);

                // Save the question with reportFinding = true
                var currentFindingId = $("input[name='findingId']:checked").val();
                if (currentFindingId) {
                    window['save' + questionId](currentFindingId);
                }

                // Clear the pending flags
                window.pendingFindingForCompliantNonCompliant = false;
            });
        }

       
    });
})();
