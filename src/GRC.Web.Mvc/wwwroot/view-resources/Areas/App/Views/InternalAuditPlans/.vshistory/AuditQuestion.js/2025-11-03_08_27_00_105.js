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

        // Sub-clause tracking - initialized from hidden fields, kept in sync
        // Hidden fields are the source of truth: #ChecklistSubClauseId and #OldChecklistSubClauseId
        var currentSubClauseId = 0;
        var previousSubClauseId = 0;

        // Initialize sub-clause IDs from hidden fields on page load
        $(document).ready(function () {
            currentSubClauseId = parseInt($("#ChecklistSubClauseId").val()) || 0;
            previousSubClauseId = parseInt($("#OldChecklistSubClauseId").val()) || 0;
            console.log('âœ… Clause-based audit initialized:', { currentSubClauseId, previousSubClauseId });
        });

        var config = {
            switchBarSimple: 'Basic',
            switchBarReach: 'Full',
            switchBarDefault: 'Basic',
            toolbar: 'Basic',
            extraPlugins: 'switchbar'
        };

        // Initialize tabs
        $('#parentHorizontalTab').easyResponsiveTabs({
            type: 'default',
            width: 'auto',
            fit: true,
            closed: 'accordion',
            tabidentify: 'hor_1',
            activate: function (event) {
                var $tab = $(this);
                var $info = $('#nested-tabInfo');
                var $name = $('span', $info);
                $name.text($tab.text());
                $info.show();
            }
        });

        $('.ChildVerticalTab').easyResponsiveTabs({
            type: 'vertical',
            width: 'auto',
            fit: true,
            tabidentify: 'ver_1',
            activetab_bg: '#fff',
            inactive_bg: '#F5F5F5',
            active_border_color: '#c1c1c1',
            active_content_border_color: '#5AB1D0'
        });

        // ====================================================================
        // INITIAL PAGE LOAD - Load first question of first sub-clause
        // ====================================================================
        $(document).ready(function () {
            console.log('Document ready - loading first question (Clause-Based)');

            // Small delay to ensure DOM is fully rendered
            setTimeout(function() {
                // Get the first sub-clause tab that's active or the first one
                var firstSubClause = $('.InnerUl li.resp-tab-active').first();
                if (firstSubClause.length === 0) {
                    firstSubClause = $('.InnerUl li').first();
                }

                if (firstSubClause.length > 0) {
                    var subClauseId = parseInt(firstSubClause.attr('id')) || 0;

                    if (!subClauseId) {
                        console.error('CRITICAL: First sub-clause tab has invalid ID:', firstSubClause.attr('id'));
                        abp.message.error('Unable to load audit questions. Invalid sub-clause ID.');
                        return;
                    }

                    $("#InnerUl-" + subClauseId).css({ 'height': '500px', 'overflow-y': 'scroll' })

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

                    $("#SubClauseText").val(firstSubClause.text());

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
            console.log('loadAnsweredPages called with:', { checklistSubClauseId, planId, internalAuditPlanChecklistId, isLoadingAnsweredPages });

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
                    internalAuditPlanChecklistId: internalAuditPlanChecklistId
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
                    } else {
                        console.warn('GetAnsweredQuestions returned unexpected data format:', data);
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
                    console.error('GetAnsweredQuestions failed:', { xhr, status, error });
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
            console.log('First 200 chars of HTML:', paginationHtml.substring(0, 200));

            // Update pagination container (sub-clause-specific)
            $(paginationButtonsId).html(paginationHtml);

            console.log('After setting HTML, pagination content:', $(paginationButtonsId).html().substring(0, 200));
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

            console.log('=== navigateToPage called ===');
            console.log('Page Number:', pageNumber);
            console.log('ChecklistSubClauseId (ckId):', ckId, '(from hidden field #ChecklistSubClauseId)');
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
                    "ChecklistMasterClauseId": 0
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
                    var editor = CKEDITOR.replace($descriptionField[0], {
                        height: '100px'
                    });
                    console.log('CKEDITOR initialized successfully for:', descriptionId, 'Editor:', editor);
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

                // Initialize form validation and CKEDITOR
                var questionId = paginationData.questionId;
                var _$auditQuestionInformationForm = $('form[name="AuditQuestionInformationsForm' + questionId + '"]');

                if (_$auditQuestionInformationForm.length > 0) {
                    _$auditQuestionInformationForm.validate();
                    initializeCKEditor(currentSubClauseId, _$auditQuestionInformationForm);
                    bindEventHandlers(questionId, _$auditQuestionInformationForm);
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
                    // Initialize form validation after pagination is rendered
                    var questionId = paginationData.questionId;
                    var _$auditQuestionInformationForm = $('form[name="AuditQuestionInformationsForm' + questionId + '"]');

                    if (_$auditQuestionInformationForm.length > 0) {
                        _$auditQuestionInformationForm.validate();

                        // Initialize CKEDITOR after partial view is fully loaded
                        initializeCKEditor(currentSubClauseId, _$auditQuestionInformationForm);

                        // Bind event handlers
                        bindEventHandlers(questionId, _$auditQuestionInformationForm);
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

        // When user clicks on a master clause tab
        $(document).on('click', '.OuterUl li', function (e) {
         //   var data = $("#InnerUl-" + $(this)[0].id + "> li ")[0].id;
        //    $("#InnerUl-" + $(this)[0].id).find('li.resp-tab-active').removeClass("resp-tab-active");

            // Only trigger if we're clicking the master tab itself, not sub-elements inside it
            if ($(e.target).closest('.InnerUl').length > 0) {
                console.log('Click is inside InnerUl (sub-clause area), ignoring master clause handler');
                return;
            }

            console.log('=== MASTER CLAUSE CLICKED (Clause-Based Handler) ===');

            var newMasterId = parseInt($(this).attr('id')) || 0;
            console.log('Master Clause ID:', newMasterId);

            // Find the first sub-clause tab in the newly visible ChildVerticalTab
            setTimeout(function () {
                var firstSubClause = $('.ChildVerticalTab:visible .InnerUl li').first();
                $("#InnerUl-" + newMasterId).find('li.resp-tab-active').removeClass("resp-tab-active");

                $("#InnerUl-" + newMasterId).css({ 'height': '500px', 'overflow-y': 'scroll' });

                $("#" + firstSubClause.attr('id')).addClass("resp-tab-active");

                if (firstSubClause.length > 0) {
                    var newSubClauseId = parseInt(firstSubClause.attr('id')) || 0;
                    console.log('First sub-clause of master:', newSubClauseId);

                    // Read current ID from hidden field for comparison
                    var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

                    // Skip if it's the same sub-clause
                    if (newSubClauseId == currentSubClauseIdFromField) {
                        console.log('Same sub-clause already loaded, skipping');
                        console.log('Comparison: newSubClauseId', newSubClauseId, '== currentSubClauseIdFromField', currentSubClauseIdFromField);
                        return;
                    }

                    var planId = $("#InternalAuditPlanId").val();
                    var planChecklistId = $("#InternalAuditPlanChecklistId").val() || $("#InternalAuditPlanChecklistId1").val();
                    var isViewMode = $("#isView").val() === "1";

                    console.log('Master clause navigation parameters:', {
                        newSubClauseId: newSubClauseId,
                        planId: planId,
                        planChecklistId: planChecklistId,
                        isViewMode: isViewMode
                    });

                    // Clear old sub-clause content and pagination using OLD ID
                    var oldId = currentSubClauseIdFromField;
                    if (oldId && oldId != 0) {
                        console.log('Clearing old sub-clause content:', oldId);
                        $("#Qpartial" + oldId).empty();
                        $("#paginationButtons" + oldId).empty();
                    }

                    // Update BOTH hidden fields AND JS variables (keep them synchronized)
                    $("#OldChecklistSubClauseId").val(currentSubClauseIdFromField);
                    $("#ChecklistSubClauseId").val(newSubClauseId);
                    previousSubClauseId = currentSubClauseIdFromField;
                    currentSubClauseId = newSubClauseId;

                    console.log('Updated hidden fields - ChecklistSubClauseId set to:', newSubClauseId);
                    console.log('Verify hidden field value:', $("#ChecklistSubClauseId").val());

                    $("#SubClauseText").val(firstSubClause.text());

                    // Load first question of this sub-clause
                    console.log('Calling navigateToPage(1) from master clause handler');
                    navigateToPage(1);
                }
            }, 200); // Small delay to let the tab switch complete
        });

        // When user clicks on a sub-clause tab
        $(document).on('click', '.InnerUl li', function (e) {
            e.stopImmediatePropagation(); // Prevent event bubbling
            debugger;

            var tabId = $(this).attr('id');
            console.log('=== SUB-CLAUSE TAB CLICKED (Clause-Based) ===');
            console.log('Tab ID:', tabId);

            var newSubClauseId = parseInt(tabId) || 0;
            console.log('NEW SubClause ID from tab:', newSubClauseId);

            if (!newSubClauseId) {
                console.error('CRITICAL: Sub-clause ID is empty or invalid!', tabId);
                abp.message.error('Invalid sub-clause tab. Unable to load question.');
                return;
            }

            // IMPORTANT: Read current ID from hidden field (source of truth) for comparison
            var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

            console.log('CURRENT SubClause ID from hidden field:', currentSubClauseIdFromField);
            console.log('CURRENT SubClause ID from JS variable:', currentSubClauseId);

            // Skip if clicking the same sub-clause (compare against hidden field value)
            if (newSubClauseId == currentSubClauseIdFromField) {
                console.log('Same sub-clause clicked, skipping reload');
                console.log('Comparison: newSubClauseId', newSubClauseId, '== currentSubClauseIdFromField', currentSubClauseIdFromField);
                return;
            }

            console.log('Different sub-clause detected - proceeding with navigation');

            var planId = $("#InternalAuditPlanId").val();
            var planChecklistId = $("#InternalAuditPlanChecklistId").val() || $("#InternalAuditPlanChecklistId1").val();

            console.log('Switching from sub-clause', currentSubClauseId, 'to', newSubClauseId);

            // Clear old sub-clause content and pagination using OLD ID
            var oldId = parseInt($("#ChecklistSubClauseId").val()) || 0;
            if (oldId && oldId != 0) {
                console.log('Clearing old sub-clause content:', oldId);
                $("#Qpartial" + oldId).empty();
                $("#paginationButtons" + oldId).empty();
            }

            // Update BOTH hidden fields AND JS variables (keep them synchronized)
            $("#OldChecklistSubClauseId").val(currentSubClauseId);
            $("#ChecklistSubClauseId").val(newSubClauseId);
            previousSubClauseId = currentSubClauseId;
            currentSubClauseId = newSubClauseId;

            console.log('Updated IDs - Old:', previousSubClauseId, 'Current:', currentSubClauseId);
            $("#SubClauseText").val($(this).text());

            // Load first question of this sub-clause
            console.log('Calling navigateToPage(1) for sub-clause:', newSubClauseId);
            navigateToPage(1);
        });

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
                var auditQuestion = _$auditQuestionInformationForm.serializeFormToObject();

                abp.ui.setBusy();
                _auditQuestionsService.createOrEdit(auditQuestion).done(function (data) {
                    $("#Id").val(data);
                    abp.notify.success(app.localize('SavedSuccessfully'));

                    if (id == 2) {
                        $("input[name='reportFinding']").prop("checked", true)
                        $("input[name='reportFinding']").trigger('change')
                    }

                    //  abp.event.trigger('app.ChecklistProgress', { ChecklistSubClauseId: ChecklistSubClauseId, InternalAuditPlanChecklistId: InternalAuditPlanChecklistId, isProcess: false, isOverall: false });
                    //  abp.event.trigger('app.AuditQuestionProfile', { Id: data, ChecklistSubClauseId: ChecklistSubClauseId, InternalAuditPlanChecklistId: InternalAuditPlanChecklistId, isProcess: false, isOverall: false });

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
                var id = $("#Id").val()
                var qId = $("#QuestionId").val()
                var SubClauseText = $("#SubClauseText").val()
                var AuditScheduleId = $("#AuditScheduleId").val()
                var ChecklistType = $("#ChecklistType").val()
                var InternalAuditChecklistId = $("#InternalAuditPlanChecklistId").val()

                if (id != "") {
                    if (event.target.checked) {
                        _createOrEditModal.open({ planid: planId, InternalAuditChecklistId: InternalAuditChecklistId, qId: qId, SubClauseText: SubClauseText, AuditScheduleId: AuditScheduleId, ChecklistType: ChecklistType });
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
                var InternalAuditChecklistId = $("#InternalAuditPlanChecklistId").val()

                _createOrEditModal.open({ id: this.id, InternalAuditChecklistId: InternalAuditChecklistId, planid: planId, qId: qId, SubClauseText: SubClauseText, AuditScheduleId: AuditScheduleId, ChecklistType: ChecklistType, Isview: true });
            });
        }

        var _createOrEditComment = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/UpdateCommentVC',
            modalClass: 'EditKeyResult'
        });
        $(document).on('click', '.plancomments', function (e) { /*$("").click(function () {*/
            e.stopImmediatePropagation();
            var id = this.id;
            _createOrEditComment.open({ MasterRecordId: id });
        });
    });
})();
