ï»¿(function ($) {
    debugger;
    app.modals.ProcessAuditPlanChecklist = function () {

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

        currentSubClauseId = parseInt($("#ChecklistSubClauseId").val()) || 0;
        previousSubClauseId = parseInt($("#OldChecklistSubClauseId").val()) || 0;
        currentProcessId = parseInt($("#OrganizationProcessId").val()) || 0;
        previousProcessId = parseInt($("#OldOrganizationProcessId").val()) || 0;
        console.log('âœ… Process-based audit initialized:', { currentSubClauseId, previousSubClauseId, currentProcessId, previousProcessId });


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
                useHash: false,
                history: true,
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
                useHash: false,
                history: true,
                tabidentify: 'ver_1',
                activetab_bg: '#fff',
                inactive_bg: '#F5F5F5',
                active_border_color: '#c1c1c1',
                active_content_border_color: '#5AB1D0'
            });

            // Get the first process (master clause) that's active or the first one
            var firstProcess = $('.OuterUl li.resp-tab-active').first();
            if (firstProcess.length === 0) {
                firstProcess = $('.OuterUl li').first();
            }

            if (firstProcess.length > 0) {
                var processId = parseInt(firstProcess.attr('id')) || 0;

                if (!processId) {
                    console.error('CRITICAL: First process tab has invalid ID:', firstProcess.attr('id'));
                    abp.message.error('Unable to load audit questions. Invalid process ID.');
                    return;
                }

                // Find first sub-clause under this process
                var firstSubClause = $("#InnerUl-" + processId + " li").first();

                if (firstSubClause.length > 0) {
                    $("#InnerUl-" + processId).css({ 'height': '500px', 'overflow-y': 'scroll' });

                    // Parse sub-clause ID from tab ID (format: processId-something-subClauseId)
                    var tabId = firstSubClause.attr('id');
                    console.log('First sub-clause tab ID:', tabId);

                    var ids = tabId.split("-");
                    var subClauseId = parseInt(ids[2]) || 0;

                    if (!subClauseId) {
                        console.error('CRITICAL: First sub-clause has invalid ID format:', tabId, 'Parsed:', ids);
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


            // Function to render pagination controls (Process version)
            function renderPaginationControls() {
                debugger
                console.log('renderPaginationControls (Process) called - currentPage:', currentPage, 'totalPages:', totalPages);

                // Always read current process and sub-clause IDs from hidden fields
                var currentProcessIdFromField = parseInt($("#OrganizationProcessId").val()) || 0;
                var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

                // Use process+sub-clause-specific pagination container ID
                var paginationButtonsId = '#paginationButtons' + currentProcessIdFromField + '_' + currentSubClauseIdFromField;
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

                // Update pagination container (process+sub-clause-specific)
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
                    console.error('âŒ VALIDATION FAILED: subClauseId or processId is missing or 0');
                    console.error('Hidden field values:', {
                        '#ChecklistSubClauseId': $("#ChecklistSubClauseId").val(),
                        '#OrganizationProcessId': $("#OrganizationProcessId").val()
                    });
                    abp.message.error('Missing required fields for navigation: Process ID or SubClause ID missing');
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

                // Always read current IDs from hidden fields
                var currentProcessIdFromField = parseInt($("#OrganizationProcessId").val()) || 0;
                var currentSubClauseIdFromField = parseInt($("#ChecklistSubClauseId").val()) || 0;

                if (isViewMode) {
                    // In view mode, render simple pagination without color-coding
                    console.log('View mode - rendering simple pagination without colors');

                    // Hide the legend in view mode
                    $("#paginationLegend" + currentProcessIdFromField + "_" + currentSubClauseIdFromField).hide();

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
                        initializeCKEditor(currentProcessIdFromField, currentSubClauseIdFromField, _$auditQuestionInformationForm);
                      //  bindEventHandlers(questionId, _$auditQuestionInformationForm);
                    }
                } else {
                    // Edit mode - load answered pages and render with color-coding
                    var planId = $("#InternalAuditPlanId").val();
                    var internalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId1").val();

                    console.log('Calling loadAnsweredPages with:', { currentProcessId: currentProcessIdFromField, currentSubClauseId: currentSubClauseIdFromField, planId: planId, internalAuditPlanChecklistId: internalAuditPlanChecklistId });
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
                          //  bindEventHandlers(questionId, _$auditQuestionInformationForm);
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

        
            };


        };

    }) (jQuery);




