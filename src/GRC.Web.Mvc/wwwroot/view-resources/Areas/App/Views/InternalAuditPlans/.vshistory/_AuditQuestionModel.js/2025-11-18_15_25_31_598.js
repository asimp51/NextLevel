(function ($) {
    app.modals.ClauseAuditPlanChecklist = function () {
        var _modalManager;
        var currentPage = 1;
        var totalPages = 2;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            console.log('Initializing custom tab system...');

            initializeTabs();
            bindEventHandlers();
        };

        function initializeTabs() {
            // Horizontal tabs
            $('.horizontal-nav .nav-link').on('click', function () {
                var $this = $(this);
                var target = $this.data('tab-target');

                // Update active state
                $('.horizontal-nav .nav-link').removeClass('active');
                $this.addClass('active');

                // Show target content
                $('.horizontal-tab-content .tab-pane').removeClass('active');
                $(target).addClass('active');

                // Reset to first vertical tab in the new horizontal tab
                resetVerticalTabs(target);
            });

            // Vertical tabs
            $('.vertical-nav .nav-link').on('click', function () {
                var $this = $(this);
                var target = $this.data('tab-target');
                var $verticalContainer = $this.closest('.vertical-tabs-container');

                // Update active state
                $verticalContainer.find('.vertical-nav .nav-link').removeClass('active');
                $this.addClass('active');

                // Show target content
                $verticalContainer.find('.vertical-tab-content .tab-pane').removeClass('active');
                $(target).addClass('active');

                // Reset pagination
                currentPage = 1;
                updatePagination();
            });
        }

        function resetVerticalTabs(horizontalTabId) {
            var $horizontalTab = $(horizontalTabId);
            var $firstVerticalTab = $horizontalTab.find('.vertical-nav .nav-link').first();

            if ($firstVerticalTab.length > 0) {
                $firstVerticalTab.trigger('click');
            }
        }

        function bindEventHandlers() {
            // Pagination buttons
            $('.btn-pagination.prev').on('click', function () {
                if (currentPage > 1) {
                    currentPage--;
                    updatePagination();
                }
            });

            $('.btn-pagination.next').on('click', function () {
                if (currentPage < totalPages) {
                    currentPage++;
                    updatePagination();
                }
            });

            $('.btn-page').on('click', function () {
                currentPage = parseInt($(this).text());
                updatePagination();
            });

            // Response buttons
            $('.btn-response').on('click', function () {
                $('.btn-response').css({
                    'background': 'white',
                    'color': 'inherit'
                });

                $(this).css({
                    'background': '#341F97',
                    'color': 'white',
                    'border-color': '#341F97'
                });
            });
        }

        function updatePagination() {
            // Update page counter
            $('.page-counter').text(currentPage + ' of ' + totalPages);

            // Update pagination buttons
            $('.btn-pagination.prev').prop('disabled', currentPage === 1);
            $('.btn-pagination.next').prop('disabled', currentPage === totalPages);

            // Update page number buttons
            $('.btn-page').removeClass('active');
            $('.btn-page').eq(currentPage - 1).addClass('active');
        }
    };
})(jQuery);