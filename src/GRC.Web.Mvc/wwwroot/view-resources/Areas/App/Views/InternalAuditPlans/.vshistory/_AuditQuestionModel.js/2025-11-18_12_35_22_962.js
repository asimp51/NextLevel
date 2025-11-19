(function ($) {
    debugger;
    app.modals.ClauseAuditPlanChecklist = function () {

        var _modalManager;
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
            currentSubClauseId = parseInt($("#ChecklistSubClauseId").val()) || 0;
            previousSubClauseId = parseInt($("#OldChecklistSubClauseId").val()) || 0;
            console.log('âœ… Clause-based audit initialized:', { currentSubClauseId, previousSubClauseId });

        var config = {
            switchBarSimple: 'Basic',
            switchBarReach: 'Full',
            switchBarDefault: 'Basic',
            toolbar: 'Basic',
            extraPlugins: 'switchbar'
        };

     


        this.init = function (modalManager) {
            debugger;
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
                          //  bindEventHandlers(questionId, _$auditQuestionInformationForm);
                        }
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
            $('.OuterUl li').click(function (e) {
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
            $('.InnerUl li').click(function (e) {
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

              
        };


    };

})(jQuery);





(function ($) {
    debugger;
    app.modals.ClauseAuditPlanChecklist = function () {

        var _modalManager;
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;
        var _auditQuestionsService = abp.services.app.auditQuestions;
        var _auditFindingsService = abp.services.app.auditFindings;

        // All questions data loaded at once
        var allQuestionsData = null;
        var currentQuestions = []; // Questions for current sub-clause
        var currentPage = 1;
        var totalPages = 0;
        var questionsPerPage = 1; // Show one question per page

        // Status tracking
        var compliantPages = [];
        var nonCompliantPages = [];
        var notApplicablePages = [];
        var notAuditedPages = [];

        // Sub-clause tracking
        var currentSubClauseId = 0;
        var previousSubClauseId = 0;

        // Initialize from hidden fields
        currentSubClauseId = parseInt($("#ChecklistSubClauseId").val()) || 0;
        previousSubClauseId = parseInt($("#OldChecklistSubClauseId").val()) || 0;
        console.log('✓ Clause-based audit initialized:', { currentSubClauseId, previousSubClauseId });

        this.init = function (modalManager) {
            debugger;
            _modalManager = modalManager;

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

            // Load all questions data (you'll need to populate this from your server)
            loadAllQuestionsData();

            // Initialize first sub-clause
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

                $("#InnerUl-" + subClauseId).css({ 'height': '500px', 'overflow-y': 'scroll' });

                // Update hidden fields
                $("#OldChecklistSubClauseId").val(0);
                $("#ChecklistSubClauseId").val(subClauseId);
                previousSubClauseId = 0;
                currentSubClauseId = subClauseId;
                $("#SubClauseText").val(firstSubClause.text());

                console.log('Initial load - Current SubClause:', currentSubClauseId);

                // Load questions for this sub-clause and show first page
                loadQuestionsForSubClause(subClauseId);
                showPage(1);
            }
        };

        // Load all questions data (replace with your actual data loading)
        function loadAllQuestionsData() {
            // This should be populated with your actual questions data structure
            // Example structure:
            allQuestionsData = {
                // SubClauseId as key, array of questions as value
                123: [
                    { id: 1, question: "Question 1 for subclause 123", findingId: 0, description: "" },
                    { id: 2, question: "Question 2 for subclause 123", findingId: 1, description: "Evidence 1" },
                    // ... more questions
                ],
                124: [
                    { id: 3, question: "Question 1 for subclause 124", findingId: 0, description: "" },
                    // ... more questions
                ]
                // Add all your sub-clauses and questions here
            };

            console.log('All questions data loaded:', allQuestionsData);
        }

        // Load questions for specific sub-clause
        function loadQuestionsForSubClause(subClauseId) {
            if (!allQuestionsData || !allQuestionsData[subClauseId]) {
                console.error('No questions found for sub-clause:', subClauseId);
                currentQuestions = [];
                totalPages = 0;
                return;
            }

            currentQuestions = allQuestionsData[subClauseId];
            totalPages = currentQuestions.length;
            currentPage = 1;

            console.log(`Loaded ${currentQuestions.length} questions for sub-clause ${subClauseId}`);

            // Reset status arrays
            compliantPages = [];
            nonCompliantPages = [];
            notApplicablePages = [];
            notAuditedPages = [];

            // Populate status arrays based on current findings
            currentQuestions.forEach((question, index) => {
                const pageNum = index + 1;
                switch (question.findingId) {
                    case 1: compliantPages.push(pageNum); break;
                    case 2: nonCompliantPages.push(pageNum); break;
                    case 3: notAuditedPages.push(pageNum); break;
                    case 4: notApplicablePages.push(pageNum); break;
                }
            });

            updateProgress();
        }

        // Show specific page without AJAX call
        function showPage(pageNumber) {
            debugger;
            if (pageNumber < 1 || pageNumber > totalPages) {
                console.error('Invalid page number:', pageNumber);
                return;
            }

            currentPage = pageNumber;

            if (currentQuestions.length === 0) {
                console.error('No questions available for current sub-clause');
                return;
            }

            const question = currentQuestions[pageNumber - 1];
            console.log('Showing page:', pageNumber, 'Question:', question);

            // Render the question directly without AJAX
            renderQuestion(question, pageNumber);
            renderPaginationControls();
            updateProgress();
        }

        // Render question to the DOM
        function renderQuestion(question, pageNumber) {
            const ckId = currentSubClauseId;
            const container = $("#Qpartial" + ckId);

            // Create HTML for the question
            const questionHtml = `
                <div id="panel-8" class="">
                    <div id="chkqProg">
                        <div class="panel-hdr">
                            <h2></h2>
                            <div class="progress progress-md mr-3 width-sm rounded bg-warning-200">
                                <div id="ChecklistProgress" class="progress-bar progress-bar-striped bg-primary-500 progress-bar-animated"
                                     role="progressbar"
                                     style="width: ${calculateProgress()}%;"
                                     aria-valuenow="${calculateProgress()}"
                                     aria-valuemin="0"
                                     aria-valuemax="100">
                                    ${calculateProgress()}%
                                </div>
                            </div>
                            <div class="panel-toolbar">
                                <h5 class="m-0">
                                    <span class="badge badge-pill badge-success fw-400 l-h-n paging">${pageNumber} of ${totalPages}</span>
                                </h5>
                            </div>
                        </div>
                    </div>
                    <div class="panel-container show">
                        <div class="panel-content">
                            <div class="question-header-wrapper">
                                <div class="panel-tag">
                                    ${question.question}
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-12 col-lg-12 m-auto">
                                    <form class="form-validation multisteps-form__form" name="AuditQuestionInformationsForm${question.id}" role="form" novalidate>
                                        <input type="hidden" name="id" id="Id" value="${question.auditId || 0}" />
                                        <input type="hidden" name="questionId" id="QuestionId" value="${question.id}" />
                                        <input type="hidden" name="checklistSubClauseId" id="ChecklistSubClauseId1" value="${ckId}" />
                                        <input type="hidden" id="InternalAuditPlanChecklistId" name="internalAuditPlanChecklistId" value="${question.planChecklistId || 0}" />
                                        
                                        <input type="hidden" id="CurrentPage" value="${pageNumber}" />
                                        <input type="hidden" id="TotalPages" value="${totalPages}" />
                                        <input type="hidden" id="HasPrevious" value="${pageNumber > 1 ? '1' : '0'}" />
                                        <input type="hidden" id="HasNext" value="${pageNumber < totalPages ? '1' : '0'}" />

                                        <div class="row">
                                            <div class="col-md-9 mb-2">
                                                <div class="form-group">
                                                    <textarea type="text" id="description" name="description" required placeholder="Objective Evidence" class="form-control">${question.description || ''}</textarea>
                                                </div>
                                            </div>
                                            <div class="col-md-3 pl-6">
                                                <div class="btn-group btn-group-toggle" data-toggle="buttons" role="group" aria-label="Vertical button group">
                                                    <div role="group" aria-label="Group A" class="btn-group-vertical btn-group-toggle mr-2">
                                                        <label class="nowrap mb-2 btn btn-outline-success waves-effect waves-themed ${question.findingId == 1 ? 'active' : ''}">
                                                            <input required type="radio" data-label="Compliant" name="findingId" value="1" ${question.findingId == 1 ? 'checked="checked"' : ''}>
                                                            <i class="fal fa-check mr-1"></i> Compliant
                                                        </label>
                                                        <label class="nowrap mb-2 btn btn-outline-danger waves-effect waves-themed ${question.findingId == 2 ? 'active' : ''}" style="white-space:nowrap">
                                                            <input required type="radio" data-label="NonCompliant" name="findingId" value="2" ${question.findingId == 2 ? 'checked="checked"' : ''}>
                                                            <i class="fal fa-times mr-1"></i> NonCompliant
                                                        </label>
                                                        <label class="nowrap mb-2 btn btn-outline-info ${question.findingId == 4 ? 'active' : ''}" style="white-space:nowrap">
                                                            <input required type="radio" data-label="NotApplicable" name="findingId" value="4" ${question.findingId == 4 ? 'checked="checked"' : ''}>
                                                            <i class="fal fa-ban mr-1"></i> Not Applicable
                                                        </label>
                                                        <label class="nowrap mb-2 btn btn-outline-warning1 ${question.findingId == 3 ? 'active' : ''}" style="white-space:nowrap">
                                                            <input required type="radio" data-label="NotAudited" name="findingId" value="3" ${question.findingId == 3 ? 'checked="checked"' : ''}>
                                                            <i class="fal fa-exclamation-triangle mr-1"></i> Not Audited
                                                        </label>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        ${renderFindingSection(question)}
                                    </form>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            `;

            container.html(questionHtml);
            initializeCKEditor(ckId, container.find('form'));
            bindFormEvents(question.id);
        }

        // Render finding section based on question status
        function renderFindingSection(question) {
            if (question.findingId == 1 || question.findingId == 2) {
                return `
                    <div class="form-row mt-3" id="isFinding">
                        <div class="custom-control custom-switch">
                            <input type="checkbox" class="custom-control-input" value="true" name="reportFinding" id="AuditQuestion_ReportFinding" ${question.reportFinding ? 'checked="checked"' : ''}>
                            <label class="custom-control-label fw-500" for="AuditQuestion_ReportFinding" style="color:red">Report Finding</label>
                        </div>
                        <div class="form-group ml-4 isviewFinding" id="isviewFinding" style="${question.reportFinding ? 'display:block' : 'display:none'}">
                            <a href="#" id="${question.id}" class="btn btn-outline-secondary btn-xs btn-icon waves-effect waves-themed findingview ml-2" tooltip="View Finding">
                                <i class="flaticon-eye"></i>
                            </a>
                        </div>
                    </div>
                `;
            } else {
                return `
                    <div class="form-row mt-3" id="isFinding" style="display:none">
                        <div class="custom-control custom-switch">
                            <input type="checkbox" class="custom-control-input" value="true" id="AuditQuestion_ReportFinding" name="reportFinding" ${question.reportFinding ? 'checked="checked"' : ''}>
                            <label class="custom-control-label fw-500" for="AuditQuestion_ReportFinding" style="color:red">Report Finding</label>
                        </div>
                    </div>
                `;
            }
        }

        // Calculate progress percentage
        function calculateProgress() {
            if (totalPages === 0) return 0;

            const answeredCount = compliantPages.length + nonCompliantPages.length +
                notApplicablePages.length + notAuditedPages.length;
            return Math.round((answeredCount / totalPages) * 100);
        }

        // Update progress bar
        function updateProgress() {
            const progress = calculateProgress();
            const progressBar = $("#ChecklistProgress");
            if (progressBar.length) {
                progressBar.css('width', progress + '%');
                progressBar.attr('aria-valuenow', progress);
                progressBar.text(progress + '%');
            }
        }

        // Render pagination controls (same as before but without AJAX)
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

        // Bind form events for radio buttons and checkboxes
        function bindFormEvents(questionId) {
            const form = $(`form[name="AuditQuestionInformationsForm${questionId}"]`);

            // Radio button change handler
            form.find('input[name="findingId"]').change(function () {
                const findingId = parseInt($(this).val());
                const pageNum = currentPage;

                // Update status arrays
                updatePageStatus(pageNum, findingId);
                updateProgress();
                renderPaginationControls();

                // Show/hide finding section
                const findingSection = form.find('#isFinding');
                if (findingId === 1 || findingId === 2) {
                    findingSection.show();
                } else {
                    findingSection.hide();
                }
            });

            // Checkbox change handler
            form.find('#AuditQuestion_ReportFinding').change(function () {
                const isChecked = $(this).is(':checked');
                form.find('.isviewFinding').toggle(isChecked);
            });
        }

        // Update page status in arrays
        function updatePageStatus(pageNum, findingId) {
            // Remove from all arrays
            compliantPages = compliantPages.filter(p => p !== pageNum);
            nonCompliantPages = nonCompliantPages.filter(p => p !== pageNum);
            notApplicablePages = notApplicablePages.filter(p => p !== pageNum);
            notAuditedPages = notAuditedPages.filter(p => p !== pageNum);

            // Add to appropriate array
            switch (findingId) {
                case 1: compliantPages.push(pageNum); break;
                case 2: nonCompliantPages.push(pageNum); break;
                case 3: notAuditedPages.push(pageNum); break;
                case 4: notApplicablePages.push(pageNum); break;
            }

            // Update the question data
            if (currentQuestions[pageNum - 1]) {
                currentQuestions[pageNum - 1].findingId = findingId;
            }
        }

        // Event handlers for pagination (modified to use showPage instead of navigateToPage)
        $(document).on('click', '.btn-page-num', function () {
            var pageNumber = $(this).data('page');
            showPage(pageNumber);
        });

        $(document).on('click', '.btn-nav-prev', function () {
            if (currentPage > 1) {
                showPage(currentPage - 1);
            }
        });

        $(document).on('click', '.btn-nav-next', function () {
            if (currentPage < totalPages) {
                showPage(currentPage + 1);
            }
        });

        // Sub-clause tab click handler (modified)
        $('.InnerUl li').click(function (e) {
            e.stopImmediatePropagation();
            debugger;

            var tabId = $(this).attr('id');
            var newSubClauseId = parseInt(tabId) || 0;

            if (!newSubClauseId || newSubClauseId === currentSubClauseId) {
                return;
            }

            // Update hidden fields
            $("#OldChecklistSubClauseId").val(currentSubClauseId);
            $("#ChecklistSubClauseId").val(newSubClauseId);
            previousSubClauseId = currentSubClauseId;
            currentSubClauseId = newSubClauseId;
            $("#SubClauseText").val($(this).text());

            // Load questions for new sub-clause and show first page
            loadQuestionsForSubClause(newSubClauseId);
            showPage(1);
        });

        // Master clause tab click handler (modified)
        $('.OuterUl li').click(function (e) {
            if ($(e.target).closest('.InnerUl').length > 0) {
                return;
            }

            var newMasterId = parseInt($(this).attr('id')) || 0;

            setTimeout(function () {
                var firstSubClause = $('.ChildVerticalTab:visible .InnerUl li').first();
                $("#InnerUl-" + newMasterId).find('li.resp-tab-active').removeClass("resp-tab-active");
                $("#InnerUl-" + newMasterId).css({ 'height': '500px', 'overflow-y': 'scroll' });
                $("#" + firstSubClause.attr('id')).addClass("resp-tab-active");

                if (firstSubClause.length > 0) {
                    var newSubClauseId = parseInt(firstSubClause.attr('id')) || 0;

                    if (newSubClauseId === currentSubClauseId) {
                        return;
                    }

                    // Update hidden fields
                    $("#OldChecklistSubClauseId").val(currentSubClauseId);
                    $("#ChecklistSubClauseId").val(newSubClauseId);
                    previousSubClauseId = currentSubClauseId;
                    currentSubClauseId = newSubClauseId;
                    $("#SubClauseText").val(firstSubClause.text());

                    // Load questions for new sub-clause and show first page
                    loadQuestionsForSubClause(newSubClauseId);
                    showPage(1);
                }
            }, 200);
        });

    };

})(jQuery);



