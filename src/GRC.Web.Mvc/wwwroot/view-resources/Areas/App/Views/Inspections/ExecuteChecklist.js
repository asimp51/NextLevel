(function () {
    $(function () {
        var _inspectionsService = abp.services.app.inspections;
        var inspectionId = parseInt($('#InspectionId').val());

        // Fallback: if inspectionId is NaN, try to get from URL or other sources
        if (isNaN(inspectionId) || inspectionId <= 0) {
            // Try to get from URL query string
            var urlParams = new URLSearchParams(window.location.search);
            var urlInspectionId = urlParams.get('inspectionId');
            if (urlInspectionId) {
                inspectionId = parseInt(urlInspectionId);
            }
            // If still invalid, try to get from URL path (e.g., /ExecuteChecklist/123)
            if (isNaN(inspectionId) || inspectionId <= 0) {
                var pathMatch = window.location.pathname.match(/ExecuteChecklist\/(\d+)/i);
                if (pathMatch && pathMatch[1]) {
                    inspectionId = parseInt(pathMatch[1]);
                }
            }
        }

        var currentTitleIndex = 0;
        var currentSubtitleIndex = 0;
        var currentPage = 1;
        var answeredPagesStatus = {};
        var isSaving = false;

        // NC Details Modal
        var _ncDetailsModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Inspections/NcDetailsModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_NcDetailsModal.js',
            modalClass: 'NcDetailsModal',
            modalSize: 'modal-xl'
        });

        // Send to External Modal
        var _sendToExternalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Inspections/SendToExternalModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_SendToExternalModal.js',
            modalClass: 'SendToExternalModal'
        });

        // Send to Internal Modal
        var _sendToInternalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Inspections/SendToInternalModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_SendToInternalModal.js',
            modalClass: 'SendToInternalModal'
        });

        // Expose modals globally for use from NC Details Modal and partial views
        window._ncDetailsModal = _ncDetailsModal;
        window._sendToExternalModal = _sendToExternalModal;
        window._sendToInternalModal = _sendToInternalModal;
        window._inspectionId = inspectionId;

        // Initialize
        function init() {
            bindTabEvents();
            bindAccordionEvents();

            // Load first subtitle's questions on page load
            loadQuestionForSubtitle(0, 0, 1);
        }

        // Bind horizontal tab (Title) events
        function bindTabEvents() {
            // Horizontal tabs (Titles)
            $('.horizontal-nav .nav-link').on('click', function () {
                var $btn = $(this);
                var targetId = $btn.data('tab-target');
                var titleIndex = parseInt($btn.data('title-index'));

                // Update active state for horizontal tabs
                $('.horizontal-nav .nav-link').removeClass('active');
                $btn.addClass('active');

                // Hide all horizontal tab panes
                $('.horizontal-tab-content > .tab-pane').removeClass('active resp-tab-content-active').addClass('resp-accordion-closed');

                // Show target tab pane
                $(targetId).addClass('active resp-tab-content-active').removeClass('resp-accordion-closed');

                // Update hidden field
                $('#CurrentTitleIndex').val(titleIndex);
                currentTitleIndex = titleIndex;

                // Auto-select first subtitle in this title
                var $firstSubtitleBtn = $(targetId).find('.vertical-nav .nav-link').first();
                if ($firstSubtitleBtn.length > 0) {
                    $firstSubtitleBtn.click();
                }
            });

            // Vertical tabs (Subtitles)
            $('.vertical-nav .nav-link').on('click', function () {
                var $btn = $(this);
                var targetId = $btn.data('tab-target');
                var titleIndex = parseInt($btn.data('title-index'));
                var subtitleIndex = parseInt($btn.data('subtitle-index'));

                // Save current answer before switching (if any finding selected)
                if ($('input[name="findingId"]:checked').length > 0) {
                    saveCurrentAnswer();
                }

                // Update active state for vertical tabs within this title's tab pane
                var $tabPane = $btn.closest('.tab-pane');
                $tabPane.find('.vertical-nav .nav-link').removeClass('active');
                $btn.addClass('active');

                // Hide all subtitle content panes within this title
                $tabPane.find('.vertical-tab-content > .tab-pane').removeClass('active resp-tab-content-active').addClass('resp-accordion-closed');
                $tabPane.find('.vertical-tab-content > h2.resp-accordion').removeClass('resp-tab-active');

                // Show target subtitle pane
                $(targetId).addClass('active resp-tab-content-active').removeClass('resp-accordion-closed');

                // Update hidden fields
                $('#OldSubtitleIndex').val(currentSubtitleIndex);
                $('#CurrentSubtitleIndex').val(subtitleIndex);
                currentTitleIndex = titleIndex;
                currentSubtitleIndex = subtitleIndex;

                // Load question for this subtitle
                loadQuestionForSubtitle(titleIndex, subtitleIndex, 1);
            });
        }

        // Bind mobile accordion events
        function bindAccordionEvents() {
            // Title accordion (mobile)
            $(document).on('click', 'h2.title-accordion', function () {
                var $accordion = $(this);
                var targetId = $accordion.data('tab-target');
                var titleIndex = parseInt($accordion.data('title-index'));

                // Toggle this accordion
                $accordion.toggleClass('resp-tab-active');
                $(targetId).toggleClass('resp-tab-content-active resp-accordion-closed');

                // Update hidden field
                $('#CurrentTitleIndex').val(titleIndex);
                currentTitleIndex = titleIndex;
            });

            // Subtitle accordion (mobile)
            $(document).on('click', 'h2.subtitle-accordion', function () {
                var $accordion = $(this);
                var targetId = $accordion.data('tab-target');
                var titleIndex = parseInt($accordion.data('title-index'));
                var subtitleIndex = parseInt($accordion.data('subtitle-index'));

                // Save current answer before switching
                if ($('input[name="findingId"]:checked').length > 0) {
                    saveCurrentAnswer();
                }

                // Toggle this accordion
                $accordion.toggleClass('resp-tab-active');
                $(targetId).toggleClass('resp-tab-content-active resp-accordion-closed');

                // Update hidden fields
                $('#OldSubtitleIndex').val(currentSubtitleIndex);
                $('#CurrentSubtitleIndex').val(subtitleIndex);
                currentTitleIndex = titleIndex;
                currentSubtitleIndex = subtitleIndex;

                // Load question for this subtitle if opening
                if ($accordion.hasClass('resp-tab-active')) {
                    loadQuestionForSubtitle(titleIndex, subtitleIndex, 1);
                }
            });
        }

        // Load question for a specific subtitle via AJAX
        function loadQuestionForSubtitle(titleIndex, subtitleIndex, pageNumber) {
            var partialContainerId = '#Qpartial_' + titleIndex + '_' + subtitleIndex;
            var $container = $(partialContainerId);

            if ($container.length === 0) {
                console.error('Container not found: ' + partialContainerId);
                return;
            }

            // Show loading
            $container.html('<div class="text-center py-5"><i class="fas fa-spinner fa-spin fa-2x text-primary"></i><p class="mt-2 text-muted">' + app.localize('Loading') + '...</p></div>');

            $.ajax({
                url: abp.appPath + 'App/Inspections/AddEditQuestion',
                type: 'POST',
                data: {
                    inspectionId: inspectionId,
                    titleIndex: titleIndex,
                    subtitleIndex: subtitleIndex,
                    pageNumber: pageNumber || 1
                },
                success: function (result) {
                    $container.html(result);

                    // Update current page from loaded data
                    if (window.InspectionQuestionPaginationData) {
                        currentPage = window.InspectionQuestionPaginationData.currentPage;
                    }

                    // Load answered pages status for this subtitle
                    loadAnsweredPagesStatus(titleIndex, subtitleIndex);
                },
                error: function (xhr, status, error) {
                    console.error('Error loading question:', error);
                    $container.html('<div class="alert alert-danger m-3"><i class="fas fa-exclamation-triangle mr-2"></i>' + app.localize('ErrorLoadingQuestion') + '</div>');
                }
            });
        }

        // Load answered pages status for color-coded pagination
        function loadAnsweredPagesStatus(titleIndex, subtitleIndex) {
            var key = titleIndex + '_' + subtitleIndex;

            _inspectionsService.getAnsweredPagesByFindingStatusForSubtitle({
                inspectionId: inspectionId,
                titleIndex: titleIndex,
                subtitleIndex: subtitleIndex
            })
            .done(function (result) {
                answeredPagesStatus[key] = result;
                renderPaginationButtons(titleIndex, subtitleIndex);
            })
            .fail(function () {
                // Fallback: render gray buttons
                renderPaginationButtons(titleIndex, subtitleIndex);
            });
        }

        // Render pagination buttons with colors for current subtitle
        function renderPaginationButtons(titleIndex, subtitleIndex) {
            var key = titleIndex + '_' + subtitleIndex;
            var status = answeredPagesStatus[key];
            var $paginationContainer = $('#paginationButtons' + titleIndex + '_' + subtitleIndex);

            if ($paginationContainer.length === 0 || !window.InspectionQuestionPaginationData) {
                return;
            }

            var totalPages = window.InspectionQuestionPaginationData.totalPages;
            var html = '';

            for (var i = 1; i <= totalPages; i++) {
                var btnClass = getPageButtonClass(i, status);
                html += '<button type="button" class="btn-pagination ' + btnClass + '" data-page="' + i + '" data-title-index="' + titleIndex + '" data-subtitle-index="' + subtitleIndex + '">' + i + '</button>';
            }

            $paginationContainer.html(html);

            // Bind click events
            $paginationContainer.find('.btn-pagination').on('click', function () {
                var page = parseInt($(this).data('page'));
                var ti = parseInt($(this).data('title-index'));
                var si = parseInt($(this).data('subtitle-index'));

                // Save current answer before navigating
                saveCurrentAnswer(function () {
                    loadQuestionForSubtitle(ti, si, page);
                });
            });
        }

        // Get button class based on finding status
        function getPageButtonClass(pageNumber, status) {
            if (window.InspectionQuestionPaginationData && pageNumber === window.InspectionQuestionPaginationData.currentPage) {
                return 'active';
            }

            if (status) {
                if (status.compliantPages && status.compliantPages.indexOf(pageNumber) !== -1) {
                    return 'btn-compliant';
                }
                if (status.nonCompliantPages && status.nonCompliantPages.indexOf(pageNumber) !== -1) {
                    return 'btn-noncompliant';
                }
                if (status.notApplicablePages && status.notApplicablePages.indexOf(pageNumber) !== -1) {
                    return 'btn-notapplicable';
                }
                if (status.notAuditedPages && status.notAuditedPages.indexOf(pageNumber) !== -1) {
                    return 'btn-notaudited';
                }
            }

            return '';
        }

        // Save current answer (auto-save) - called from partial view's saveCurrentAnswer function
        window.saveCurrentAnswer = function (callback) {
            if (isSaving) {
                if (callback) callback();
                return;
            }

            var questionId = $('#QuestionId').val();
            var findingId = $('input[name="findingId"]:checked').val();
            // Get description from CKEditor if available, otherwise from textarea
            var description = '';
            var editorId = window.currentDescriptionEditorId;
            if (window.CKEDITOR && editorId && CKEDITOR.instances[editorId]) {
                description = CKEDITOR.instances[editorId].getData();
            } else {
                // Fallback: try to find any Description_ editor or textarea
                var $textarea = $('textarea.ckeditor-description:visible').first();
                if ($textarea.length > 0) {
                    var textareaId = $textarea.attr('id');
                    if (window.CKEDITOR && CKEDITOR.instances[textareaId]) {
                        description = CKEDITOR.instances[textareaId].getData();
                    } else {
                        description = $textarea.val();
                    }
                }
            }
            var reportFinding = $('#ReportFinding').is(':checked');

            // If no finding selected, skip save
            if (!findingId || !questionId) {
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

                    // Show NC button if created
                    if (result.ncCreated && result.ncId) {
                        $('#isviewFinding').show();
                        $('#isviewFinding').data('nc-id', result.ncId);
                    }
                }
            })
            .always(function () {
                isSaving = false;
                if (callback) callback();
            });
        };

        // Update current page button color
        function updateCurrentPageButtonColor(findingId) {
            var key = currentTitleIndex + '_' + currentSubtitleIndex;

            if (!answeredPagesStatus[key]) {
                answeredPagesStatus[key] = {
                    compliantPages: [],
                    nonCompliantPages: [],
                    notApplicablePages: [],
                    notAuditedPages: []
                };
            }

            var status = answeredPagesStatus[key];

            // Remove from all lists first
            removeFromAllLists(currentPage, status);

            // Add to appropriate list
            switch (findingId) {
                case 1:
                    status.compliantPages.push(currentPage);
                    break;
                case 2:
                    status.nonCompliantPages.push(currentPage);
                    break;
                case 3:
                    status.notAuditedPages.push(currentPage);
                    break;
                case 4:
                    status.notApplicablePages.push(currentPage);
                    break;
            }

            // Re-render pagination
            renderPaginationButtons(currentTitleIndex, currentSubtitleIndex);
        }

        // Remove page from all status lists
        function removeFromAllLists(page, status) {
            if (!status) return;

            var lists = ['compliantPages', 'nonCompliantPages', 'notApplicablePages', 'notAuditedPages'];
            lists.forEach(function (listName) {
                if (status[listName]) {
                    var idx = status[listName].indexOf(page);
                    if (idx !== -1) {
                        status[listName].splice(idx, 1);
                    }
                }
            });
        }

        // Listen for partial view loaded event
        $(document).on('inspectionQuestionPartialLoaded', function (e, data) {
            currentTitleIndex = data.titleIndex;
            currentSubtitleIndex = data.subtitleIndex;
            currentPage = data.currentPage;
        });

        // View NC button click handler (delegated for dynamically loaded content)
        $(document).on('click', '#isviewFinding, .btn-view-nc', function (e) {
            e.preventDefault();
            var ncId = $(this).data('nc-id');
            if (ncId) {
                _ncDetailsModal.open({ inspectionId: inspectionId, ncId: ncId });
            }
        });

        // NC closed event from modal - refresh the question to update UI
        $(document).on('ncClosed', function (e, data) {
            if (data && data.inspectionId == inspectionId) {
                loadQuestionForSubtitle(currentTitleIndex, currentSubtitleIndex, currentPage);
            }
        });

        // NC updated event from modal
        $(document).on('ncUpdated', function (e, data) {
            // Optionally refresh UI if needed
        });

        // Complete Inspection button
        $('#btnComplete').on('click', function () {
            completeInspection();
        });

        // Complete Inspection
        function completeInspection() {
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
