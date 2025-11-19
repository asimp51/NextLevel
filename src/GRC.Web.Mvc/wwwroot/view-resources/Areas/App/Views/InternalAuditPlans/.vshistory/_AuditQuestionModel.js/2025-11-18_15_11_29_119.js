(function ($) {
    debugger;
app.modals.ClauseAuditPlanChecklist = function () {
    var _modalManager;
    var currentClauseId = null;

    this.init = function (modalManager) {
        _modalManager = modalManager;
        console.log('Initializing custom tabs implementation...');

        // Initialize Bootstrap tabs
        initializeTabs();

        // Bind event handlers
        bindTabHandlers();
        bindPaginationHandlers();

        // Activate first tabs
        activateFirstTabs();
    };

    function initializeTabs() {
        console.log('Setting up tab functionality...');

        // Bootstrap handles the tab functionality automatically
        // We just need to set up our custom handlers
    }

    function bindTabHandlers() {
        // Horizontal tab change
        $('.horizontal-tabs .nav-link').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr('href');
            console.log('Horizontal tab activated:', target);

            // Reset vertical tabs in this horizontal tab
            setTimeout(function () {
                resetVerticalTabs(target);
            }, 100);
        });

        // Vertical tab change
        $('.vertical-tab').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr('href');
            currentClauseId = $(e.target).data('clause-id');
            console.log('Vertical tab activated:', target, 'Clause ID:', currentClauseId);

            // Initialize pagination for this clause
            setTimeout(function () {
                initializePagination(currentClauseId);
            }, 50);
        });
    }

    function resetVerticalTabs(horizontalTabId) {
        var $horizontalTab = $(horizontalTabId);
        var $firstVerticalTab = $horizontalTab.find('.vertical-tab').first();

        if ($firstVerticalTab.length > 0) {
            // Deactivate all vertical tabs in this section
            $horizontalTab.find('.vertical-tab').removeClass('active');
            $horizontalTab.find('.clause-content').removeClass('show active');

            // Activate first vertical tab
            $firstVerticalTab.addClass('active');
            $($firstVerticalTab.attr('href')).addClass('show active');

            currentClauseId = $firstVerticalTab.data('clause-id');
            initializePagination(currentClauseId);
        }
    }

    function activateFirstTabs() {
        // Activate first horizontal tab
        var $firstHorizontalTab = $('.horizontal-tabs .nav-link').first();
        $firstHorizontalTab.tab('show');

        // Then activate first vertical tab in that horizontal tab
        setTimeout(function () {
            var $firstVerticalTab = $('.vertical-tab').first();
            if ($firstVerticalTab.length > 0) {
                $firstVerticalTab.tab('show');
                currentClauseId = $firstVerticalTab.data('clause-id');
                initializePagination(currentClauseId);
            }
        }, 200);
    }

    function initializePagination(clauseId) {
        console.log('Initializing pagination for clause:', clauseId);

        var $clauseContent = $('#verticalTab_' + clauseId);
        if ($clauseContent.length === 0) {
            console.log('Clause content not found for ID:', clauseId);
            return;
        }

        var $questionsContainer = $clauseContent.find('.questions-container');
        var totalQuestions = $questionsContainer.find('.question-page').length;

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
            var $activeClause = $('.clause-content.active');
            showQuestion($activeClause, pageNumber);
        });

        // Previous button
        $(document).on('click.pagination', '.btn-nav-prev', function () {
            var $activeClause = $('.clause-content.active');
            var currentPage = parseInt($activeClause.find('.question-page.active').data('page')) || 1;
            showQuestion($activeClause, currentPage - 1);
        });

        // Next button
        $(document).on('click.pagination', '.btn-nav-next', function () {
            var $activeClause = $('.clause-content.active');
            var currentPage = parseInt($activeClause.find('.question-page.active').data('page')) || 1;
            var totalPages = $activeClause.find('.question-page').length;
            showQuestion($activeClause, currentPage + 1);
        });
    }
};
})(jQuery);