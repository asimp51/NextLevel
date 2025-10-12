(function () {
    $(function () {
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;


        // Pagination state
        var currentPage = 1;
        var totalPages = 0;
        var currentSubClauseId = 0;
        var answeredPages = [];  // NEW: Track which pages are answered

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

        // =====================================================================
        // NEW: Get All Answered Pages for Current SubClause
        // =====================================================================
        function GetAnsweredPages(checklistSubClauseId, planId, internalAuditPlanChecklistId, callback) {
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/GetAnsweredQuestions",
                dataType: "json",
                async: true,
                data: {
                    "ChecklistSubClauseId": checklistSubClauseId,
                    "PlanId": planId,
                    "InternalAuditPlanChecklistId": internalAuditPlanChecklistId
                },
                success: function (data) {
                    // data should be array of question numbers that are answered
                    // e.g., [1, 3, 5, 7] means questions 1,3,5,7 are answered
                    answeredPages = data || [];
                    if (callback) callback();
                },
                error: function () {
                    answeredPages = [];
                    if (callback) callback();
                }
            });
        }

        // =====================================================================
        // MAIN FUNCTION: Get Question with Pagination
        // =====================================================================
        function GetQuestionPartial(pageNumber, checklistSubClauseId, planId, internalAuditPlanChecklistId) {
            debugger;
            currentPage = pageNumber;
            currentSubClauseId = checklistSubClauseId;

            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/AddEditQuestion",
                dataType: "json",
                async: true,
                data: {
                    "PageNumber": pageNumber,
                    "ChecklistSubClauseId": checklistSubClauseId,
                    "InternalAuditPlanChecklistId": internalAuditPlanChecklistId,
                    "PlanId": planId,
                    "Id": 0
                },
                success: function (data) {
                    abp.ui.clearBusy();
                    debugger;

                    // Store pagination info
                    currentPage = data.currentPage || pageNumber;
                    totalPages = data.totalPages || 0;

                    // Update answered pages list if current question is answered
                    if (data.isAnswered && answeredPages.indexOf(currentPage) === -1) {
                        answeredPages.push(currentPage);
                    } else if (!data.isAnswered && answeredPages.indexOf(currentPage) !== -1) {
                        answeredPages = answeredPages.filter(p => p !== currentPage);
                    }

                    // Render the question form
                    renderQuestionForm(data, checklistSubClauseId);

                    // Update pagination controls with answered status
                    updatePaginationControls(data);

                    // Initialize CKEDITOR
                    if (CKEDITOR.instances['description']) {
                        CKEDITOR.instances['description'].destroy();
                    }
                    CKEDITOR.replace('description', {
                        height: '100px',
                    });
                },
                error: function (xhr, status, error) {
                    abp.ui.clearBusy();
                    abp.message.error('Failed to load question: ' + error);
                }
            });
        }

        // =====================================================================
        // Render Question Form
        // =====================================================================
        function renderQuestionForm(data, checklistSubClauseId) {
            var container = $("#Qpartial" + checklistSubClauseId);

            var html = '<div class="question-container">';

            // Progress indicator
            html += '<div class="question-progress">';
            html += '<div class="progress">';
            html += '<div class="progress-bar" role="progressbar" style="width: ' + (data.progressPercent || 0) + '%">';
            html += (data.progressPercent || 0) + '%';
            html += '</div>';
            html += '</div>';
            html += '<p class="text-muted">Answered: ' + (data.totalAnswered || 0) + ' of ' + (data.totalPages || 0) + ' questions</p>';
            html += '</div>';

            // Question info
            html += '<div class="question-header">';
            html += '<h4>Question ' + (data.currentPage || 1) + ' of ' + (data.totalPages || 0) + '</h4>';

            // Answered indicator
            if (data.isAnswered) {
                html += '<span class="badge badge-success"><i class="fa fa-check"></i> Answered</span>';
            } else {
                html += '<span class="badge badge-warning"><i class="fa fa-question"></i> Not Answered</span>';
            }
            html += '</div>';

            // Question text
            html += '<div class="form-group">';
            html += '<label>Question:</label>';
            html += '<p class="form-control-static">' + (data.question || '') + '</p>';
            html += '</div>';

            // Answer form
            html += '<div class="form-group">';
            html += '<label>Answer Description:</label>';
            html += '<textarea id="description" name="description" class="form-control">' + (data.description || '') + '</textarea>';
            html += '</div>';

            // Hidden fields
            html += '<input type="hidden" id="AuditQuestionId" value="' + (data.auditQuestionId || '') + '" />';
            html += '<input type="hidden" id="QuestionId" value="' + (data.id || '') + '" />';
            html += '<input type="hidden" id="ChecklistSubClauseId" value="' + (data.checklistSubClauseId || '') + '" />';
            html += '<input type="hidden" id="CurrentPage" value="' + (data.currentPage || 1) + '" />';

            // Finding dropdown
            html += '<div class="form-group">';
            html += '<label>Finding:</label>';
            html += '<select id="FindingId" name="FindingId" class="form-control">';
            html += '<option value="">Select Finding</option>';
            html += '</select>';
            html += '</div>';

            // Report finding checkbox
            html += '<div class="form-group">';
            html += '<label>';
            html += '<input type="checkbox" id="ReportFinding" name="ReportFinding" ' + (data.reportFinding ? 'checked' : '') + ' />';
            html += ' Report this finding';
            html += '</label>';
            html += '</div>';

            html += '</div>'; // Close question-container

            container.html(html);
        }

        // =====================================================================
        // Update Pagination Controls WITH ANSWERED HIGHLIGHT
        // =====================================================================
        function updatePaginationControls(data) {
            var paginationHtml = '<div class="pagination-controls">';

            // Legend (show what colors mean)
            paginationHtml += '<div class="pagination-legend">';
            paginationHtml += '<span class="legend-item"><span class="legend-box answered"></span> Answered</span>';
            paginationHtml += '<span class="legend-item"><span class="legend-box current"></span> Current</span>';
            paginationHtml += '<span class="legend-item"><span class="legend-box unanswered"></span> Not Answered</span>';
            paginationHtml += '</div>';

            paginationHtml += '<div class="pagination-buttons">';

            // Previous button
            if (data.hasPrevious) {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination btn-nav" data-page="' + data.previousPage + '">';
                paginationHtml += '<i class="fa fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination btn-nav" disabled>';
                paginationHtml += '<i class="fa fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            }

            // Page numbers (show 10 pages at a time for better visibility)
            var startPage = Math.max(1, data.currentPage - 4);
            var endPage = Math.min(data.totalPages, data.currentPage + 5);

            // Adjust if at the beginning
            if (data.currentPage <= 5) {
                endPage = Math.min(10, data.totalPages);
            }
            // Adjust if at the end
            if (data.currentPage >= data.totalPages - 5) {
                startPage = Math.max(1, data.totalPages - 9);
            }

            // First page
            if (startPage > 1) {
                var isAnswered1 = answeredPages.indexOf(1) !== -1;
                var btnClass1 = 'btn-default';
                var iconHtml1 = '';

                if (isAnswered1) {
                    btnClass1 = 'btn-answered';
                    iconHtml1 = '<i class="fa fa-check page-check"></i>';
                }

                paginationHtml += '<button type="button" class="btn ' + btnClass1 + ' btn-pagination" data-page="1">';
                paginationHtml += iconHtml1 + '1</button>';

                if (startPage > 2) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
            }

            // Page numbers
            for (var i = startPage; i <= endPage; i++) {
                var isCurrentPage = (i === data.currentPage);
                var isAnswered = answeredPages.indexOf(i) !== -1;

                var btnClass = 'btn-default';
                var iconHtml = '';

                if (isCurrentPage) {
                    // Current page - primary blue color
                    btnClass = 'btn-primary active';
                } else if (isAnswered) {
                    // Answered page - green
                    btnClass = 'btn-answered';
                    iconHtml = '<i class="fa fa-check page-check"></i>';
                }

                paginationHtml += '<button type="button" class="btn ' + btnClass + ' btn-pagination" data-page="' + i + '">';
                paginationHtml += iconHtml + i + '</button>';
            }

            // Last page
            if (endPage < data.totalPages) {
                if (endPage < data.totalPages - 1) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }

                var isAnsweredLast = answeredPages.indexOf(data.totalPages) !== -1;
                var btnClassLast = 'btn-default';
                var iconHtmlLast = '';

                if (isAnsweredLast) {
                    btnClassLast = 'btn-answered';
                    iconHtmlLast = '<i class="fa fa-check page-check"></i>';
                }

                paginationHtml += '<button type="button" class="btn ' + btnClassLast + ' btn-pagination" data-page="' + data.totalPages + '">';
                paginationHtml += iconHtmlLast + data.totalPages + '</button>';
            }

            // Next button
            if (data.hasNext) {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination btn-nav" data-page="' + data.nextPage + '">';
                paginationHtml += 'Next <i class="fa fa-chevron-right"></i>';
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination btn-nav" disabled>';
                paginationHtml += 'Next <i class="fa fa-chevron-right"></i>';
                paginationHtml += '</button>';
            }

            paginationHtml += '</div>'; // Close pagination-buttons
            paginationHtml += '</div>'; // Close pagination-controls

            // Insert pagination controls
            var container = $("#Qpartial" + currentSubClauseId);
            container.find('.pagination-controls').remove();
            container.append(paginationHtml);
        }

        // =====================================================================
        // Event Handlers
        // =====================================================================

        // Initial load
        $(document).ready(function (e) {
            debugger;
            var firstSubClauseId = $("#ChecklistSubClauseId").val();
            var planId = $("#InternalAuditPlanId").val();
            var planChecklistId = $("#InternalAuditPlanChecklistId1").val();

            if (firstSubClauseId && planId && planChecklistId) {
                // First, get answered pages list
                GetAnsweredPages(firstSubClauseId, planId, planChecklistId, function () {
                    // Then load first question
                    GetQuestionPartial(1, firstSubClauseId, planId, planChecklistId);
                });
            }
        });

        // When user clicks on a sub-clause tab
        $(document).on('click touchstart', '.InnerUl li', function (e) {
            debugger;
            var subClauseId = $(this)[0].id;
            var planId = $("#InternalAuditPlanId").val();
            var planChecklistId = $("#InternalAuditPlanChecklistId1").val();

            $("#SubClauseText").val($(this)[0].innerText);
            $("#ChecklistSubClauseId").val(subClauseId);

            // Get answered pages for new sub-clause, then load first question
            GetAnsweredPages(subClauseId, planId, planChecklistId, function () {
                GetQuestionPartial(1, subClauseId, planId, planChecklistId);
            });
        });

        // Pagination button click
        $(document).on('click', '.btn-pagination', function (e) {
            e.preventDefault();

            var pageNumber = $(this).data('page');
            if (!pageNumber) return;

            var subClauseId = $("#ChecklistSubClauseId").val();
            var planId = $("#InternalAuditPlanId").val();
            var planChecklistId = $("#InternalAuditPlanChecklistId1").val();

            GetQuestionPartial(pageNumber, subClauseId, planId, planChecklistId);
        });

        // Keyboard navigation
        $(document).on('keydown', function (e) {
            if (totalPages === 0) return;

            if (e.keyCode === 37 && currentPage > 1) {
                e.preventDefault();
                GetQuestionPartial(currentPage - 1, currentSubClauseId,
                    $("#InternalAuditPlanId").val(),
                    $("#InternalAuditPlanChecklistId1").val());
            }

            if (e.keyCode === 39 && currentPage < totalPages) {
                e.preventDefault();
                GetQuestionPartial(currentPage + 1, currentSubClauseId,
                    $("#InternalAuditPlanId").val(),
                    $("#InternalAuditPlanChecklistId1").val());
            }
        });

        // Save button
        $('#saveBtn').click(function () {
            saveQuestion();
        });

        // =====================================================================
        // Save Question Function
        // =====================================================================
        function saveQuestion() {
            var auditQuestionId = $('#AuditQuestionId').val();
            var questionId = $('#QuestionId').val();
            var description = CKEDITOR.instances['description'].getData();
            var findingId = $('#FindingId').val();
            var reportFinding = $('#ReportFinding').is(':checked');

            var data = {
                Id: auditQuestionId || 0,
                QuestionId: questionId,
                ChecklistSubClauseId: currentSubClauseId,
                InternalAuditPlanChecklistId: $("#InternalAuditPlanChecklistId1").val(),
                Description: description,
                FindingId: findingId || null,
                ReportFinding: reportFinding
            };

            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/AuditQuestions/CreateOrEdit",
                data: JSON.stringify(data),
                contentType: "application/json",
                success: function (result) {
                    abp.ui.clearBusy();
                    abp.notify.success('Question saved successfully');

                    // Add current page to answered list
                    if (answeredPages.indexOf(currentPage) === -1) {
                        answeredPages.push(currentPage);
                    }

                    // Reload to update answered status and pagination colors
                    GetQuestionPartial(currentPage, currentSubClauseId,
                        $("#InternalAuditPlanId").val(),
                        $("#InternalAuditPlanChecklistId1").val());
                },
                error: function (xhr, status, error) {
                    abp.ui.clearBusy();
                    abp.message.error('Failed to save question: ' + error);
                }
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