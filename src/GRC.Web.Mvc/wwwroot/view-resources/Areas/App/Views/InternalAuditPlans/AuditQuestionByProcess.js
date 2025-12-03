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
        var isLoadingAnsweredPages = false; // Flag to prevent concurrent AJAX calls
        var isNavigating = false; // Flag to prevent concurrent navigation calls

        // Process and Sub-clause tracking - initialized from hidden fields, kept in sync
        // Hidden fields are the source of truth: #ChecklistSubClauseId, #OldChecklistSubClauseId, #OrganizationProcessId, #OldOrganizationProcessId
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
        });

        var config = {
            switchBarSimple: 'Basic',
            switchBarReach: 'Full',
            switchBarDefault: 'Basic',
            toolbar: 'Basic',
            extraPlugins: 'switchbar'
        };

        // ====================================================================
        // TAB CLICK HANDLERS - Custom tab system (no plugin)
        // ====================================================================
        function initializeCustomTabs() {
            console.log('Initializing custom tab system for Process-based audit...');

            // Horizontal tabs (Process tabs)
            $('.horizontal-nav .nav-link').on('click', function (e) {
                e.preventDefault();
                var $this = $(this);
                var target = $this.data('tab-target');
                var processId = $this.data('process-id');

                console.log('Process tab clicked:', { target: target, processId: processId });

                // Update active state
                $('.horizontal-nav .nav-link').removeClass('active');
                $this.addClass('active');

                // Show target content
                $('.horizontal-tab-content .tab-pane').removeClass('active');
                $(target).addClass('active');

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
            });

            // Vertical tabs (Sub-clause/Department tabs)
            $('.vertical-nav .nav-link').on('click', function (e) {
                e.preventDefault();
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

                // Update hidden fields
                $('#ChecklistSubClauseId').val(departmentId);
                $('#SubClauseText').val(departmentName);
                $('#OrganizationProcessId').val(processId);
                currentSubClauseId = departmentId;
                currentProcessId = processId;

                // Load questions for this sub-clause via AJAX
                console.log('Loading questions for process:', processId, 'sub-clause:', departmentId);
                loadFirstQuestion(processId, departmentId);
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

        // Initialize custom tabs (new system without plugin)
        initializeCustomTabs();

        // ====================================================================
        // INITIAL PAGE LOAD - Load first question of first process/sub-clause
        // ====================================================================
        $(document).ready(function () {
            console.log('Document ready - loading first question (Process-Based)');

            // Small delay to ensure DOM is fully rendered
            setTimeout(function () {
                // Get the first process tab (using new custom tab selectors)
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

                    // Find first sub-clause under this process (in the active tab pane)
                    var processTabId = firstProcess.data('tab-target');
                    var firstSubClause = $(processTabId + ' .vertical-nav .nav-link').first();

                    if (firstSubClause.length > 0) {
                        // Get sub-clause ID from data attribute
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

                        // Update BOTH hidden fields AND JS variables (no old ID on initial load)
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

                        // Load page 1 of this process/sub-clause
                        navigateToPage(1);
                    } else {
                        console.error('CRITICAL: No sub-clause tabs found under first process ID:', processId);
                        abp.message.error('Unable to load audit questions. No sub-clauses found.');
                    }
                } else {
                    console.error('CRITICAL: No process tabs found in DOM');
                    abp.message.error('Unable to load audit questions. No processes found.');
                }
            }, 300); // 300ms delay to ensure tabs are initialized
        });

        // ====================================================================
        // PAGINATION FUNCTIONS
        // ====================================================================

        /* ----------------------------------------------------------------
           PAGINATION FLOW (EXECUTION ORDER) - Process-based version:
           ----------------------------------------------------------------

           === INITIAL PAGE LOAD ===
           1. $(document).ready() - Line 75
              - Finds first process and first sub-clause
              - Calls: navigateToPage(1)

           === WHEN USER CLICKS MASTER PROCESS TAB ===
           1. $('.OuterUl li').click - Line 520
              - Finds first sub-clause of clicked process
              - Sets: currentProcessId, currentSubClauseId
              - Calls: navigateToPage(1)

           === WHEN USER CLICKS SUB-CLAUSE TAB ===
           1. $('.InnerUl li').click - Line 581
              - Gets process ID and sub-clause ID from clicked tab
              - Sets: currentProcessId, currentSubClauseId
              - Calls: navigateToPage(1)

           === WHEN USER CLICKS PAGINATION BUTTON ===
           1. '.btn-page-num'.click - Line 493
              - Gets page number from data-page attribute
              - Calls: navigateToPage(pageNumber)

           2. '.btn-nav-prev'.click - Line 499
              - Decrements currentPage
              - Calls: navigateToPage(currentPage - 1)

           3. '.btn-nav-next'.click - Line 505
              - Increments currentPage
              - Calls: navigateToPage(currentPage + 1)

           === navigateToPage(pageNumber) - Line 367 ===
           1. Gets: currentSubClauseId, currentProcessId, planId, internalAuditPlanChecklistId
           2. Validates required fields
           3. Makes AJAX POST to: /App/InternalAuditPlans/AddEditQuestionByProcess
              - Sends: pageNumber, ChecklistSubClauseId, OrganizationProcessId, InternalAuditPlanChecklistId, PlanId
           4. On Success (Line 393):
              a. Clears busy indicator
              b. Loads HTML into: $("#" + processId + "Qpartial" + subClauseId)
              c. Executes inline <script> tags from loaded HTML
                 - This triggers: $(document).trigger('auditQuestionByProcessPartialLoaded')
              d. After 100ms delay:
                 - Destroys old CKEDITOR instance
                 - Initializes new CKEDITOR for 'description' textarea

           === 'auditQuestionByProcessPartialLoaded' Event Handler - Line 424 ===
           1. Receives pagination data from partial view
           2. Updates variables: currentPage, totalPages, currentProcessId, currentSubClauseId
           3. Updates hidden fields: CurrentPage, TotalPages, HasPrevious, HasNext
           4. Calls: loadAnsweredPages(currentSubClauseId, currentProcessId, planId, internalAuditPlanChecklistId, callback)

           === loadAnsweredPages() - Line 214 ===
           1. Validates parameters (checklistSubClauseId, organizationProcessId, planId, internalAuditPlanChecklistId)
           2. Makes AJAX POST to: /App/InternalAuditPlans/GetAnsweredQuestionsForProcess
              - Sends: checklistSubClauseId, organizationProcessId, planId, internalAuditPlanChecklistId
           3. On Success (Line 234):
              a. Receives array of answered page numbers (e.g., [1, 3, 5])
              b. Sets: answeredPages = data
              c. Calls: renderPaginationControls()
              d. Executes callback (if provided)
           4. On Error (Line 255):
              a. Sets: answeredPages = []
              b. Calls: renderPaginationControls()
              c. Executes callback (if provided)

           === renderPaginationControls() - Line 266 ===
           1. Builds pagination HTML:
              a. Previous button (enabled/disabled based on currentPage > 1)
              b. Page number buttons (calls renderPageButton for each)
              c. Next button (enabled/disabled based on currentPage < totalPages)
           2. Injects HTML into: $('#paginationButtons' + currentProcessId + '_' + currentSubClauseId)
              - Each process+sub-clause combination has its own pagination container
              - Prevents conflicts when switching between tabs

           === renderPageButton(pageNum) - Line 334 ===
           1. Checks: if pageNum === currentPage → Blue button (active)
           2. Checks: if pageNum in answeredPages → Green button with checkmark
           3. Otherwise: Gray button (unanswered)
           4. Returns HTML for button

           === bindEventHandlers(questionId, form) - Line 638 ===
           1. Called from 'auditQuestionByProcessPartialLoaded' event callback
           2. Binds form validation
           3. Binds save button click handler
           4. Binds finding toggle handlers
           5. Binds other question-specific events

           ----------------------------------------------------------------
           KEY DIFFERENCES FROM CLAUSE-BASED:
           - Uses composite key: OrganizationProcessId + ChecklistSubClauseId
           - Container IDs: #{processId}Qpartial{subClauseId}
           - Pagination IDs: #paginationButtons{processId}_{subClauseId}
           ----------------------------------------------------------------
        */

        // Function to load answered pages from backend (Process version)
        function loadAnsweredPages(checklistSubClauseId, organizationProcessId, planId, internalAuditPlanChecklistId, callback) {
            debugger;
            console.log('loadAnsweredPages (Process) called with:', { checklistSubClauseId, organizationProcessId, planId, internalAuditPlanChecklistId, isLoadingAnsweredPages });

            // Prevent concurrent calls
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
                renderPaginationControls();
                if (callback) callback();
                return;
            }

            // Set loading flag
            isLoadingAnsweredPages = true;

            // Load answered pages FIRST, then render pagination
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
                    } else {
                        console.warn('GetAnsweredQuestionsForProcess returned unexpected data format:', data);
                        compliantPages = [];
                        nonCompliantPages = [];
                        notApplicablePages = [];
                        notAuditedPages = [];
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
                    console.error('GetAnsweredQuestionsForProcess failed:', { xhr, status, error });
                    // Render pagination without answered status
                    compliantPages = [];
                    nonCompliantPages = [];
                    notApplicablePages = [];
                    notAuditedPages = [];
                    renderPaginationControls();
                    if (callback) callback();

                    // Clear loading flag
                    isLoadingAnsweredPages = false;
                }
            });
        }

        // Function to render pagination controls (Process version)
        function renderPaginationControls() {
            debugger
            console.log('renderPaginationControls (Process) called - currentPage:', currentPage, 'totalPages:', totalPages);

            // Use global currentProcessId and currentSubClauseId (set from paginationData)
            console.log('Using IDs from globals:', { currentProcessId: currentProcessId, currentSubClauseId: currentSubClauseId });

            // Use process+sub-clause-specific pagination container ID
            var paginationButtonsId = '#paginationButtons' + currentProcessId + '_' + currentSubClauseId;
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

            // Update pagination container (process+sub-clause-specific)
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

            return '<button type="button" class="btn ' + btnClass + ' btn-pagination btn-page-num" data-page="' + pageNum + '">' +
                iconHtml + pageNum + '</button>';
        }

        // Navigate to specific page (Process version)
        function navigateToPage(pageNumber) {
            debugger;

            // Prevent concurrent navigation calls
            if (isNavigating) {
                console.warn('navigateToPage - already navigating, skipping duplicate call');
                return;
            }

            // Always read from hidden fields to ensure we have the correct current IDs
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

            // Validate required fields (in view mode, planId and internalAuditPlanChecklistId are optional)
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
                console.error('Edit mode requires planId and internalAuditPlanChecklistId');
                console.error('Current values:', { planId: planId, internalAuditPlanChecklistId: internalAuditPlanChecklistId, isViewMode: isViewMode });
                abp.message.error('Missing required fields for navigation: planId or checklistId missing (edit mode)');
                return;
            }

            console.log('✅ Validation passed - proceeding with navigation');

            // Set navigation lock
            isNavigating = true;

            // Clear old partial view content before loading new question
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

                    // Load the HTML into process+subclause-specific container
                    $("#" + processId + "Qpartial" + subClauseId).html(data);

                    // Execute inline scripts (jQuery .html() doesn't always execute them)
                    $("#" + processId + "Qpartial" + subClauseId).find('script').each(function () {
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
                        var questionId = parseInt($("#QuestionId").val()) || 0;
                        if (questionId) {
                            var _$auditQuestionInformationForm = $('form[name="AuditQuestionInformationsForm' + questionId + '"]');
                            if (_$auditQuestionInformationForm.length > 0) {
                                initializeCKEditor(processId, subClauseId, _$auditQuestionInformationForm);
                            }
                        }
                    }, 200);

                    // Release navigation lock after a short delay to prevent rapid re-triggering
                    setTimeout(function () {
                        isNavigating = false;
                        console.log('Navigation lock released');
                    }, 500);
                },
                error: function (xhr, status, error) {
                    console.error('AddEditQuestionByProcess failed:', { xhr, status, error, responseText: xhr.responseText });
                    abp.ui.clearBusy();
                    abp.message.error('Failed to load question. Error: ' + error + ' - ' + xhr.status);

                    // Release navigation lock on error
                    isNavigating = false;
                }
            });
        }

        // ====================================================================
        // CKEDITOR INITIALIZATION (Process version - scoped to form)
        // ====================================================================

        // Initialize CKEDITOR for the description field within the loaded form
        function initializeCKEditor(processId, subClauseId, $form) {
            console.log('CKEDITOR initialization starting for Process:', processId, 'SubClause:', subClauseId);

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
                        contentsLangDirection: isRTL ? 'rtl' : 'ltr'  // Set text direction based on page language
                    });
                    console.log('CKEDITOR initialized successfully for:', descriptionId, 'Editor:', editor, 'Direction:', isRTL ? 'RTL' : 'LTR');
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

        // Listen for partial view loaded event (Process version)
        $(document).on('auditQuestionByProcessPartialLoaded', function (event, paginationData) {
            console.log('Event received - auditQuestionByProcessPartialLoaded:', paginationData);
            debugger;

            var isViewMode = paginationData.isView === "1";

            // Update pagination state
            currentPage = paginationData.currentPage;
            totalPages = paginationData.totalPages;
            // DO NOT update currentProcessId or currentSubClauseId here - they're already set correctly before navigateToPage() is called

            console.log('Pagination state:', { currentPage: currentPage, totalPages: totalPages, currentProcessId: currentProcessId, currentSubClauseId: currentSubClauseId, isViewMode: isViewMode });

            // Update hidden fields
            $("#CurrentPage").val(currentPage);
            $("#TotalPages").val(totalPages);
            $("#HasPrevious").val(paginationData.hasPrevious ? "1" : "0");
            $("#HasNext").val(paginationData.hasNext ? "1" : "0");

            // Always read current IDs from paginationData (passed from partial view)
            var currentProcessIdFromField = paginationData.organizationProcessId;
            var currentSubClauseIdFromField = paginationData.checklistSubClauseId;

            console.log('IDs from paginationData:', { processId: currentProcessIdFromField, subClauseId: currentSubClauseIdFromField });

            if (isViewMode) {
                // In view mode, render simple pagination without color-coding
                console.log('View mode - rendering simple pagination without colors');

                // Wait for DOM to be ready, then render pagination
                setTimeout(function() {
                    // Hide the legend in view mode
                    $("#paginationLegend" + currentProcessIdFromField + "_" + currentSubClauseIdFromField).hide();

                    compliantPages = [];
                    nonCompliantPages = [];
                    notApplicablePages = [];
                    notAuditedPages = [];

                    // Update global variables so renderPaginationControls uses correct IDs
                    currentProcessId = currentProcessIdFromField;
                    currentSubClauseId = currentSubClauseIdFromField;

                    renderPaginationControls();
                }, 100);

                // Initialize form validation and CKEDITOR
                var questionId = paginationData.questionId;
                var _$auditQuestionInformationForm = $('form[name="AuditQuestionInformationsForm' + questionId + '"]');

                if (_$auditQuestionInformationForm.length > 0) {
                    _$auditQuestionInformationForm.validate();
                    initializeCKEditor(currentProcessIdFromField, currentSubClauseIdFromField, _$auditQuestionInformationForm);
                    bindEventHandlers(questionId, _$auditQuestionInformationForm);
                }
            } else {
                // Edit mode - load answered pages and render with color-coding
                var planId = $("#InternalAuditPlanId").val();
                var internalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId1").val();

                console.log('Calling loadAnsweredPages with:', { currentProcessId: currentProcessIdFromField, currentSubClauseId: currentSubClauseIdFromField, planId: planId, internalAuditPlanChecklistId: internalAuditPlanChecklistId });

                // Update global variables so loadAnsweredPages and renderPaginationControls use correct IDs
                currentProcessId = currentProcessIdFromField;
                currentSubClauseId = currentSubClauseIdFromField;

                // Wait for DOM to be ready, then load answered pages
                setTimeout(function() {
                    debugger;
                    loadAnsweredPages(currentSubClauseIdFromField, currentProcessIdFromField, planId, internalAuditPlanChecklistId, function () {
                        console.log('Pagination rendered successfully');
                        // Initialize form validation after pagination is rendered
                        var questionId = paginationData.questionId;
                        var _$auditQuestionInformationForm = $('form[name="AuditQuestionInformationsForm' + questionId + '"]');

                        if (_$auditQuestionInformationForm.length > 0) {
                            _$auditQuestionInformationForm.validate();

                            // Initialize CKEDITOR after partial view is fully loaded
                            initializeCKEditor(currentProcessIdFromField, currentSubClauseIdFromField, _$auditQuestionInformationForm);

                            // Bind event handlers
                            bindEventHandlers(questionId, _$auditQuestionInformationForm);
                        }
                    });
                }, 100);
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

        // When user clicks on a master process tab (OuterUl li)
        $(document).on('click', '.OuterUl li', function (e) {
            // Only trigger if we're clicking the master tab itself, not sub-elements inside it
            if ($(e.target).closest('.InnerUl').length > 0) {
                console.log('Click is inside InnerUl (sub-clause area), ignoring master process handler');
                return;
            }

            console.log('=== MASTER PROCESS CLICKED (Process-Based Handler) ===');
            debugger;

            var newProcessId = parseInt($(this).attr('id')) || 0;
            console.log('Master Process ID:', newProcessId);

            // Find the first sub-clause tab in the newly visible ChildVerticalTab
            setTimeout(function () {
                var firstSubClause = $("#InnerUl-" + newProcessId + " li").first();
                $("#InnerUl-" + newProcessId).find('li.resp-tab-active').removeClass("resp-tab-active");
                $("#InnerUl-" + newProcessId).css({ 'height': '500px', 'overflow-y': 'scroll' });

                // Highlight the first sub-clause tab
                firstSubClause.addClass("resp-tab-active");

                if (firstSubClause.length > 0) {
                    var tabId = firstSubClause.attr('id');
                    console.log('First sub-clause tab ID:', tabId);

                    var ids = tabId.split("-");
                    var newSubClauseId = parseInt(ids[2]) || 0;
                    console.log('Parsed first sub-clause ID:', newSubClauseId);

                    // Read current IDs from hidden fields for comparison
                    var currentProcessIdFromField = parseInt($("#OrganizationProcessId").val()) || 0;
                    var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

                    console.log('Current IDs from hidden fields:', {
                        processId: currentProcessIdFromField,
                        subClauseId: currentSubClauseIdFromField
                    });

                    // Skip if it's the same process+sub-clause
                    if (newProcessId == currentProcessIdFromField && newSubClauseId == currentSubClauseIdFromField) {
                        console.log('Same process+sub-clause already loaded, skipping');
                        console.log('Comparison: newProcessId', newProcessId, '== currentProcessIdFromField', currentProcessIdFromField,
                            '&& newSubClauseId', newSubClauseId, '== currentSubClauseIdFromField', currentSubClauseIdFromField);
                        return;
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

                    // Clear old content and pagination using OLD IDs
                    if (currentProcessIdFromField && currentSubClauseIdFromField) {
                        console.log('Clearing old process+sub-clause content:', currentProcessIdFromField, currentSubClauseIdFromField);
                        $("#" + currentProcessIdFromField + "Qpartial" + currentSubClauseIdFromField).empty();
                        $("#paginationButtons" + currentProcessIdFromField + "_" + currentSubClauseIdFromField).empty();
                    }

                    // Update BOTH hidden fields AND JS variables (keep them synchronized)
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

                    // Load first question of this process+sub-clause
                    console.log('Calling navigateToPage(1) from master process handler');
                    navigateToPage(1);
                }
            }, 200); // Small delay to let the tab switch complete
        });

        // When user clicks on a sub-clause tab (InnerUl li)
        $(document).on('click touchstart', '.InnerUl li', function (e) {
            e.stopImmediatePropagation(); // Prevent event bubbling
            debugger;

            var tabId = $(this).attr('id');
            console.log('=== SUB-CLAUSE TAB CLICKED (Process-Based) ===');
            console.log('Tab ID:', tabId);

            // Parse the tab ID (format: processId-something-subClauseId)
            var ids = tabId.split("-");
            console.log('Tab ID split by "-":', ids);
            console.log('ids[0] (process):', ids[0], '-> parseInt:', parseInt(ids[0]));
            console.log('ids[1] (middle):', ids[1]);
            console.log('ids[2] (subclause):', ids[2], '-> parseInt:', parseInt(ids[2]));

            var newProcessId = parseInt(ids[0]) || 0;
            var newSubClauseId = parseInt(ids[2]) || 0;

            console.log('NEW IDs from tab:', { newProcessId: newProcessId, newSubClauseId: newSubClauseId });

            if (!newProcessId || !newSubClauseId) {
                console.error('CRITICAL: Invalid tab ID format. Cannot parse process/sub-clause IDs:', { tabId: tabId, ids: ids });
                abp.message.error('Invalid sub-clause tab. Unable to load question.');
                return;
            }

            // IMPORTANT: Read current IDs from hidden fields (source of truth) for comparison
            var currentProcessIdFromField = parseInt($("#OrganizationProcessId").val()) || 0;
            var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

            console.log('CURRENT IDs from hidden fields:', {
                currentProcessIdFromField: currentProcessIdFromField,
                currentSubClauseIdFromField: currentSubClauseIdFromField
            });
            console.log('CURRENT IDs from JS variables:', {
                currentProcessId: currentProcessId,
                currentSubClauseId: currentSubClauseId
            });

            // Skip if clicking the same process+sub-clause (compare against hidden field values)
            if (newProcessId == currentProcessIdFromField && newSubClauseId == currentSubClauseIdFromField) {
                console.log('Same process+sub-clause clicked, skipping reload');
                console.log('Comparison: newProcessId', newProcessId, '== currentProcessIdFromField', currentProcessIdFromField, '&&',
                    'newSubClauseId', newSubClauseId, '== currentSubClauseIdFromField', currentSubClauseIdFromField);
                return;
            }

            console.log('Different sub-clause detected - proceeding with navigation');

            var planId = $("#InternalAuditPlanId").val();
            var planChecklistId = $("#InternalAuditPlanChecklistId1").val();
            var isViewMode = $("#isView").val() === "1";

            console.log('Switching from process', currentProcessId, 'subClause', currentSubClauseId, 'to process', newProcessId, 'subClause', newSubClauseId, 'View Mode:', isViewMode);

            // Clear old content and pagination using OLD IDs
            var oldProcessId = parseInt($("#OrganizationProcessId").val()) || 0;
            var oldSubClauseId = parseInt($("#ChecklistSubClauseId").val()) || 0;
            if (oldProcessId && oldSubClauseId) {
                console.log('Clearing old process+sub-clause content:', oldProcessId, oldSubClauseId);
                $("#" + oldProcessId + "Qpartial" + oldSubClauseId).empty();
                $("#paginationButtons" + oldProcessId + "_" + oldSubClauseId).empty();
            }

            // Update BOTH hidden fields AND JS variables (keep them synchronized)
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

            // Also update the duplicate OrganizationProessId1 field (used in inline scripts)
            $("#OrganizationProessId1").val(newProcessId);
            $("#OrganizationProcessIdold").val(previousProcessId);

            // Load first question of this process+sub-clause
            console.log('Calling navigateToPage(1) for process:', newProcessId, 'sub-clause:', newSubClauseId);
            navigateToPage(1);
        });

        // ====================================================================
        // BIND EVENT HANDLERS FOR EACH QUESTION
        // ====================================================================
        function bindEventHandlers(questionId, _$auditQuestionInformationForm) {
            var ChecklistSubClauseId = $("#ChecklistSubClauseId1").val();
            var InternalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId").val();
            var OrganizationProcessId = $("#OrganizationProessId1").val();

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
                var auditQuestion = _$auditQuestionInformationForm.serializeFormToObject();

                abp.ui.setBusy();
                _auditQuestionsService.createOrEdit(auditQuestion).done(function (data) {
                    $("#Id").val(data);
                    abp.notify.success(app.localize('SavedSuccessfully'));

                    if (id == 2) {
                        $("input[name='reportFinding']").prop("checked", true)
                        $("input[name='reportFinding']").trigger('change')
                    }

                    // Option B: Reload the current page to show saved data fresh from database
                    // This will update the form, progress bar, and pagination status (green button)
                    console.log('Save successful - reloading current page:', currentPage);
                    navigateToPage(currentPage);
                }).always(function () {
                    abp.ui.clearBusy();
                });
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

                var id = this.value;

                // Find CKEDITOR instance scoped to this form
                var $descriptionField = _$auditQuestionInformationForm.find('#description');
                var descriptionId = $descriptionField.attr('id');
                var editorInstance = CKEDITOR.instances[descriptionId];

                if (!editorInstance) {
                    console.error('CKEDITOR instance not found for finding handler:', descriptionId);
                    return;
                }

                if (id == 1 || id == 2) {
                    $("#isFinding").show();
                    var messageLength = editorInstance.getData().replace(/<[^>]*>/gi, '').length;
                    if (!messageLength) {
                        editorInstance.setData($("input[name='findingId']:checked").data("label"));
                    }
                } else {
                    $("#isFinding").hide();
                    editorInstance.setData($("input[name='findingId']:checked").data("label"));
                }

                window['save' + questionId](id);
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
            });

            // Report finding change handler
            var _createOrEditModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/AuditFindings/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditAuditFindingModal'
            });

            $(document).off('change', "input[name='reportFinding']").on('change', "input[name='reportFinding']", function (event, state) {
                debugger;
                event.stopImmediatePropagation();

                var planId = $("#InternalAuditPlanId").val()
                var id = $("#Id").val()  // Database-based AuditQuestion ID
                var qId = $("#QuestionId").val()  // Checklist Question ID
                var SubClauseText = $("#SubClauseText").val()
                var AuditScheduleId = $("#AuditScheduleId").val()
                var ChecklistType = $("#ChecklistType").val()
                var OrganizationProcessId = $("#OrganizationProessId1").val()
                var InternalAuditChecklistId = $("#InternalAuditPlanChecklistId").val()

                // For JSON-based checklists, check QuestionGuid instead of database Id
                var questionGuid = $("#QuestionGuid").val() || "";
                var isJsonBased = questionGuid != "";

                // Check if question has been answered (either database-based or JSON-based)
                if (id != "" || isJsonBased) {
                    if (event.target.checked) {
                        _createOrEditModal.open({
                            planid: planId,
                            InternalAuditChecklistId: InternalAuditChecklistId,
                            qId: qId,
                            SubClauseText: SubClauseText,
                            AuditScheduleId: AuditScheduleId,
                            ChecklistType: ChecklistType,
                            OrganizationProcessId: OrganizationProcessId,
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
                var OrganizationProcessId = $("#OrganizationProessId1").val()
                var InternalAuditChecklistId = $("#InternalAuditPlanChecklistId").val()
                var questionGuid = $("#QuestionGuid").val() || "";  // ✅ Get QuestionGuid for JSON-based checklists

                _createOrEditModal.open({ id: this.id, InternalAuditChecklistId: InternalAuditChecklistId, planid: planId, qId: qId, SubClauseText: SubClauseText, AuditScheduleId: AuditScheduleId, ChecklistType: ChecklistType, OrganizationProcessId: OrganizationProcessId, questionGuid: questionGuid, Isview: true });
            });
        }

        // Plan comments modal
        var _createOrEditComment = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/UpdateCommentVC',
            modalClass: 'EditKeyResult'
        });
        $(document).on('click', '.plancomments', function (e) {
            e.stopImmediatePropagation();
            var id = this.id;
            _createOrEditComment.open({ MasterRecordId: id });
        });
    });
})();
