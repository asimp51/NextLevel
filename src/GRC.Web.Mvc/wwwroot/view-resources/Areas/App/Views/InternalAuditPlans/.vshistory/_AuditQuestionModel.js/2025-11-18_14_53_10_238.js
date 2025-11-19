(function ($) {
    app.modals.ClauseAuditPlanChecklist = function () {
        var _modalManager;
        var currentClauseId = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            console.log('Initializing audit checklist with Easy Responsive Tabs plugin...');

            // Initialize main horizontal tabs first
            $('#parentHorizontalTab').easyResponsiveTabs({
                type: 'default', // default, vertical, accordion
                width: 'auto',
                fit: true,
                closed: false,
                activate: function (event) {
                    console.log('Horizontal tab activated');
                    // Re-initialize vertical tabs when horizontal tab changes
                    setTimeout(initializeVerticalTabs, 100);
                }
            });

            // Initialize vertical tabs after horizontal tabs are ready
            setTimeout(function () {
                initializeVerticalTabs();
                bindPaginationHandlers();
            }, 500);
        };

        function initializeVerticalTabs() {
            console.log('Initializing vertical tabs...');

            // Find the currently active horizontal tab content
            var $activeHorizontalTab = $('.resp-tabs-container.hor_1 .resp-tab-content.resp-tab-active');
            var $verticalTabContainer = $activeHorizontalTab.find('.child-vertical-tab');

            if ($verticalTabContainer.length === 0) {
                console.log('No vertical tab container found in active tab');
                return;
            }

            // Check if vertical tabs are already initialized
            if ($verticalTabContainer.hasClass('resp-vtabs')) {
                console.log('Vertical tabs already initialized');
                return;
            }

            // Initialize vertical tabs
            $verticalTabContainer.easyResponsiveTabs({
                type: 'vertical',
                width: 'auto',
                fit: true,
                closed: false,
                tabidentify: 'ver_1',
                activate: function (event) {
                    var $activeTab = $(this);
                    var tabIndex = $activeTab.index();
                    var $verticalContainer = $activeTab.closest('.child-vertical-tab');
                    var $activeContent = $verticalContainer.find('.resp-tabs-container.ver_1 .resp-tab-content.resp-tab-active');

                    currentClauseId = $activeContent.data('clause-id');
                    console.log('Vertical tab activated, clause ID:', currentClauseId);

                    // Initialize pagination for this clause
                    initializePaginationForClause(currentClauseId, $activeContent);
                }
            });

            // Trigger first vertical tab after initialization
            setTimeout(function () {
                var $firstVerticalTab = $verticalTabContainer.find('.resp-tabs-list.ver_1 li').first();
                if ($firstVerticalTab.length > 0) {
                    $firstVerticalTab.trigger('click');
                }
            }, 300);
        }

        function initializePaginationForClause(clauseId, $clauseContent) {
            console.log('Initializing pagination for clause:', clauseId);

            var $questionsWrapper = $clauseContent.find('.questions-wrapper');
            var totalQuestions = $questionsWrapper.find('.question-page').length;

            console.log('Total questions found:', totalQuestions);

            if (totalQuestions > 0) {
                renderPaginationControls($clauseContent, 1, totalQuestions);
                showQuestion($clauseContent, 1);
            } else {
                $clauseContent.find('.pagination-controls').html('<p class="text-muted">No questions available</p>');
            }
        }

        function renderPaginationControls($container, currentPage, totalPages) {
            var $paginationContainer = $container.find('.pagination-controls');

            if (totalPages <= 1) {
                $paginationContainer.html('<p class="text-muted">Single question</p>');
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

            // Page numbers - show limited range around current page
            var startPage = Math.max(1, currentPage - 1);
            var endPage = Math.min(totalPages, currentPage + 1);

            // First page
            if (startPage > 1) {
                paginationHtml += '<button type="button" class="btn ' + (1 === currentPage ? 'btn-primary active' : 'btn-default') + ' btn-pagination btn-page-num" data-page="1">1</button>';
                if (startPage > 2) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
            }

            // Middle pages
            for (var i = startPage; i <= endPage; i++) {
                var btnClass = (i === currentPage) ? 'btn-primary active' : 'btn-default';
                paginationHtml += '<button type="button" class="btn ' + btnClass + ' btn-pagination btn-page-num" data-page="' + i + '">' + i + '</button>';
            }

            // Last page
            if (endPage < totalPages) {
                if (endPage < totalPages - 1) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
                paginationHtml += '<button type="button" class="btn ' + (totalPages === currentPage ? 'btn-primary active' : 'btn-default') + ' btn-pagination btn-page-num" data-page="' + totalPages + '">' + totalPages + '</button>';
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

            $paginationContainer.html(paginationHtml);
        }

        function showQuestion($container, pageNumber) {
            var $questionsWrapper = $container.find('.questions-wrapper');
            var totalQuestions = $questionsWrapper.find('.question-page').length;

            if (pageNumber < 1 || pageNumber > totalQuestions) {
                return;
            }

            // Hide all questions
            $questionsWrapper.find('.question-page').removeClass('active').addClass('d-none');

            // Show target question
            var $targetQuestion = $questionsWrapper.find('.question-page[data-page="' + pageNumber + '"]');
            $targetQuestion.removeClass('d-none').addClass('active');

            // Update page counter
            $container.find('.page-counter').text(pageNumber + ' of ' + totalQuestions);

            // Update pagination
            renderPaginationControls($container, pageNumber, totalQuestions);
        }

        function bindPaginationHandlers() {
            // Remove existing handlers to prevent duplicates
            $(document).off('click.pagination');

            // Page number click
            $(document).on('click.pagination', '.btn-page-num', function () {
                var pageNumber = parseInt($(this).data('page'));
                var $activeClause = $('.resp-tab-content.ver_1.resp-tab-active');
                showQuestion($activeClause, pageNumber);
            });

            // Previous button
            $(document).on('click.pagination', '.btn-nav-prev', function () {
                var $activeClause = $('.resp-tab-content.ver_1.resp-tab-active');
                var currentPage = parseInt($activeClause.find('.question-page.active').data('page')) || 1;
                showQuestion($activeClause, currentPage - 1);
            });

            // Next button
            $(document).on('click.pagination', '.btn-nav-next', function () {
                var $activeClause = $('.resp-tab-content.ver_1.resp-tab-active');
                var currentPage = parseInt($activeClause.find('.question-page.active').data('page')) || 1;
                var totalPages = $activeClause.find('.question-page').length;
                showQuestion($activeClause, currentPage + 1);
            });
        }
    };
})(jQuery);