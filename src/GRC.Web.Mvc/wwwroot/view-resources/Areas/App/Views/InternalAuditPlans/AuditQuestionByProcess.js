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

        // Process and Sub-clause tracking - initialized from hidden fields, kept in sync
        var currentSubClauseId = 0;
        var previousSubClauseId = 0;
        var currentProcessId = 0;
        var previousProcessId = 0;

        // Initialize IDs from hidden fields on page load
        $(document).ready(function () {
            currentSubClauseId = parseInt($("#ChecklistSubClauseId").val()) || 0;
            previousSubClauseId = parseInt($("#OldChecklistSubClauseId").val()) || 0;
            currentProcessId = parseInt($("#OrganizationProcessId").val()) || 0;
            previousProcessId = parseInt($("#OldOrganizationProcessId").val()) || 0;
            console.log('✅ Process-based audit initialized:', { currentSubClauseId, previousSubClauseId, currentProcessId, previousProcessId });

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
                    if (result.success) {
                        abp.notify.success(app.localize('FilesUploadedSuccessfully'));

                        // Clear file input
                        $('#evidenceFiles').val('');
                        $('#evidenceSelectedFiles').hide();

                        // Reload files list
                        loadEvidenceFiles();
                    }
                },
                error: function() {
                    abp.notify.error(app.localize('FileUploadFailed'));
                },
                complete: function() {
                    abp.ui.clearBusy();
                }
            });
        });

        // Load evidence files list
        function loadEvidenceFiles() {
            var auditQuestionId = $("#currentAuditQuestionId").val();
            var questionGuid = $("#QuestionGuid").val() || $("#currentQuestionGuid").val();
            var checklistId = $("#InternalAuditPlanChecklistId").val() || $("#currentInternalAuditPlanChecklistId").val();
            var isJsonBased = $("#isJsonBasedChecklist").val() === "true" || (questionGuid && questionGuid.length > 0);

            if (!auditQuestionId && !questionGuid) {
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
                    renderEvidenceFilesList(result.result.files);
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

            // Update vertical tab (sub-clause/process) indicator
            var activeVerticalTab = $('.vertical-nav .nav-link.active');
            if (activeVerticalTab.length && !activeVerticalTab.find('.comm-indicator').length) {
                activeVerticalTab.append('<i class="fal fa-comment-alt-lines comm-indicator ml-1"></i>');
                activeVerticalTab.attr('data-has-communications', 'true');
            }

            // Update horizontal tab (department) indicator
            var activeHorizontalTab = $('.horizontal-nav .nav-link.active');
            if (activeHorizontalTab.length && !activeHorizontalTab.find('.comm-indicator').length) {
                activeHorizontalTab.append('<i class="fal fa-comment-alt-lines comm-indicator ml-1"></i>');
                activeHorizontalTab.attr('data-has-communications', 'true');
            }
        }

        // SignalR handler for real-time communication updates
        // Uses ABP event system - triggered by chat.signalr.js when getAuditCommunication is received
        abp.event.on('app.audit.communicationReceived', function(data) {
            var currentQuestionGuid = $("#QuestionGuid").val() || $("#currentQuestionGuid").val();

            // If the received communication is for the current question, refresh the panel
            if (data.questionGuid === currentQuestionGuid && typeof CommunicationPanel !== 'undefined') {
                CommunicationPanel.refresh();

                // Show notification for new message
                abp.notify.info('New message received', 'Communication Update');

                // Update unread badge
                var unreadCount = CommunicationPanel.getUnreadCount();
                if (unreadCount > 0) {
                    $('#commUnreadBadge').text(unreadCount).show();
                }

                // Update communication indicators on tabs and pagination
                updateCommunicationIndicators();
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

        // ====================================================================
        // TAB CLICK HANDLERS - Custom tab system
        // ====================================================================
        function initializeCustomTabs() {
            console.log('Initializing custom tab system for Process-based audit...');

            // Horizontal tabs (Process tabs)
            $('.horizontal-nav .nav-link').on('click', function (e) {
                e.preventDefault();
                e.stopPropagation();
                e.stopImmediatePropagation();

                // Prevent duplicate loading if already navigating
                if (isNavigating) {
                    console.log('Already navigating, ignoring horizontal tab click');
                    return false;
                }

                var $this = $(this);
                var target = $this.data('tab-target');
                var processId = $this.data('process-id');

                console.log('Process tab clicked:', { target: target, processId: processId });

                // Update active state
                $('.horizontal-nav .nav-link').removeClass('active');
                $this.addClass('active');

                // Show target content - handle ALL responsive classes
                $('.horizontal-tab-content .tab-pane').removeClass('active resp-tab-content-active').addClass('resp-accordion-closed');
                $(target).addClass('active resp-tab-content-active').removeClass('resp-accordion-closed');

                // Also update mobile accordion headers
                $('h2.resp-accordion.master-accordion').removeClass('resp-tab-active');
                $('h2.resp-accordion.master-accordion[data-process-id="' + processId + '"]').addClass('resp-tab-active');

                // Clear ALL Qpartial containers to prevent duplicate content
                $('[id$="Qpartial"]').empty();
                $('[id*="Qpartial"]').empty();
                $('[id^="paginationButtons"]').empty();

                // Update hidden field for process ID and clear sub-clause ID to force reload
                $('#OrganizationProcessId').val(processId);
                $('#ChecklistSubClauseId').val(0);
                currentProcessId = processId;
                currentSubClauseId = 0;

                // Auto-click the first vertical tab (sub-clause) in the new process
                var $firstSubClause = $(target).find('.vertical-nav .nav-link').first();
                if ($firstSubClause.length > 0) {
                    console.log('Auto-clicking first sub-clause in new process');
                    $firstSubClause.trigger('click');
                }

                return false;
            });

            // Vertical tabs (Sub-clause/Department tabs)
            $('.vertical-nav .nav-link').on('click', function (e) {
                // IMPORTANT: Ignore clicks on risk and dependency icons - let event bubble to document handler
                if ($(e.target).hasClass('risk-icon') || $(e.target).closest('.risk-icon').length > 0) {
                    console.log('Risk icon clicked, ignoring tab handler and allowing event to bubble');
                    return; // Just return without preventDefault/stopPropagation so event bubbles to document
                }

                if ($(e.target).hasClass('dependency-icon') || $(e.target).closest('.dependency-icon').length > 0) {
                    console.log('Dependency icon clicked, ignoring tab handler and allowing event to bubble');
                    return; // Just return without preventDefault/stopPropagation so event bubbles to document
                }

                // Prevent duplicate loading if already navigating
                if (isNavigating) {
                    console.log('Already navigating, ignoring vertical tab click');
                    return false;
                }

                e.preventDefault();
                e.stopPropagation();
                e.stopImmediatePropagation();

                var $this = $(this);
                var target = $this.data('tab-target');
                var processId = $this.data('process-id');
                var departmentId = $this.data('department-id');
                var departmentName = $this.data('department-name');

                console.log('Sub-clause tab clicked:', {
                    target: target,
                    processId: processId,
                    departmentId: departmentId,
                    departmentName: departmentName
                });

                // Update active state within this vertical nav
                $this.closest('.vertical-nav').find('.nav-link').removeClass('active');
                $this.addClass('active');

                // Show target content within this vertical tab content area
                $this.closest('.vertical-tabs-container').find('.vertical-tab-content .tab-pane').removeClass('active');
                $(target).addClass('active');

                // Clear old content before loading new
                var oldProcessId = parseInt($('#OldOrganizationProcessId').val()) || 0;
                var oldSubClauseId = parseInt($('#OldChecklistSubClauseId').val()) || 0;
                if (oldProcessId && oldSubClauseId) {
                    $('#' + oldProcessId + 'Qpartial' + oldSubClauseId).empty();
                    $('#paginationButtons' + oldProcessId + '_' + oldSubClauseId).empty();
                }
                // Also clear the NEW target container before loading to prevent duplicates
                $('#' + processId + 'Qpartial' + departmentId).empty();
                $('#paginationButtons' + processId + '_' + departmentId).empty();

                // Store old IDs before updating
                $('#OldOrganizationProcessId').val(currentProcessId);
                $('#OldChecklistSubClauseId').val(currentSubClauseId);

                // Update hidden fields
                $('#ChecklistSubClauseId').val(departmentId);
                $('#SubClauseText').val(departmentName);
                $('#OrganizationProcessId').val(processId);
                currentSubClauseId = departmentId;
                currentProcessId = processId;

                // Load questions for this sub-clause via AJAX
                console.log('Loading questions for process:', processId, 'sub-clause:', departmentId);
                loadFirstQuestion(processId, departmentId);

                return false;
            });

            console.log('Custom tabs initialized successfully');
        }

        // Helper function to load first question when tab is clicked
        function loadFirstQuestion(processId, subClauseId) {
            console.log('loadFirstQuestion called with:', { processId: processId, subClauseId: subClauseId });

            // Update global state
            currentProcessId = processId;
            currentSubClauseId = subClauseId;
            currentPage = 1;

            // Call navigateToPage with page 1
            navigateToPage(1);
        }

        // Initialize custom tabs
        initializeCustomTabs();

        // ====================================================================
        // MOBILE ACCORDION HANDLERS (Easy Responsive Tabs style with slideUp/slideDown)
        // ====================================================================

        // Master accordion click handler (for switching between processes on mobile)
        $(document).on('click', 'h2.resp-accordion.master-accordion', function() {
            var $this = $(this);
            var processId = $this.data('process-id');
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
            $('.horizontal-nav .nav-link[data-process-id="' + processId + '"]').addClass('active');

            // Update hidden fields
            $("#OrganizationProcessId").val(processId);
            currentProcessId = processId;

            // Clear current sub-clause to force reload
            $("#ChecklistSubClauseId").val(0);
            currentSubClauseId = 0;

            // Click the first clause accordion within this process (after slide completes)
            setTimeout(function() {
                var $firstClauseAccordion = $tabContent.find('h2.resp-accordion.clause-accordion').first();
                if ($firstClauseAccordion.length && !$firstClauseAccordion.hasClass('resp-tab-active')) {
                    $firstClauseAccordion.click();
                }
            }, 300);
        });

        // Clause accordion click handler (for switching between departments on mobile)
        $(document).on('click', 'h2.resp-accordion.clause-accordion', function() {
            var $this = $(this);
            var processId = $this.data('process-id');
            var departmentId = $this.data('department-id');
            var departmentName = $this.data('department-name');
            var $tabContent = $this.next('.department-content');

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
            $container.find('.department-content').slideUp().removeClass('resp-tab-content-active').addClass('resp-accordion-closed');

            // Open this accordion with slide animation
            $this.addClass('resp-tab-active');
            $tabContent.slideDown().addClass('resp-tab-content-active').removeClass('resp-accordion-closed');

            // Also update the desktop vertical tab
            $this.closest('.vertical-tabs-container').find('.vertical-nav .nav-link').removeClass('active');
            $this.closest('.vertical-tabs-container').find('.vertical-nav .nav-link[data-department-id="' + departmentId + '"]').addClass('active');

            // Get current values from hidden fields
            var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

            // Skip reload if clicking the same sub-clause
            if (departmentId == currentSubClauseIdFromField && processId == currentProcessId) {
                console.log('Same department accordion clicked, skipping reload');
                return;
            }

            console.log('=== DEPARTMENT ACCORDION CLICKED ===');
            console.log('Process ID:', processId);
            console.log('Department ID:', departmentId);

            // Update hidden fields
            var oldSubClauseId = currentSubClauseIdFromField;
            $("#OldChecklistSubClauseId").val(oldSubClauseId);
            $("#ChecklistSubClauseId").val(departmentId);
            $("#OldOrganizationProcessId").val(currentProcessId);
            $("#OrganizationProcessId").val(processId);
            $("#SubClauseText").val(departmentName);
            previousSubClauseId = oldSubClauseId;
            currentSubClauseId = departmentId;
            currentProcessId = processId;

            // Clear old partial content
            if (oldSubClauseId && oldSubClauseId != 0) {
                var oldProcessId = parseInt($("#OldOrganizationProcessId").val()) || currentProcessId;
                $("#" + oldProcessId + "Qpartial" + oldSubClauseId).empty();
            }

            // Load first question of this department
            navigateToPage(1);
        });

        // ====================================================================
        // INITIAL PAGE LOAD - Load first question of first process/sub-clause
        // ====================================================================
        $(document).ready(function () {
            console.log('Document ready - loading first question (Process-Based)');

            setTimeout(function () {
                var firstProcess = $('.horizontal-nav .nav-link.active').first();
                if (firstProcess.length === 0) {
                    firstProcess = $('.horizontal-nav .nav-link').first();
                }

                if (firstProcess.length > 0) {
                    var processId = parseInt(firstProcess.data('process-id')) || 0;

                    if (!processId) {
                        console.error('CRITICAL: First process tab has invalid process-id:', firstProcess.data('process-id'));
                        abp.message.error('Unable to load audit questions. Invalid process ID.');
                        return;
                    }

                    var processTabId = firstProcess.data('tab-target');
                    var firstSubClause = $(processTabId + ' .vertical-nav .nav-link').first();

                    if (firstSubClause.length > 0) {
                        var subClauseId = parseInt(firstSubClause.data('department-id')) || 0;
                        console.log('First sub-clause:', { processId: processId, subClauseId: subClauseId });

                        if (!subClauseId) {
                            console.error('CRITICAL: First sub-clause has invalid department-id:', firstSubClause.data('department-id'));
                            abp.message.error('Unable to load audit questions. Invalid sub-clause ID format.');
                            return;
                        }

                        var planId = $("#InternalAuditPlanId").val();
                        var planChecklistId = $("#InternalAuditPlanChecklistId1").val();
                        var isViewMode = $("#isView").val() === "1";

                        console.log('Loading first question for process/subClause:', { processId, subClauseId, planId, planChecklistId, isViewMode });

                        $("#OldChecklistSubClauseId").val(0);
                        $("#ChecklistSubClauseId").val(subClauseId);
                        $("#OldOrganizationProcessId").val(0);
                        $("#OrganizationProcessId").val(processId);

                        previousSubClauseId = 0;
                        currentSubClauseId = subClauseId;
                        previousProcessId = 0;
                        currentProcessId = processId;

                        $("#SubClauseText").val(firstSubClause.text());

                        console.log('Initial load - Current Process:', currentProcessId, 'SubClause:', currentSubClauseId, 'View Mode:', isViewMode);

                        navigateToPage(1);
                    } else {
                        console.error('CRITICAL: No sub-clause tabs found under first process ID:', processId);
                        abp.message.error('Unable to load audit questions. No sub-clauses found.');
                    }
                } else {
                    console.error('CRITICAL: No process tabs found in DOM');
                    abp.message.error('Unable to load audit questions. No processes found.');
                }
            }, 300);
        });

        // ====================================================================
        // PROCESS RISK INDICATORS - Load risk icons for process tabs
        // ====================================================================
        function loadProcessRiskIndicators() {
            var _internalAuditPlansService = abp.services.app.internalAuditPlans;

            // Extract all sub-clause/activity names from vertical tabs
            var activityNames = [];
            $('.vertical-nav .nav-link').each(function() {
                var activityName = $(this).data('department-name');
                if (activityName) {
                    activityNames.push(activityName);
                }
            });

            if (activityNames.length === 0) {
                console.log('No activity names found for risk checking');
                return;
            }

            console.log('Checking risks for activities:', activityNames);

            // AJAX call to get risk counts
            // Note: Pass array directly, not wrapped in object
            _internalAuditPlansService.getProcessRiskCounts(
                activityNames  // Pass array directly as parameter
            ).done(function(result) {
                console.log('Risk counts received:', result);

                // Add risk icons to matching tabs
                result.forEach(function(item) {
                    // Find the tab with matching activity name
                    $('.vertical-nav .nav-link').each(function() {
                        var $tab = $(this);
                        var tabActivityName = $tab.data('department-name');

                        if (tabActivityName === item.activityName && item.riskCount > 0) {
                            // Get department data from tab
                            var tabDepartmentId = $tab.data('department-id');
                            var tabDepartmentName = $tab.data('department-name');

                            // Add warning icon with count badge and dependency icon
                            var iconHtml = ' <i class="fas fa-exclamation-triangle text-danger risk-icon" ' +
                                         'data-activity-id="' + item.activityId + '" ' +
                                         'data-activity-name="' + item.activityName + '" ' +
                                         'style="cursor: pointer; margin-left: 5px;" ' +
                                         'title="Click to view ' + item.riskCount + ' risk(s)"></i> ' +
                                '<span class="badge1 border border-dark text-dark" style="float: inline-end;">' + item.riskCount + '</span>' +
                                ' <i class="fas fa-link text-primary dependency-icon" ' +
                                'data-department-id="' + tabDepartmentId + '" ' +
                                'data-department-name="' + tabDepartmentName + '" ' +
                                'title="View dependencies" style="cursor: pointer; margin-left: 5px;"></i>';

                            $tab.append(iconHtml);
                        }
                    });
                });

            }).fail(function() {
                console.error('Failed to load process risk indicators');
            });
        }

        // Click handler for risk icons
        $(document).on('click', '.risk-icon', function (e) {
            debugger
            e.preventDefault();
            e.stopPropagation();
            e.stopImmediatePropagation();

            var activityId = $(this).data('activity-id');
            var activityName = $(this).data('activity-name');

            console.log('Risk icon clicked:', { activityId: activityId, activityName: activityName });

            // Open process risks modal
            _openProcessRisksModal.open({ id: activityId, Activityname: activityName });

        });

        // Click handler for dependency icons
        $(document).on('click', '.dependency-icon', function (e) {
            e.preventDefault();
            e.stopPropagation();
            e.stopImmediatePropagation();
            var processId = $(this).data('department-id');
            var processName = $(this).data('department-name');

            console.log('Dependency icon clicked:', { activityId: processId, activityName: processName });
            _ViewDependencyModal.open({ processId, processName });

          
            // TODO: Implement dependency modal/functionality here
         //   abp.message.info('Dependency functionality - Department: ' + departmentName);

        });

        var _ViewDependencyModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/BIProcesses/ViewDependencyModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIProcesses/_ViewBIProcessModal.js',
            modalClass: 'ViewBIProcessModal'
        });
        var _openProcessRisksModal = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/CreateOrEditModal',
            //  scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskHazardModal'
        });
        //function openProcessRisksModal(activityId, activityName) {
        //    // TODO: Implement modal opening
        //    console.log('Opening risks modal for:', activityName, '(ID:', activityId, ')');
        //    abp.message.info('Risk modal will be implemented next. Activity: ' + activityName);
        //}

        // Load risk indicators after page is fully loaded
        $(document).ready(function() {
            setTimeout(function() {
                loadProcessRiskIndicators();
            }, 500); // Small delay to ensure all tabs are rendered
        });

        // ====================================================================
        // PAGINATION FUNCTIONS
        // ====================================================================

        function loadAnsweredPages(checklistSubClauseId, organizationProcessId, planId, internalAuditPlanChecklistId, callback) {
            debugger;
            console.log('loadAnsweredPages (Process) called with:', { checklistSubClauseId, organizationProcessId, planId, internalAuditPlanChecklistId, isLoadingAnsweredPages });

            if (isLoadingAnsweredPages) {
                console.warn('loadAnsweredPages - already loading, skipping duplicate call');
                return;
            }

            if (!checklistSubClauseId || !organizationProcessId || !planId || !internalAuditPlanChecklistId) {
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

            isLoadingAnsweredPages = true;

            $.ajax({
                url: abp.appPath + "App/InternalAuditPlans/GetAnsweredQuestionsForProcess",
                type: 'POST',
                data: {
                    checklistSubClauseId: checklistSubClauseId,
                    organizationProcessId: organizationProcessId,
                    planId: planId,
                    internalAuditPlanChecklistId: internalAuditPlanChecklistId
                },
                success: function (data) {
                    console.log('GetAnsweredQuestionsForProcess response:', data);
                    console.log('Response type:', typeof data);

                    if (data && typeof data === 'object') {
                        if (Array.isArray(data.compliantPages)) {
                            compliantPages = data.compliantPages;
                        } else if (data.result && Array.isArray(data.result.compliantPages)) {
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
                        console.warn('GetAnsweredQuestionsForProcess returned unexpected data format:', data);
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

                    renderPaginationControls();
                    if (callback) callback();

                    isLoadingAnsweredPages = false;
                },
                error: function (xhr, status, error) {
                    console.error('GetAnsweredQuestionsForProcess failed:', { xhr, status, error });
                    compliantPages = [];
                    nonCompliantPages = [];
                    notApplicablePages = [];
                    notAuditedPages = [];
                    communicationPages = [];
                    renderPaginationControls();
                    if (callback) callback();

                    isLoadingAnsweredPages = false;
                }
            });
        }

        function renderPaginationControls() {
            debugger
            console.log('renderPaginationControls (Process) called - currentPage:', currentPage, 'totalPages:', totalPages);
            console.log('Using IDs from globals:', { currentProcessId: currentProcessId, currentSubClauseId: currentSubClauseId });

            var paginationButtonsId = '#paginationButtons' + currentProcessId + '_' + currentSubClauseId;
            console.log('Pagination container ID:', paginationButtonsId, 'exists:', $(paginationButtonsId).length);

            var paginationHtml = '';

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

            var startPage = Math.max(1, currentPage - 2);
            var endPage = Math.min(totalPages, currentPage + 2);

            console.log('Page range:', { startPage, endPage });

            if (startPage > 1) {
                paginationHtml += renderPageButton(1);
                if (startPage > 2) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
            }

            for (var i = startPage; i <= endPage; i++) {
                paginationHtml += renderPageButton(i);
            }

            if (endPage < totalPages) {
                if (endPage < totalPages - 1) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
                paginationHtml += renderPageButton(totalPages);
            }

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

            if ($(paginationButtonsId).length > 0) {
                $(paginationButtonsId).html(paginationHtml);
                var currentHtml = $(paginationButtonsId).html();
                console.log('After setting HTML, pagination content:', currentHtml ? currentHtml.substring(0, 200) : 'N/A');
            } else {
                console.error('Pagination container not found:', paginationButtonsId);
            }
        }

        function renderPageButton(pageNum) {
            debugger;
            var isCurrentPage = (pageNum === currentPage);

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
                btnClass = 'btn-primary active';
            } else if (isCompliant) {
                btnClass = 'btn-answered';
                iconHtml = '<i class="fal fa-check page-check"></i>';
            } else if (isNonCompliant) {
                btnClass = 'btn-noncompliant';
                iconHtml = '<i class="fal fa-times page-cross"></i>';
            } else if (isNotApplicable) {
                btnClass = 'btn-notapplicable';
                iconHtml = '<i class="fal fa-info-circle page-info"></i>';
            } else if (isNotAudited) {
                btnClass = 'btn-notaudited';
                iconHtml = '<i class="fal fa-exclamation-triangle page-warning"></i>';
            }

            // Communication icon below page number
            var commHtml = hasCommunication ? '<span class="page-comm-icon"><i class="fal fa-comment-alt-lines"></i></span>' : '';

            return '<button type="button" class="btn ' + btnClass + ' btn-pagination btn-page-num" data-page="' + pageNum + '">' +
                iconHtml + pageNum + commHtml + '</button>';
        }

        function navigateToPage(pageNumber) {
            debugger;

            if (isNavigating) {
                console.warn('navigateToPage - already navigating, skipping duplicate call');
                return;
            }

            var subClauseId = parseInt($("#ChecklistSubClauseId").val()) || 0;
            var processId = parseInt($("#OrganizationProcessId").val()) || 0;
            var planId = $("#InternalAuditPlanId").val();
            var internalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId1").val();
            var isViewMode = $("#isView").val() === "1";

            console.log('=== navigateToPage (Process) called ===');
            console.log('Page Number:', pageNumber);
            console.log('OrganizationProcessId:', processId, '(from hidden field #OrganizationProcessId)');
            console.log('ChecklistSubClauseId:', subClauseId, '(from hidden field #ChecklistSubClauseId)');
            console.log('InternalAuditPlanId:', planId, '(from hidden field #InternalAuditPlanId)');
            console.log('InternalAuditPlanChecklistId:', internalAuditPlanChecklistId, '(from #InternalAuditPlanChecklistId1)');
            console.log('isView field value:', $("#isView").val());
            console.log('isViewMode (computed):', isViewMode);

            if (!subClauseId || !processId) {
                console.error('❌ VALIDATION FAILED: subClauseId or processId is missing or 0');
                console.error('Hidden field values:', {
                    '#ChecklistSubClauseId': $("#ChecklistSubClauseId").val(),
                    '#OrganizationProcessId': $("#OrganizationProcessId").val()
                });
                abp.message.error('Missing required fields for navigation: Process ID or SubClause ID missing');
                return;
            }

            if (!isViewMode && (!planId || !internalAuditPlanChecklistId)) {
                console.error('❌ VALIDATION FAILED: In EDIT mode but missing planId or internalAuditPlanChecklistId');
                console.error('Current values:', { planId: planId, internalAuditPlanChecklistId: internalAuditPlanChecklistId, isViewMode: isViewMode });
                abp.message.error('Missing required fields for navigation: planId or checklistId missing (edit mode)');
                return;
            }

            console.log('✅ Validation passed - proceeding with navigation');

            isNavigating = true;

            var oldProcessId = parseInt($("#OldOrganizationProcessId").val()) || 0;
            var oldSubClauseId = parseInt($("#OldChecklistSubClauseId").val()) || 0;

            if (oldProcessId && oldSubClauseId) {
                $("#" + oldProcessId + "Qpartial" + oldSubClauseId).empty();
            }

            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/AddEditQuestionByProcess",
                dataType: "html",
                async: true,
                data: {
                    "pageNumber": pageNumber,
                    "checklistSubClauseId": subClauseId,
                    "organizationProcessId": processId,
                    "internalAuditPlanChecklistId": internalAuditPlanChecklistId || 0,
                    "planId": planId || 0,
                    "id": 0
                },
                success: function (data) {
                    debugger
                    console.log('AddEditQuestionByProcess success - received HTML length:', data.length);
                    abp.ui.clearBusy();

                    $("#" + processId + "Qpartial" + subClauseId).html(data);

                    $("#" + processId + "Qpartial" + subClauseId).find('script').each(function () {
                        try {
                            eval($(this).text());
                        } catch (e) {
                            console.error('Error executing inline script:', e);
                        }
                    });

                    setTimeout(function () {
                        console.log('Initializing CKEditor after first load...');

                        // Find form within the specific container (processId + subClauseId)
                        var containerId = "#" + processId + "Qpartial" + subClauseId;
                        var _$auditQuestionInformationForm = $(containerId).find('form.audit-question-form');

                        console.log('Looking for form in container:', containerId, 'Found:', _$auditQuestionInformationForm.length);

                        if (_$auditQuestionInformationForm.length > 0) {
                            initializeCKEditor(processId, subClauseId, _$auditQuestionInformationForm);
                        } else {
                            console.warn('Form not found in container:', containerId);
                        }

                        // Load evidence files list after form is loaded
                        loadEvidenceFiles();

                        // Re-initialize drag-and-drop upload zone for new DOM elements
                        initEvidenceUploadZone();
                    }, 200);

                    setTimeout(function () {
                        isNavigating = false;
                        console.log('Navigation lock released');
                    }, 500);
                },
                error: function (xhr, status, error) {
                    console.error('AddEditQuestionByProcess failed:', { xhr, status, error, responseText: xhr.responseText });
                    abp.ui.clearBusy();
                    abp.message.error('Failed to load question. Error: ' + error + ' - ' + xhr.status);

                    isNavigating = false;
                }
            });
        }

        // ====================================================================
        // CKEDITOR INITIALIZATION
        // ====================================================================
        function initializeCKEditor(processId, subClauseId, $form) {
            console.log('CKEDITOR initialization starting for Process:', processId, 'SubClause:', subClauseId);

            if (typeof CKEDITOR === 'undefined') {
                console.error('CKEDITOR library not loaded!');
                return;
            }

            var $descriptionField = $form.find('textarea#description');
            console.log('Description field found:', $descriptionField.length, 'ID:', $descriptionField.attr('id'));

            if ($descriptionField.length > 0) {
                var descriptionId = $descriptionField.attr('id');

                if (CKEDITOR.instances[descriptionId]) {
                    console.log('Destroying existing CKEDITOR instance:', descriptionId);
                    try {
                        CKEDITOR.instances[descriptionId].destroy(true);
                    } catch (e) {
                        console.error('Error destroying CKEDITOR:', e);
                    }
                }

                try {
                    var isRTL = $('html').attr('dir') === 'rtl' ||
                               $('html').attr('lang') === 'ar' ||
                               $('html').attr('lang') === 'ar-SA';

                    var editor = CKEDITOR.replace($descriptionField[0], {
                        height: '100px',
                        contentsLangDirection: isRTL ? 'rtl' : 'ltr',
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
                console.warn('Description textarea not found within form.');
            }
        }

        // ====================================================================
        // EVENT HANDLERS
        // ====================================================================

        $(document).on('auditQuestionByProcessPartialLoaded', function (event, paginationData) {
            console.log('Event received - auditQuestionByProcessPartialLoaded:', paginationData);
            debugger;

            var isViewMode = paginationData.isView === "1";

            currentPage = paginationData.currentPage;
            totalPages = paginationData.totalPages;

            console.log('Pagination state:', { currentPage: currentPage, totalPages: totalPages, currentProcessId: currentProcessId, currentSubClauseId: currentSubClauseId, isViewMode: isViewMode });

            $("#CurrentPage").val(currentPage);
            $("#TotalPages").val(totalPages);
            $("#HasPrevious").val(paginationData.hasPrevious ? "1" : "0");
            $("#HasNext").val(paginationData.hasNext ? "1" : "0");

            var currentProcessIdFromField = paginationData.organizationProcessId;
            var currentSubClauseIdFromField = paginationData.checklistSubClauseId;

            console.log('IDs from paginationData:', { processId: currentProcessIdFromField, subClauseId: currentSubClauseIdFromField });

            // Update communication context for the new question
            var questionGuid = paginationData.questionGuid || $("#QuestionGuid").val();
            var checklistId = paginationData.checklistId || $("#InternalAuditPlanChecklistId").val() || $("#InternalAuditPlanChecklistId1").val();
            if (questionGuid && checklistId) {
                updateQuestionContext(questionGuid, checklistId);
            }

            if (isViewMode) {
                setTimeout(function() {
                    $("#paginationLegend" + currentProcessIdFromField + "_" + currentSubClauseIdFromField).hide();

                    compliantPages = [];
                    nonCompliantPages = [];
                    notApplicablePages = [];
                    notAuditedPages = [];

                    currentProcessId = currentProcessIdFromField;
                    currentSubClauseId = currentSubClauseIdFromField;

                    renderPaginationControls();
                }, 100);

                // Find form within the specific container (processId + subClauseId)
                var containerId = "#" + currentProcessIdFromField + "Qpartial" + currentSubClauseIdFromField;
                var _$auditQuestionInformationForm = $(containerId).find('form.audit-question-form');

                console.log('View Mode - Looking for form in container:', containerId, 'Found:', _$auditQuestionInformationForm.length);

                if (_$auditQuestionInformationForm.length > 0) {
                    _$auditQuestionInformationForm.validate();
                    initializeCKEditor(currentProcessIdFromField, currentSubClauseIdFromField, _$auditQuestionInformationForm);
                    bindEventHandlers(paginationData.questionId, _$auditQuestionInformationForm);
                }
            } else {
                var planId = $("#InternalAuditPlanId").val();
                var internalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId1").val();

                console.log('Calling loadAnsweredPages with:', { currentProcessId: currentProcessIdFromField, currentSubClauseId: currentSubClauseIdFromField, planId: planId, internalAuditPlanChecklistId: internalAuditPlanChecklistId });

                currentProcessId = currentProcessIdFromField;
                currentSubClauseId = currentSubClauseIdFromField;

                setTimeout(function() {
                    debugger;
                    loadAnsweredPages(currentSubClauseIdFromField, currentProcessIdFromField, planId, internalAuditPlanChecklistId, function () {
                        console.log('Pagination rendered successfully');

                        // Find form within the specific container (processId + subClauseId)
                        var containerId = "#" + currentProcessIdFromField + "Qpartial" + currentSubClauseIdFromField;
                        var _$auditQuestionInformationForm = $(containerId).find('form.audit-question-form');

                        console.log('Edit Mode - Looking for form in container:', containerId, 'Found:', _$auditQuestionInformationForm.length);

                        if (_$auditQuestionInformationForm.length > 0) {
                            _$auditQuestionInformationForm.validate();

                            initializeCKEditor(currentProcessIdFromField, currentSubClauseIdFromField, _$auditQuestionInformationForm);

                            bindEventHandlers(paginationData.questionId, _$auditQuestionInformationForm);
                        }
                    });
                }, 100);
            }
        });

        $(document).on('click', '.btn-page-num', function (e) {
            e.stopPropagation();
            e.stopImmediatePropagation();
            
            var pageNumber = $(this).data('page');
            navigateToPage(pageNumber);
            
            return false;
        });

        $(document).on('click', '.btn-nav-prev', function (e) {
            e.stopPropagation();
            e.stopImmediatePropagation();
            
            if (currentPage > 1) {
                navigateToPage(currentPage - 1);
            }
            
            return false;
        });

        $(document).on('click', '.btn-nav-next', function (e) {
            e.stopPropagation();
            e.stopImmediatePropagation();
            
            if (currentPage < totalPages) {
                navigateToPage(currentPage + 1);
            }
            
            return false;
        });

        $(document).on('click', '.OuterUl li', function (e) {
            e.stopPropagation();
            e.stopImmediatePropagation();
            
            if ($(e.target).closest('.InnerUl').length > 0) {
                console.log('Click is inside InnerUl (sub-clause area), ignoring master process handler');
                return false;
            }

            console.log('=== MASTER PROCESS CLICKED (Process-Based Handler) ===');
            debugger;

            var newProcessId = parseInt($(this).attr('id')) || 0;
            console.log('Master Process ID:', newProcessId);

            setTimeout(function () {
                var firstSubClause = $("#InnerUl-" + newProcessId + " li").first();
                $("#InnerUl-" + newProcessId).find('li.resp-tab-active').removeClass("resp-tab-active");
                $("#InnerUl-" + newProcessId).css({ 'height': '500px', 'overflow-y': 'scroll' });

                firstSubClause.addClass("resp-tab-active");

                if (firstSubClause.length > 0) {
                    var tabId = firstSubClause.attr('id');
                    console.log('First sub-clause tab ID:', tabId);

                    var ids = tabId.split("-");
                    var newSubClauseId = parseInt(ids[2]) || 0;
                    console.log('Parsed first sub-clause ID:', newSubClauseId);

                    var currentProcessIdFromField = parseInt($("#OrganizationProcessId").val()) || 0;
                    var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

                    console.log('Current IDs from hidden fields:', {
                        processId: currentProcessIdFromField,
                        subClauseId: currentSubClauseIdFromField
                    });

                    if (newProcessId == currentProcessIdFromField && newSubClauseId == currentSubClauseIdFromField) {
                        console.log('Same process+sub-clause already loaded, skipping');
                        return false;
                    }

                    var planId = $("#InternalAuditPlanId").val();
                    var planChecklistId = $("#InternalAuditPlanChecklistId1").val();
                    var isViewMode = $("#isView").val() === "1";

                    console.log('Master process navigation parameters:', {
                        newProcessId: newProcessId,
                        newSubClauseId: newSubClauseId,
                        planId: planId,
                        planChecklistId: planChecklistId,
                        isViewMode: isViewMode
                    });

                    if (currentProcessIdFromField && currentSubClauseIdFromField) {
                        console.log('Clearing old process+sub-clause content:', currentProcessIdFromField, currentSubClauseIdFromField);
                        $("#" + currentProcessIdFromField + "Qpartial" + currentSubClauseIdFromField).empty();
                        $("#paginationButtons" + currentProcessIdFromField + "_" + currentSubClauseIdFromField).empty();
                    }

                    $("#OldOrganizationProcessId").val(currentProcessIdFromField);
                    $("#OrganizationProcessId").val(newProcessId);
                    $("#OldChecklistSubClauseId").val(currentSubClauseIdFromField);
                    $("#ChecklistSubClauseId").val(newSubClauseId);

                    previousProcessId = currentProcessIdFromField;
                    currentProcessId = newProcessId;
                    previousSubClauseId = currentSubClauseIdFromField;
                    currentSubClauseId = newSubClauseId;

                    console.log('Updated hidden fields:', {
                        OrganizationProcessId: newProcessId,
                        ChecklistSubClauseId: newSubClauseId
                    });
                    console.log('Verify hidden field values:', {
                        OrganizationProcessId: $("#OrganizationProcessId").val(),
                        ChecklistSubClauseId: $("#ChecklistSubClauseId").val()
                    });

                    $("#SubClauseText").val(firstSubClause.text());

                    console.log('Calling navigateToPage(1) from master process handler');
                    navigateToPage(1);
                }
            }, 200);
            
            return false;
        });

        $(document).on('click touchstart', '.InnerUl li', function (e) {
            e.preventDefault();
            e.stopPropagation();
            e.stopImmediatePropagation();
            debugger;

            var tabId = $(this).attr('id');
            console.log('=== SUB-CLAUSE TAB CLICKED (Process-Based) ===');
            console.log('Tab ID:', tabId);

            var ids = tabId.split("-");
            console.log('Tab ID split by "-":', ids);

            var newProcessId = parseInt(ids[0]) || 0;
            var newSubClauseId = parseInt(ids[2]) || 0;

            console.log('NEW IDs from tab:', { newProcessId: newProcessId, newSubClauseId: newSubClauseId });

            if (!newProcessId || !newSubClauseId) {
                console.error('CRITICAL: Invalid tab ID format. Cannot parse process/sub-clause IDs:', { tabId: tabId, ids: ids });
                abp.message.error('Invalid sub-clause tab. Unable to load question.');
                return false;
            }

            var currentProcessIdFromField = parseInt($("#OrganizationProcessId").val()) || 0;
            var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

            console.log('CURRENT IDs from hidden fields:', {
                currentProcessIdFromField: currentProcessIdFromField,
                currentSubClauseIdFromField: currentSubClauseIdFromField
            });

            if (newProcessId == currentProcessIdFromField && newSubClauseId == currentSubClauseIdFromField) {
                console.log('Same process+sub-clause clicked, skipping reload');
                return false;
            }

            console.log('Different sub-clause detected - proceeding with navigation');

            var planId = $("#InternalAuditPlanId").val();
            var planChecklistId = $("#InternalAuditPlanChecklistId1").val();
            var isViewMode = $("#isView").val() === "1";

            console.log('Switching from process', currentProcessId, 'subClause', currentSubClauseId, 'to process', newProcessId, 'subClause', newSubClauseId, 'View Mode:', isViewMode);

            var oldProcessId = parseInt($("#OrganizationProcessId").val()) || 0;
            var oldSubClauseId = parseInt($("#ChecklistSubClauseId").val()) || 0;
            if (oldProcessId && oldSubClauseId) {
                console.log('Clearing old process+sub-clause content:', oldProcessId, oldSubClauseId);
                $("#" + oldProcessId + "Qpartial" + oldSubClauseId).empty();
                $("#paginationButtons" + oldProcessId + "_" + oldSubClauseId).empty();
            }

            $("#OldOrganizationProcessId").val(currentProcessId);
            $("#OrganizationProcessId").val(newProcessId);
            $("#OldChecklistSubClauseId").val(currentSubClauseId);
            $("#ChecklistSubClauseId").val(newSubClauseId);

            previousProcessId = currentProcessId;
            currentProcessId = newProcessId;
            previousSubClauseId = currentSubClauseId;
            currentSubClauseId = newSubClauseId;

            console.log('Updated IDs - Old Process:', previousProcessId, 'Old SubClause:', previousSubClauseId, 'Current Process:', currentProcessId, 'Current SubClause:', currentSubClauseId);
            $("#SubClauseText").val($(this).text());

            $("#OrganizationProessId1").val(newProcessId);
            $("#OrganizationProcessIdold").val(previousProcessId);

            console.log('Calling navigateToPage(1) for process:', newProcessId, 'sub-clause:', newSubClauseId);
            navigateToPage(1);
            
            return false;
        });

        // ====================================================================
        // BIND EVENT HANDLERS FOR EACH QUESTION
        // ====================================================================
        function bindEventHandlers(questionId, _$auditQuestionInformationForm) {
            var ChecklistSubClauseId = $("#ChecklistSubClauseId1").val();
            var InternalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId").val();
            var OrganizationProcessId = $("#OrganizationProessId1").val();

            window['save' + questionId] = function (id) {
                if (!_$auditQuestionInformationForm.valid()) {
                    return;
                }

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

                            saveQuestion(auditQuestion, id);
                        },
                        error: function() {
                            abp.notify.error(app.localize('FileUploadFailed'));
                            abp.ui.clearBusy();
                        }
                    });
                } else {
                    // No new file, just save the question
                    var auditQuestion = _$auditQuestionInformationForm.serializeFormToObject();
                    saveQuestion(auditQuestion, id);
                }

                // Helper function to save question
                function saveQuestion(auditQuestion, findingId) {
                    _auditQuestionsService.createOrEdit(auditQuestion).done(function (data) {
                        $("#Id").val(data);
                        abp.notify.success(app.localize('SavedSuccessfully'));

                        if (findingId == 2) {
                            $("input[name='reportFinding']").prop("checked", true)
                            $("input[name='reportFinding']").trigger('change')
                        }

                        console.log('Save successful - reloading current page:', currentPage);
                        navigateToPage(currentPage);
                    }).always(function () {
                        abp.ui.clearBusy();
                    });
                }
            };

            $("input[name = 'findingId']").off('click').on('click', function (e) {
                e.stopPropagation();
                e.stopImmediatePropagation();

                var isViewMode = $("#isView").val() === "1";
                if (isViewMode) {
                    console.log('View mode - preventing save on findingId change');
                    e.preventDefault();
                    return false;
                }

                var id = this.value;

                var $descriptionField = _$auditQuestionInformationForm.find('#description');
                var descriptionId = $descriptionField.attr('id');
                var editorInstance = CKEDITOR.instances[descriptionId];

                if (!editorInstance) {
                    console.error('CKEDITOR instance not found for finding handler:', descriptionId);
                    return false;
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

                return false;
            });

            $("button[name = 'isfinish']").off('click').on('click', function (e) {
                e.stopPropagation();
                e.stopImmediatePropagation();
                
                var Id = this.id;
                abp.ui.setBusy();
                $.ajax({
                    type: "POST",
                    url: abp.appPath + "App/InternalAuditPlans/IsFinish",
                    dataType: "html",
                    data: {
                        "AuditTypeId": $("#InternalAuditPlanId").val(),
                        "IsProcess": true,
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
                
                return false;
            });

            // Using XLModalManager for full screen option
            var _createOrEditModal = new app.XLModalManager({
                viewUrl: abp.appPath + 'App/AuditFindings/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditAuditFindingModal'
            });

            // Track if finding modal was opened by user clicking checkbox (not by Compliant/Non-Compliant selection)
            var findingModalOpenedByCheckbox = false;
            var findingWasSaved = false;

            $(document).off('change', "input[name='reportFinding']").on('change', "input[name='reportFinding']", function (event, state) {
                debugger;
                event.stopPropagation();
                event.stopImmediatePropagation();

                // Skip if this change was triggered programmatically (not by user click)
                if (window.reportFindingChangedProgrammatically) {
                    window.reportFindingChangedProgrammatically = false;
                    return false;
                }

                var planId = $("#InternalAuditPlanId").val()
                var id = $("#Id").val()
                var qId = $("#QuestionId").val()
                var SubClauseText = $("#SubClauseText").val()
                var AuditScheduleId = $("#AuditScheduleId").val()
                var ChecklistType = $("#ChecklistType").val()
                var OrganizationProcessId = $("#OrganizationProessId1").val()
                var InternalAuditChecklistId = $("#InternalAuditPlanChecklistId").val()

                var questionGuid = $("#QuestionGuid").val() || "";
                var isJsonBased = questionGuid != "";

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
                            OrganizationProcessId: OrganizationProcessId,
                            questionGuid: questionGuid
                        });
                    } else {
                        var id = $("#QuestionId").val();
                        deleteAuditFinding(id);
                    }
                } else {
                    $("input[name='reportFinding']").prop("checked", false)
                }

                return false;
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

            $(".findingview").off('click').on('click', function (e) {
                e.stopPropagation();
                e.stopImmediatePropagation();

                debugger;
                var planId = $("#InternalAuditPlanId").val()
                var qId = $("#QuestionId").val()
                var SubClauseText = $("#SubClauseText").val()
                var AuditScheduleId = $("#AuditScheduleId").val()
                var ChecklistType = $("#ChecklistType").val()
                var OrganizationProcessId = $("#OrganizationProessId1").val()
                var InternalAuditChecklistId = $("#InternalAuditPlanChecklistId").val()
                var questionGuid = $("#QuestionGuid").val() || "";

                _createOrEditModal.open({ id: this.id, InternalAuditChecklistId: InternalAuditChecklistId, planId: planId, qId: qId, SubClauseText: SubClauseText, AuditScheduleId: AuditScheduleId, ChecklistType: ChecklistType, OrganizationProcessId: OrganizationProcessId, questionGuid: questionGuid, Isview: true });

                return false;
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

        var _createOrEditComment = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/UpdateCommentVC',
            modalClass: 'EditKeyResult'
        });
        $(document).on('click', '.plancomments', function (e) {
            e.stopPropagation();
            e.stopImmediatePropagation();
            
            var id = this.id;
            _createOrEditComment.open({ MasterRecordId: id });
            
            return false;
        });
    });
})();