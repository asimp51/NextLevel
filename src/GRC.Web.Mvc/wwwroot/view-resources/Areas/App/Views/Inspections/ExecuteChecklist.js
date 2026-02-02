(function () {
    $(function () {
        var _inspectionsService = abp.services.app.inspections;
        var inspectionId = parseInt($('#InspectionId').val());
        var currentPage = parseInt($('#CurrentPage').val());
        var totalPages = parseInt($('#TotalPages').val());
        var answeredPagesStatus = null;
        var isSaving = false;

        // Initialize
        function init() {
            loadAnsweredPagesStatus();
            bindEvents();
        }

        // Bind events
        function bindEvents() {
            // Finding button click - auto-save
            $('.btn-response').on('click', function () {
                var $btn = $(this);
                var $input = $btn.find('input[type="radio"]');
                var findingId = parseInt($input.val());

                // Update UI
                $('.btn-response').removeClass('active');
                $btn.addClass('active');
                $input.prop('checked', true);

                // Show/hide report finding section
                if (findingId === 2) {
                    $('#reportFindingSection').slideDown();
                } else {
                    $('#reportFindingSection').slideUp();
                    $('#ReportFinding').prop('checked', false);
                }

                // Auto-save
                saveCurrentAnswer();
            });

            // Report Finding checkbox change - auto-save
            $('#ReportFinding').on('change', function () {
                saveCurrentAnswer();
            });

            // Description blur - auto-save
            $('#Description').on('blur', function () {
                saveCurrentAnswer();
            });

            // Complete Inspection button
            $('#btnComplete').on('click', function () {
                completeInspection();
            });
        }

        // Load answered pages status for color-coded pagination
        function loadAnsweredPagesStatus() {
            _inspectionsService.getAnsweredPagesByFindingStatus(inspectionId)
                .done(function (result) {
                    answeredPagesStatus = result;
                    renderPaginationButtons();
                })
                .fail(function () {
                    // Fallback: render gray buttons
                    renderPaginationButtons();
                });
        }

        // Render pagination buttons with colors
        function renderPaginationButtons() {
            var html = '';

            for (var i = 1; i <= totalPages; i++) {
                var btnClass = getPageButtonClass(i);
                html += '<button type="button" class="page-btn ' + btnClass + '" data-page="' + i + '">' + i + '</button>';
            }

            $('#PaginationButtons').html(html);

            // Bind click events
            $('.page-btn').on('click', function () {
                var page = parseInt($(this).data('page'));
                if (page !== currentPage) {
                    navigateToPage(page);
                }
            });
        }

        // Get button class based on finding status
        function getPageButtonClass(pageNumber) {
            if (pageNumber === currentPage) {
                return 'current';
            }

            if (answeredPagesStatus) {
                if (answeredPagesStatus.compliantPages && answeredPagesStatus.compliantPages.indexOf(pageNumber) !== -1) {
                    return 'compliant';
                }
                if (answeredPagesStatus.nonCompliantPages && answeredPagesStatus.nonCompliantPages.indexOf(pageNumber) !== -1) {
                    return 'non-compliant';
                }
                if (answeredPagesStatus.notApplicablePages && answeredPagesStatus.notApplicablePages.indexOf(pageNumber) !== -1) {
                    return 'not-applicable';
                }
                if (answeredPagesStatus.notAuditedPages && answeredPagesStatus.notAuditedPages.indexOf(pageNumber) !== -1) {
                    return 'not-audited';
                }
            }

            return 'unanswered';
        }

        // Navigate to page (save current first, then load new)
        function navigateToPage(page) {
            if (isSaving) return;

            // Save current answer first
            saveCurrentAnswer(function () {
                // Then navigate
                window.location.href = abp.appPath + 'App/Inspections/ExecuteChecklist?inspectionId=' + inspectionId + '&page=' + page;
            });
        }

        // Save current answer (auto-save)
        function saveCurrentAnswer(callback) {
            if (isSaving) {
                if (callback) callback();
                return;
            }

            var questionId = $('#QuestionId').val();
            var findingId = $('input[name="findingId"]:checked').val();
            var description = $('#Description').val();
            var reportFinding = $('#ReportFinding').is(':checked');

            // If no finding selected, skip save
            if (!findingId) {
                if (callback) callback();
                return;
            }

            isSaving = true;

            _inspectionsService.saveChecklistAnswer({
                inspectionId: inspectionId,
                questionId: questionId,
                findingId: parseInt(findingId),
                description: description,
                reportFinding: reportFinding
            })
            .done(function (result) {
                if (result.success) {
                    // Update pagination button color for current page
                    updateCurrentPageButtonColor(parseInt(findingId));

                    // Update progress
                    updateProgress();

                    // Show NC button if created
                    if (result.ncCreated && result.ncId) {
                        showViewNcButton(result.ncId);
                    }
                }
            })
            .always(function () {
                isSaving = false;
                if (callback) callback();
            });
        }

        // Update current page button color
        function updateCurrentPageButtonColor(findingId) {
            if (!answeredPagesStatus) {
                answeredPagesStatus = {
                    compliantPages: [],
                    nonCompliantPages: [],
                    notApplicablePages: [],
                    notAuditedPages: []
                };
            }

            // Remove from all lists first
            removeFromAllLists(currentPage);

            // Add to appropriate list
            switch (findingId) {
                case 1:
                    answeredPagesStatus.compliantPages.push(currentPage);
                    break;
                case 2:
                    answeredPagesStatus.nonCompliantPages.push(currentPage);
                    break;
                case 3:
                    answeredPagesStatus.notAuditedPages.push(currentPage);
                    break;
                case 4:
                    answeredPagesStatus.notApplicablePages.push(currentPage);
                    break;
            }

            // Re-render pagination
            renderPaginationButtons();
        }

        // Remove page from all status lists
        function removeFromAllLists(page) {
            if (!answeredPagesStatus) return;

            var lists = ['compliantPages', 'nonCompliantPages', 'notApplicablePages', 'notAuditedPages'];
            lists.forEach(function (listName) {
                if (answeredPagesStatus[listName]) {
                    var idx = answeredPagesStatus[listName].indexOf(page);
                    if (idx !== -1) {
                        answeredPagesStatus[listName].splice(idx, 1);
                    }
                }
            });
        }

        // Update progress bar and count
        function updateProgress() {
            if (!answeredPagesStatus) return;

            var answeredCount =
                (answeredPagesStatus.compliantPages ? answeredPagesStatus.compliantPages.length : 0) +
                (answeredPagesStatus.nonCompliantPages ? answeredPagesStatus.nonCompliantPages.length : 0) +
                (answeredPagesStatus.notApplicablePages ? answeredPagesStatus.notApplicablePages.length : 0) +
                (answeredPagesStatus.notAuditedPages ? answeredPagesStatus.notAuditedPages.length : 0);

            var percent = totalPages > 0 ? Math.round((answeredCount / totalPages) * 100) : 0;

            $('#AnsweredCount').text(answeredCount);
            $('#ChecklistProgress')
                .css('width', percent + '%')
                .attr('aria-valuenow', percent)
                .text(percent + '%');
        }

        // Show View NC button
        function showViewNcButton(ncId) {
            var $section = $('#reportFindingSection');
            var $existingBtn = $('#ViewNcButton');

            if ($existingBtn.length === 0) {
                var btnHtml = '<a href="' + abp.appPath + 'App/Inspections/NcDetails?inspectionId=' + inspectionId + '&ncId=' + ncId + '" ' +
                    'class="btn btn-sm btn-outline-info ml-3" id="ViewNcButton">' +
                    '<i class="fas fa-eye mr-1"></i>' + app.localize('ViewNC') + '</a>';

                $section.find('.d-flex').append(btnHtml);
            }
        }

        // Complete Inspection
        function completeInspection() {
            // First get completion status
            _inspectionsService.getCompletionStatus(inspectionId)
                .done(function (status) {
                    var confirmMessage = app.localize('AreYouSureToFinish');

                    if (status.unansweredQuestions > 0) {
                        confirmMessage = status.unansweredQuestions + ' ' + app.localize('outof') + ' ' +
                            status.totalQuestions + ' ' + app.localize('questionsarenotanswered');
                    }

                    abp.message.confirm(
                        '',
                        confirmMessage,
                        function (isConfirmed) {
                            if (isConfirmed) {
                                // Save current answer first
                                saveCurrentAnswer(function () {
                                    // Then complete
                                    _inspectionsService.completeInspection({
                                        inspectionId: inspectionId,
                                        forceComplete: true
                                    })
                                    .done(function (result) {
                                        if (result.success) {
                                            abp.notify.success(app.localize('InspectionCompletedSuccessfully'));
                                            window.location.href = abp.appPath + 'App/Inspections';
                                        } else {
                                            abp.message.warn(result.message);
                                        }
                                    });
                                });
                            }
                        }
                    );
                });
        }

        // Initialize on page load
        init();
    });
})();
