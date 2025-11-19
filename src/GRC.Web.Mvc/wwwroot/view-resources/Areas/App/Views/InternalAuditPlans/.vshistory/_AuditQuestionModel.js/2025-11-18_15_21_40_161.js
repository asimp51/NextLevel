(function ($) {
    debugger;
app.modals.ClauseAuditPlanChecklist = function () {
    var _modalManager;
    var currentClauseId = null;

    this.init = function (modalManager) {
        _modalManager = modalManager;
        console.log('Initializing simple tabs implementation...');

        // Initialize tabs manually
        initializeTabs();

        // Bind event handlers
        bindEventHandlers();

        // Activate first tabs
        activateFirstTabs();
    };

    function initializeTabs() {
        console.log('Setting up tab functionality...');

        // Manual tab activation for horizontal tabs
        $('.horizontal-tabs .nav-link').on('click', function (e) {
            e.preventDefault();

            // Remove active class from all horizontal tabs
            $('.horizontal-tabs .nav-link').removeClass('active');

            // Add active class to clicked tab
            $(this).addClass('active');

            // Hide all horizontal tab content
            $('.tab-content .tab-pane').removeClass('active show');

            // Show target content
            var target = $(this).data('bs-target');
            $(target).addClass('active show');

            console.log('Horizontal tab activated:', target);

            // Reset vertical tabs for this horizontal tab
            resetVerticalTabs(target);
        });

        // Manual tab activation for vertical tabs
        $('.nav-pills .nav-link').on('click', function (e) {
            e.preventDefault();
            var $this = $(this);
            var $verticalTabList = $this.closest('.nav-pills');

            // Remove active class from all vertical tabs in this group
            $verticalTabList.find('.nav-link').removeClass('active');

            // Add active class to clicked tab
            $this.addClass('active');

            // Hide all vertical tab content in this group
            $verticalTabList.next().find('.tab-pane').removeClass('active show');

            // Show target content
            var target = $this.data('bs-target');
            $(target).addClass('active show');

            currentClauseId = $this.data('clause-id');
            console.log('Vertical tab activated:', target, 'Clause ID:', currentClauseId);

            // Initialize pagination
            initializePagination(currentClauseId);
        });
    }

    function resetVerticalTabs(horizontalTabId) {
        var $horizontalTab = $(horizontalTabId);
        var $firstVerticalTab = $horizontalTab.find('.nav-pills .nav-link').first();

        if ($firstVerticalTab.length > 0) {
            // Activate first vertical tab
            $firstVerticalTab.trigger('click');
        }
    }

    function activateFirstTabs() {
        // Activate first horizontal tab
        var $firstHorizontalTab = $('.horizontal-tabs .nav-link').first();
        $firstHorizontalTab.trigger('click');

        console.log('First tabs activated');
    }

    function initializePagination(clauseId) {
        console.log('Initializing pagination for clause:', clauseId);

        var $clauseContent = $('#clause_' + clauseId);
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
            paginationHtml += '<button type="button" class="btn btn-secondary btn-pagination btn-nav-prev">';
            paginationHtml += '<i class="fal fa-chevron-left"></i> Previous';
            paginationHtml += '</button>';
        } else {
            paginationHtml += '<button type="button" class="btn btn-secondary btn-pagination" disabled>';
            paginationHtml += '<i class="fal fa-chevron-left"></i> Previous';
            paginationHtml += '</button>';
        }

        // Page numbers
        var startPage = Math.max(1, currentPage - 1);
        var endPage = Math.min(totalPages, currentPage + 1);

        // First page
        if (startPage > 1) {
            paginationHtml += '<button type="button" class="btn ' + (1 === currentPage ? 'btn-primary' : 'btn-outline-primary') + ' btn-pagination btn-page-num" data-page="1">1</button>';
            if (startPage > 2) {
                paginationHtml += '<span class="pagination-ellipsis">...</span>';
            }
        }

        // Middle pages
        for (var i = startPage; i <= endPage; i++) {
            var btnClass = (i === currentPage) ? 'btn-primary' : 'btn-outline-primary';
            paginationHtml += '<button type="button" class="btn ' + btnClass + ' btn-pagination btn-page-num" data-page="' + i + '">' + i + '</button>';
        }

        // Last page
        if (endPage < totalPages) {
            if (endPage < totalPages - 1) {
                paginationHtml += '<span class="pagination-ellipsis">...</span>';
            }
            paginationHtml += '<button type="button" class="btn ' + (totalPages === currentPage ? 'btn-primary' : 'btn-outline-primary') + ' btn-pagination btn-page-num" data-page="' + totalPages + '">' + totalPages + '</button>';
        }

        // Next button
        if (currentPage < totalPages) {
            paginationHtml += '<button type="button" class="btn btn-secondary btn-pagination btn-nav-next">';
            paginationHtml += 'Next <i class="fal fa-chevron-right"></i>';
            paginationHtml += '</button>';
        } else {
            paginationHtml += '<button type="button" class="btn btn-secondary btn-pagination" disabled>';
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

    function bindEventHandlers() {
        // Pagination handlers
        $(document).off('click.pagination').on('click.pagination', '.btn-page-num', function () {
            var pageNumber = parseInt($(this).data('page'));
            var $activeClause = $('.clause-content.active');
            showQuestion($activeClause, pageNumber);
        });

        $(document).on('click.pagination', '.btn-nav-prev', function () {
            var $activeClause = $('.clause-content.active');
            var currentPage = parseInt($activeClause.find('.question-page.active').data('page')) || 1;
            showQuestion($activeClause, currentPage - 1);
        });

        $(document).on('click.pagination', '.btn-nav-next', function () {
            var $activeClause = $('.clause-content.active');
            var currentPage = parseInt($activeClause.find('.question-page.active').data('page')) || 1;
            var totalPages = $activeClause.find('.question-page').length;
            showQuestion($activeClause, currentPage + 1);
        });
    }
};
}) (jQuery);
