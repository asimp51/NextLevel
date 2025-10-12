/*
=============================================================================
AUDIT QUESTION PAGINATION - FRONTEND JAVASCRIPT
=============================================================================
Replaces Next/Previous navigation with page-based navigation
Each page = One question
Shows answered status and progress
*/

(function () {
    $(function () {
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;

        // Pagination state
        var currentPage = 1;
        var totalPages = 0;
        var currentSubClauseId = 0;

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
                    "Id": 0  // Use page-based navigation
                },
                success: function (data) {
                    abp.ui.clearBusy();
                    debugger;

                    // Store pagination info
                    currentPage = data.currentPage || pageNumber;
                    totalPages = data.totalPages || 0;

                    // Render the question form
                    renderQuestionForm(data, checklistSubClauseId);

                    // Update pagination controls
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
        // Render Question Form (Update the partial view container)
        // =====================================================================
        function renderQuestionForm(data, checklistSubClauseId) {
            // Get the container for this sub-clause
            var container = $("#Qpartial" + checklistSubClauseId);

            // Build HTML (you may need to adjust based on your partial view structure)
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

            // Finding dropdown (if applicable)
            html += '<div class="form-group">';
            html += '<label>Finding:</label>';
            html += '<select id="FindingId" name="FindingId" class="form-control">';
            html += '<option value="">Select Finding</option>';
            // Add your finding options here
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

            // Update container
            container.html(html);
        }

        // =====================================================================
        // Update Pagination Controls
        // =====================================================================
        function updatePaginationControls(data) {
            var paginationHtml = '<div class="pagination-controls">';

            // Previous button
            if (data.hasPrevious) {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination" data-page="' + data.previousPage + '">';
                paginationHtml += '<i class="fa fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination" disabled>';
                paginationHtml += '<i class="fa fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            }

            // Page numbers (show 5 pages at a time)
            var startPage = Math.max(1, data.currentPage - 2);
            var endPage = Math.min(data.totalPages, data.currentPage + 2);

            // First page
            if (startPage > 1) {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination" data-page="1">1</button>';
                if (startPage > 2) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
            }

            // Page numbers
            for (var i = startPage; i <= endPage; i++) {
                if (i === data.currentPage) {
                    paginationHtml += '<button type="button" class="btn btn-primary btn-pagination active" data-page="' + i + '">' + i + '</button>';
                } else {
                    paginationHtml += '<button type="button" class="btn btn-default btn-pagination" data-page="' + i + '">' + i + '</button>';
                }
            }

            // Last page
            if (endPage < data.totalPages) {
                if (endPage < data.totalPages - 1) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination" data-page="' + data.totalPages + '">' + data.totalPages + '</button>';
            }

            // Next button
            if (data.hasNext) {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination" data-page="' + data.nextPage + '">';
                paginationHtml += 'Next <i class="fa fa-chevron-right"></i>';
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination" disabled>';
                paginationHtml += 'Next <i class="fa fa-chevron-right"></i>';
                paginationHtml += '</button>';
            }

            paginationHtml += '</div>';

            // Insert pagination controls (adjust selector to match your layout)
            var container = $("#Qpartial" + currentSubClauseId);
            container.find('.pagination-controls').remove(); // Remove old pagination
            container.append(paginationHtml); // Add new pagination
        }

        // =====================================================================
        // Event Handlers
        // =====================================================================

        // Initial load - Get first question when page loads
        $(document).ready(function (e) {
            debugger;
            var firstQuestionId = $("#QuestionId1").val();
            var firstSubClauseId = $("#ChecklistSubClauseId").val();
            var planId = $("#InternalAuditPlanId").val();
            var planChecklistId = $("#InternalAuditPlanChecklistId1").val();

            if (firstSubClauseId && planId && planChecklistId) {
                GetQuestionPartial(1, firstSubClauseId, planId, planChecklistId);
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

            // Load first question of this sub-clause
            GetQuestionPartial(1, subClauseId, planChecklistId, planId);
        });

        // Pagination button click handler
        $(document).on('click', '.btn-pagination', function (e) {
            e.preventDefault();

            var pageNumber = $(this).data('page');
            if (!pageNumber) return;

            var subClauseId = $("#ChecklistSubClauseId").val();
            var planId = $("#InternalAuditPlanId").val();
            var planChecklistId = $("#InternalAuditPlanChecklistId1").val();

            GetQuestionPartial(pageNumber, subClauseId, planId, planChecklistId);
        });

        // Keyboard navigation (optional - arrow keys)
        $(document).on('keydown', function (e) {
            if (totalPages === 0) return;

            // Left arrow - Previous
            if (e.keyCode === 37 && currentPage > 1) {
                e.preventDefault();
                GetQuestionPartial(currentPage - 1, currentSubClauseId,
                    $("#InternalAuditPlanId").val(),
                    $("#InternalAuditPlanChecklistId1").val());
            }

            // Right arrow - Next
            if (e.keyCode === 39 && currentPage < totalPages) {
                e.preventDefault();
                GetQuestionPartial(currentPage + 1, currentSubClauseId,
                    $("#InternalAuditPlanId").val(),
                    $("#InternalAuditPlanChecklistId1").val());
            }
        });

        // Save button handler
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

                    // Reload current question to update answered status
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
    });
})();

/*
=============================================================================
CSS STYLES (Add to your stylesheet)
=============================================================================
*/

var cssStyles = `
/* Pagination Controls */
.pagination-controls {
    margin: 20px 0;
    text-align: center;
    padding: 15px;
    background: #f8f9fa;
    border-radius: 5px;
}

.btn-pagination {
    margin: 0 5px;
    min-width: 40px;
}

.btn-pagination.active {
    background-color: #341F97;
    color: white;
    border-color: #341F97;
}

.pagination-ellipsis {
    margin: 0 10px;
    color: #999;
}

/* Question Container */
.question-container {
    padding: 20px;
    background: white;
    border-radius: 5px;
    box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.question-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
    padding-bottom: 15px;
    border-bottom: 2px solid #e9ecef;
}

.question-header h4 {
    margin: 0;
    color: #341F97;
}

/* Progress Bar */
.question-progress {
    margin-bottom: 20px;
}

.question-progress .progress {
    height: 25px;
}

.question-progress .progress-bar {
    background-color: #341F97;
    font-size: 14px;
    line-height: 25px;
}

/* Answered Badge */
.badge-success {
    background-color: #28a745;
    padding: 5px 10px;
    font-size: 13px;
}

.badge-warning {
    background-color: #ffc107;
    padding: 5px 10px;
    font-size: 13px;
}
`;
