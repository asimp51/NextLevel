(function ($) {
    app.modals.ClauseAuditPlanChecklist = function () {

        var _modalManager;
        var currentSubClauseId = 0;
        var currentHorizontalTabId = 0;

        this.init = function (modalManager) {
            debugger
            console.log('=== INITIALIZING CLAUSE AUDIT MODAL ===');
            _modalManager = modalManager;

            // Clean up any existing instances first
            cleanupExistingTabs();

            // Initialize main horizontal tabs
            initializeHorizontalTabs();

            // Set up manual tab activation as primary method
            setTimeout(function () {
                initializeManualTabSystem();
                bindEventHandlers();
                activateFirstTab();
            }, 500);
        };

        function cleanupExistingTabs() {
            console.log('Cleaning up existing tab instances...');

            // Remove any existing easyResponsiveTabs data
            $('#parentHorizontalTab').removeData('easyResponsiveTabs');
            $('.ChildVerticalTab').removeData('easyResponsiveTabs');

            // Remove any generated tab content
            $('.resp-tabs-container').find('.resp-tab-content').remove();
            $('.resp-tabs-list').find('li').removeClass('resp-tab-active');

            // Reset all displays
            $('.question-page').removeClass('active').addClass('d-none');
            $('.pagination-controls-wrapper').hide();
        }

        function initializeHorizontalTabs() {
            console.log('Initializing horizontal tabs...');

            try {
                $('#parentHorizontalTab').easyResponsiveTabs({
                    type: 'default',
                    width: 'auto',
                    fit: true,
                    closed: 'accordion',
                    tabidentify: 'hor_1',
                    activate: function (event) {
                        var tabId = $(this).attr('id');
                        console.log('Horizontal tab activated:', tabId);
                        currentHorizontalTabId = tabId;

                        // Re-initialize vertical tabs for this horizontal tab
                        setTimeout(function () {
                            initializeManualTabSystem();
                        }, 300);
                    }
                });
            } catch (error) {
                console.error('Error initializing horizontal tabs:', error);
                // Fallback: manual horizontal tabs
                setupManualHorizontalTabs();
            }
        }

        function setupManualHorizontalTabs() {
            console.log('Setting up manual horizontal tabs...');

            $('.OuterUl li').on('click', function () {
                var tabId = $(this).attr('id');
                console.log('Manual horizontal tab click:', tabId);

                // Update active state
                $('.OuterUl li').removeClass('resp-tab-active');
                $(this).addClass('resp-tab-active');

                // Hide all horizontal content
                $('.horizontal-tab-content').hide();

                // Show corresponding content (simplified for example)
                // This would need to match your actual content structure

                currentHorizontalTabId = tabId;
                initializeManualTabSystem();
            });

            // Activate first tab
            $('.OuterUl li').first().addClass('resp-tab-active');
        }

        function initializeManualTabSystem() {
            console.log('Initializing manual tab system...');

            // Remove existing handlers
            $('.sub-clause-tab').off('click.manual');

            // Get the current active horizontal tab content
            var $activeHorizontalContent = $('.resp-tabs-container.hor_1 .resp-tab-content.resp-tab-active .ChildVerticalTab');
            if ($activeHorizontalContent.length === 0) {
                // Fallback: use first horizontal tab
                $activeHorizontalContent = $('.ChildVerticalTab').first();
            }

            console.log('Active horizontal content found:', $activeHorizontalContent.length);

            // Set up vertical tabs for this horizontal section
            $activeHorizontalContent.find('.sub-clause-tab').on('click.manual', function () {
                var tabId = $(this).data('clause-id');
                var $tab = $(this);
                var $tabContainer = $tab.closest('.ChildVerticalTab');

                console.log('Vertical tab clicked. Tab ID:', $(this).attr('id'), 'Clause ID:', tabId);

                // Remove active class from all tabs in this group
                $tabContainer.find('.sub-clause-tab').removeClass('resp-tab-active');

                // Add active class to clicked tab
                $tab.addClass('resp-tab-active');

                // Hide all clause content in this group
                $tabContainer.find('.clause-content').removeClass('resp-tab-active').hide();

                // Show corresponding content using data-clause-id
                var $targetContent = $tabContainer.find('.clause-content[data-clause-id="' + tabId + '"]');
                console.log('Target content found:', $targetContent.length);

                $targetContent.addClass('resp-tab-active').show();

                // Update current subclause
                currentSubClauseId = tabId;

                // Update hidden fields
                $('#ChecklistSubClauseId').val(tabId);
                var clauseName = $tab.text();
                $('#SubClauseText').val(clauseName);

                // Initialize pagination for this clause
                initializeSubClausePagination(tabId, $tabContainer);
            });

            // Activate first vertical tab if none active
            var $activeVerticalTab = $activeHorizontalContent.find('.sub-clause-tab.resp-tab-active');
            if ($activeVerticalTab.length === 0) {
                $activeVerticalTab = $activeHorizontalContent.find('.sub-clause-tab').first();
            }

            if ($activeVerticalTab.length > 0) {
                $activeVerticalTab.trigger('click.manual');
            }
        }

        function activateFirstTab() {
            console.log('Activating first tab...');

            // Activate first horizontal tab if none active
            if (currentHorizontalTabId === 0) {
                var $firstHorizontalTab = $('.OuterUl li').first();
                if ($firstHorizontalTab.length > 0) {
                    $firstHorizontalTab.trigger('click');
                }
            }

            // Ensure we have an active vertical tab
            setTimeout(function () {
                var $activeVerticalTab = $('.sub-clause-tab.resp-tab-active');
                if ($activeVerticalTab.length === 0) {
                    $('.sub-clause-tab').first().trigger('click.manual');
                }
            }, 800);
        }

        function initializeSubClausePagination(subClauseId, $tabContainer) {
            console.log('Initializing pagination for sub-clause:', subClauseId);
            console.log('Tab container:', $tabContainer);

            // Find the questions container using data-clause-id within the current tab container
            var $questionsContainer = $tabContainer.find('.questions-wrapper[data-clause-id="' + subClauseId + '"]');
            console.log('Questions container found:', $questionsContainer.length);

            if ($questionsContainer.length === 0) {
                console.error('Questions container not found for clause:', subClauseId);
                console.log('Available clause containers:', $tabContainer.find('.questions-wrapper').length);
                $tabContainer.find('.questions-wrapper').each(function () {
                    console.log(' - Container with data-clause-id:', $(this).data('clause-id'));
                });
                return;
            }

            var totalQuestions = $questionsContainer.find('.question-page').length;
            console.log('Found questions for sub-clause ' + subClauseId + ':', totalQuestions);

            if (totalQuestions > 0) {
                // Initialize pagination controls
                initializePagination(subClauseId, totalQuestions, $tabContainer);

                // Show first question
                showQuestion(subClauseId, 1, $tabContainer);
            } else {
                console.warn('No questions found for sub-clause:', subClauseId);
                var $paginationContainer = $tabContainer.find('.pagination-controls[data-clause-pagination="' + subClauseId + '"]');
                $paginationContainer.html('<p class="text-muted">No questions available</p>');
            }
        }

        function initializePagination(subClauseId, totalPages, $tabContainer) {
            var $paginationContainer = $tabContainer.find('.pagination-controls[data-clause-pagination="' + subClauseId + '"]');
            if ($paginationContainer.length > 0 && totalPages > 0) {
                renderPaginationControls($paginationContainer, 1, totalPages);
            }
        }

        function renderPaginationControls(container, currentPage, totalPages) {
            if (totalPages <= 1) {
                container.html('<p class="text-muted">Single question</p>');
                return;
            }

            var paginationHtml = '';

            // Previous button
            if (currentPage > 1) {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination btn-nav-prev">';
                paginationHtml += '<i class="fal fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination" disabled>';
                paginationHtml += '<i class="fal fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            }

            // Page numbers
            var startPage = Math.max(1, currentPage - 1);
            var endPage = Math.min(totalPages, currentPage + 1);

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
            if (currentPage < totalPages) {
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

        function showQuestion(subClauseId, pageNumber, $tabContainer) {
            console.log('Showing question:', pageNumber, 'for sub-clause:', subClauseId);

            var $questionsContainer = $tabContainer.find('.questions-wrapper[data-clause-id="' + subClauseId + '"]');
            if ($questionsContainer.length > 0) {
                var totalQuestions = $questionsContainer.find('.question-page').length;

                if (pageNumber >= 1 && pageNumber <= totalQuestions) {
                    // Hide all questions
                    $questionsContainer.find('.question-page').removeClass('active').addClass('d-none');

                    // Show the selected question
                    var $targetQuestion = $questionsContainer.find('.question-page[data-page="' + pageNumber + '"]');
                    $targetQuestion.removeClass('d-none').addClass('active');

                    // Update page counter
                    var $pageCounter = $tabContainer.find('.page-counter[data-clause-counter="' + subClauseId + '"]');
                    $pageCounter.text(pageNumber + ' of ' + totalQuestions);

                    // Update pagination
                    var $paginationContainer = $tabContainer.find('.pagination-controls[data-clause-pagination="' + subClauseId + '"]');
                    if ($paginationContainer.length > 0) {
                        renderPaginationControls($paginationContainer, pageNumber, totalQuestions);
                    }
                }
            }
        }

        function bindEventHandlers() {
            console.log('Binding event handlers...');

            // Clean up existing handlers
            $(document).off('click.pagination');

            // Pagination button clicks
            $(document).on('click.pagination', '.btn-page-num', function () {
                var pageNumber = $(this).data('page');
                var $activeTabContainer = $('.sub-clause-tab.resp-tab-active').closest('.ChildVerticalTab');
                console.log('Page number clicked:', pageNumber, 'for sub-clause:', currentSubClauseId);
                showQuestion(currentSubClauseId, pageNumber, $activeTabContainer);
            });

            $(document).on('click.pagination', '.btn-nav-prev', function () {
                var $activeTabContainer = $('.sub-clause-tab.resp-tab-active').closest('.ChildVerticalTab');
                var currentPage = getCurrentPage(currentSubClauseId, $activeTabContainer);
                if (currentPage > 1) {
                    showQuestion(currentSubClauseId, currentPage - 1, $activeTabContainer);
                }
            });

            $(document).on('click.pagination', '.btn-nav-next', function () {
                var $activeTabContainer = $('.sub-clause-tab.resp-tab-active').closest('.ChildVerticalTab');
                var currentPage = getCurrentPage(currentSubClauseId, $activeTabContainer);
                var totalPages = getTotalPages(currentSubClauseId, $activeTabContainer);
                if (currentPage < totalPages) {
                    showQuestion(currentSubClauseId, currentPage + 1, $activeTabContainer);
                }
            });
        }

        function getCurrentPage(subClauseId, $tabContainer) {
            var $questionsContainer = $tabContainer.find('.questions-wrapper[data-clause-id="' + subClauseId + '"]');
            if ($questionsContainer.length > 0) {
                var $activeQuestion = $questionsContainer.find('.question-page.active');
                return $activeQuestion.length > 0 ? parseInt($activeQuestion.data('page')) : 1;
            }
            return 1;
        }

        function getTotalPages(subClauseId, $tabContainer) {
            var $questionsContainer = $tabContainer.find('.questions-wrapper[data-clause-id="' + subClauseId + '"]');
            if ($questionsContainer.length > 0) {
                return $questionsContainer.find('.question-page').length;
            }
            return 0;
        }
    };
})(jQuery);