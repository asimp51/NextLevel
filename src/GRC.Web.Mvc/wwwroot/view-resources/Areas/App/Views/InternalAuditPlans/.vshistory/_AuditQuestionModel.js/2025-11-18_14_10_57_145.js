(function ($) {
    app.modals.ClauseAuditPlanChecklist = function () {

        var _modalManager;
        var currentSubClauseId = 0;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            // Initialize main horizontal tabs
            $('#parentHorizontalTab').easyResponsiveTabs({
                type: 'default',
                width: 'auto',
                fit: true,
                closed: 'accordion',
                tabidentify: 'hor_1',
                activate: function (event) {
                    console.log('Main tab activated:', $(this).attr('id'));
                    // Re-initialize vertical tabs when main tab changes
                    setTimeout(initializeVerticalTabs, 100);
                }
            });

            // Initialize vertical tabs after a delay to allow horizontal tabs to render
            setTimeout(function () {
                initializeVerticalTabs();
                bindEventHandlers();
            }, 500);
        };

        function initializeVerticalTabs() {
            console.log('Initializing vertical tabs...');

            $('.ChildVerticalTab').each(function (index) {
                var $this = $(this);
                var tabId = $this.attr('id');

                console.log('Setting up vertical tab:', tabId);

                // Check if the vertical tab container is visible (i.e., in the active horizontal tab)
                if (!$this.is(':visible')) {
                    console.log('Vertical tab container is not visible, skipping:', tabId);
                    return;
                }

                // Initialize easyResponsiveTabs for this vertical tab group
                $this.easyResponsiveTabs({
                    type: 'vertical',
                    width: 'auto',
                    fit: true,
                    tabidentify: 'ver_' + index,
                    activetab_bg: '#fff',
                    inactive_bg: '#F5F5F5',
                    active_border_color: '#c1c1c1',
                    active_content_border_color: '#5AB1D0',
                    activate: function (event) {
                        var clickedTabId = $(this).attr('id');
                        console.log('Sub-clause tab activated:', clickedTabId);
                        currentSubClauseId = clickedTabId;

                        // Initialize pagination for the activated sub-clause
                        setTimeout(function () {
                            initializeSubClausePagination(clickedTabId);
                        }, 100);
                    }
                });

                // Activate the first tab using the plugin's method
                // Note: easyResponsiveTabs does not have a direct method to activate by index, but we can trigger a click on the first tab
                setTimeout(function () {
                    var firstTab = $this.find('.resp-tabs-list li').first();
                    if (firstTab.length > 0) {
                        firstTab.trigger('click');
                        var firstTabId = firstTab.attr('id');
                        console.log('Activated first tab:', firstTabId);
                        currentSubClauseId = firstTabId;

                        // Initialize pagination for first tab
                        initializeSubClausePagination(firstTabId);
                    }
                }, 200);
            });
        }

        function initializeSubClausePagination(subClauseId) {
            console.log('Initializing pagination for sub-clause:', subClauseId);

            var questionsContainer = $('#Qpartial' + subClauseId);
            if (questionsContainer.length > 0) {
                var questionsWrapper = questionsContainer.find('.questions-wrapper');
                var totalQuestions = questionsWrapper.find('.question-page').length;

                console.log('Found questions:', totalQuestions);

                if (totalQuestions > 0) {
                    // Initialize pagination controls
                    initializePagination(subClauseId, totalQuestions);

                    // Show first question
                    showQuestion(subClauseId, 1);
                }
            }
        }

        function initializePagination(subClauseId, totalPages) {
            var paginationContainer = $('#paginationButtons' + subClauseId);
            if (paginationContainer.length > 0 && totalPages > 0) {
                renderPaginationControls(paginationContainer, 1, totalPages);
            }
        }

        function renderPaginationControls(container, currentPage, totalPages) {
            if (totalPages <= 1) {
                container.html('<p class="text-muted">Single question</p>');
                return;
            }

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

            // Page numbers
            var startPage = Math.max(1, currentPage - 2);
            var endPage = Math.min(totalPages, currentPage + 2);

            // First page
            if (startPage > 1) {
                paginationHtml += renderPageButton(1, currentPage);
                if (startPage > 2) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
            }

            // Page numbers
            for (var i = startPage; i <= endPage; i++) {
                paginationHtml += renderPageButton(i, currentPage);
            }

            // Last page
            if (endPage < totalPages) {
                if (endPage < totalPages - 1) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
                paginationHtml += renderPageButton(totalPages, currentPage);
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

            container.html(paginationHtml);
        }

        function renderPageButton(pageNum, currentPage) {
            var isCurrentPage = (pageNum === currentPage);
            var btnClass = isCurrentPage ? 'btn-primary active' : 'btn-default';

            return '<button type="button" class="btn ' + btnClass + ' btn-pagination btn-page-num" data-page="' + pageNum + '">' + pageNum + '</button>';
        }

        function showQuestion(subClauseId, pageNumber) {
            console.log('Showing question:', pageNumber, 'for sub-clause:', subClauseId);

            var questionsContainer = $('#Qpartial' + subClauseId);
            if (questionsContainer.length > 0) {
                var questionsWrapper = questionsContainer.find('.questions-wrapper');
                var totalQuestions = questionsWrapper.find('.question-page').length;

                if (pageNumber >= 1 && pageNumber <= totalQuestions) {
                    // Hide all questions
                    questionsWrapper.find('.question-page').addClass('d-none');

                    // Show the selected question
                    var targetQuestion = questionsWrapper.find('.question-page[data-page="' + pageNumber + '"]');
                    targetQuestion.removeClass('d-none');

                    // Update page counter
                    var pageCounter = questionsContainer.find('.page-counter');
                    pageCounter.text(pageNumber + ' of ' + totalQuestions);

                    // Update pagination
                    var paginationContainer = $('#paginationButtons' + subClauseId);
                    if (paginationContainer.length > 0) {
                        renderPaginationControls(paginationContainer, pageNumber, totalQuestions);
                    }
                }
            }
        }

        function bindEventHandlers() {
            // Pagination button clicks
            $(document).on('click', '.btn-page-num', function () {
                var pageNumber = $(this).data('page');
                showQuestion(currentSubClauseId, pageNumber);
            });

            $(document).on('click', '.btn-nav-prev', function () {
                var currentPage = getCurrentPage(currentSubClauseId);
                if (currentPage > 1) {
                    showQuestion(currentSubClauseId, currentPage - 1);
                }
            });

            $(document).on('click', '.btn-nav-next', function () {
                var currentPage = getCurrentPage(currentSubClauseId);
                var totalPages = getTotalPages(currentSubClauseId);
                if (currentPage < totalPages) {
                    showQuestion(currentSubClauseId, currentPage + 1);
                }
            });
        }

        function getCurrentPage(subClauseId) {
            var questionsContainer = $('#Qpartial' + subClauseId);
            if (questionsContainer.length > 0) {
                var activeQuestion = questionsContainer.find('.question-page:not(.d-none)');
                return activeQuestion.length > 0 ? parseInt(activeQuestion.data('page')) : 1;
            }
            return 1;
        }

        function getTotalPages(subClauseId) {
            var questionsContainer = $('#Qpartial' + subClauseId);
            if (questionsContainer.length > 0) {
                return questionsContainer.find('.question-page').length;
            }
            return 0;
        }
    };
})(jQuery);