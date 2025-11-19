(function ($) {
    app.modals.ClauseAuditPlanChecklist = function () {
        var _modalManager;
        var currentClauseIndex = 0;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            console.log('Initializing Easy Responsive Tabs...');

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
            // Clean up any existing instances
         //   cleanupTabs();

            // Initialize main horizontal tabs
         //   initializeHorizontalTabs();

            // Set up event handlers
            bindPaginationHandlers();
        };

        function cleanupTabs() {
            // Remove any existing tab data
            $('#parentHorizontalTab').removeData('easyResponsiveTabs');
            $('.vertical-tab-container').removeData('easyResponsiveTabs');

            // Reset active states
            $('.resp-tabs-list li').removeClass('resp-tab-active');
            $('.resp-tab-content').removeClass('resp-tab-active');
            $('.question-page').removeClass('active').addClass('d-none');
        }

        //function initializeHorizontalTabs() {
        //    console.log('Initializing horizontal tabs...');

        //    $('#parentHorizontalTab').easyResponsiveTabs({
        //        type: 'default',
        //        width: 'auto',
        //        fit: true,
        //        closed: false,
        //        activate: function (event, tab) {
        //            console.log('Horizontal tab activated:', tab);
        //            // Initialize vertical tabs for this tab after a short delay
        //            setTimeout(function () {
        //                initializeVerticalTabs(tab);
        //            }, 100);
        //        }
        //    });

        //    // Initialize vertical tabs for first tab immediately
        //    setTimeout(function () {
        //        initializeVerticalTabs(0);
        //    }, 300);
        //}

        //function initializeVerticalTabs(horizontalTabIndex) {
        //    console.log('Initializing vertical tabs for horizontal tab:', horizontalTabIndex);

        //    var $verticalContainer = $('#ChildVerticalTab_' + horizontalTabIndex);

        //    if ($verticalContainer.length === 0) {
        //        console.log('Vertical container not found for index:', horizontalTabIndex);
        //        return;
        //    }

        //    // Check if already initialized
        //    if ($verticalContainer.hasClass('resp-vtabs')) {
        //        console.log('Vertical tabs already initialized');
        //        return;
        //    }

        //    // Initialize vertical tabs
        //    $verticalContainer.easyResponsiveTabs({
        //        type: 'vertical',
        //        width: 'auto',
        //        fit: true,
        //        closed: false,
        //        activate: function (event, tab) {
        //            currentClauseIndex = tab;
        //            console.log('Vertical tab activated:', currentClauseIndex);

        //            // Initialize pagination for this clause
        //            setTimeout(function () {
        //                initializePagination(horizontalTabIndex, currentClauseIndex);
        //            }, 50);
        //        }
        //    });

        //    // Trigger first vertical tab
        //    setTimeout(function () {
        //        $verticalContainer.find('.resp-tabs-list.ver_1 li').first().click();
        //    }, 200);
        //}

        function initializePagination(horizontalIndex, verticalIndex) {
            console.log('Initializing pagination for tab:', horizontalIndex, verticalIndex);

            var $verticalContainer = $('#ChildVerticalTab_' + horizontalIndex);
            var $activeClause = $verticalContainer.find('.resp-tabs-container.ver_1 .resp-tab-content').eq(verticalIndex);

            if ($activeClause.length === 0) {
                console.log('Active clause not found');
                return;
            }

            var $questionsContainer = $activeClause.find('.questions-container');
            var totalQuestions = $questionsContainer.find('.question-page').length;

            console.log('Total questions:', totalQuestions);

            if (totalQuestions > 0) {
                renderPaginationControls($activeClause, 1, totalQuestions);
                showQuestion($activeClause, 1);
            } else {
                $activeClause.find('.pagination-controls').html('<p class="text-muted">No questions available</p>');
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

            // Page numbers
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
            var $questionsContainer = $container.find('.questions-container');
            var totalQuestions = $questionsContainer.find('.question-page').length;

            if (pageNumber < 1 || pageNumber > totalQuestions) {
                return;
            }

            // Hide all questions
            $questionsContainer.find('.question-page').removeClass('active').addClass('d-none');

            // Show target question
            var $targetQuestion = $questionsContainer.find('.question-page[data-page="' + pageNumber + '"]');
            $targetQuestion.removeClass('d-none').addClass('active');

            // Update page counter
            $container.find('.page-counter').text(pageNumber + ' of ' + totalQuestions);

            // Update pagination
            renderPaginationControls($container, pageNumber, totalQuestions);
        }

        function bindPaginationHandlers() {
            // Remove existing handlers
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