(function ($) {
    app.modals.ClauseAuditPlanChecklist = function () {
        var _modalManager;
        var currentClauseId = null;
        var ckeditorInstances = {};

        this.init = function (modalManager) {
            _modalManager = modalManager;
            console.log('Initializing dynamic tab system with CKEditor...');

            initializeTabs();
            bindEventHandlers();

            // Initialize pagination for the first active clause
            setTimeout(function () {
                var $firstActiveClause = $('.clause-content.active').first();
                if ($firstActiveClause.length) {
                    currentClauseId = $firstActiveClause.data('clause-id');
                    initializePagination(currentClauseId);
                    initializeCKEditorForActiveQuestion();
                }
            }, 100);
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
                currentClauseId = $this.data('clause-id');

                // Update active state
                $this.closest('.vertical-nav').find('.nav-link').removeClass('active');
                $this.addClass('active');

                // Show target content
                $this.closest('.vertical-tabs-container').find('.vertical-tab-content .tab-pane').removeClass('active');
                $(target).addClass('active');

                // Initialize pagination for this clause
                initializePagination(currentClauseId);
                initializeCKEditorForActiveQuestion();
            });
        }

        function resetVerticalTabs(horizontalTabId) {
            var $horizontalTab = $(horizontalTabId);
            var $firstVerticalTab = $horizontalTab.find('.vertical-nav .nav-link').first();

            if ($firstVerticalTab.length > 0) {
                $firstVerticalTab.trigger('click');
            }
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
                paginationHtml += '<button type="button" class="btn btn-pagination prev">';
                paginationHtml += '<i class="fas fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-pagination prev" disabled>';
                paginationHtml += '<i class="fas fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            }

            // Page numbers
            var startPage = Math.max(1, currentPage - 1);
            var endPage = Math.min(totalPages, currentPage + 1);

            paginationHtml += '<div class="page-numbers">';

            // First page
            if (startPage > 1) {
                paginationHtml += '<button type="button" class="btn btn-page ' + (1 === currentPage ? 'active' : '') + '" data-page="1">1</button>';
                if (startPage > 2) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
            }

            // Middle pages
            for (var i = startPage; i <= endPage; i++) {
                var activeClass = (i === currentPage) ? 'active' : '';
                paginationHtml += '<button type="button" class="btn btn-page ' + activeClass + '" data-page="' + i + '">' + i + '</button>';
            }

            // Last page
            if (endPage < totalPages) {
                if (endPage < totalPages - 1) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
                paginationHtml += '<button type="button" class="btn btn-page ' + (totalPages === currentPage ? 'active' : '') + '" data-page="' + totalPages + '">' + totalPages + '</button>';
            }

            paginationHtml += '</div>';

            // Next button
            if (currentPage < totalPages) {
                paginationHtml += '<button type="button" class="btn btn-pagination next">';
                paginationHtml += 'Next <i class="fas fa-chevron-right"></i>';
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-pagination next" disabled>';
                paginationHtml += 'Next <i class="fas fa-chevron-right"></i>';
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
            $questionsContainer.find('.question-page').removeClass('active');

            // Show target question
            var $targetQuestion = $questionsContainer.find('.question-page[data-page="' + pageNumber + '"]');
            $targetQuestion.addClass('active');

            // Update page counter
            $container.find('.page-counter').text(pageNumber + ' of ' + totalQuestions);

            // Update pagination
            renderPaginationControls($container, pageNumber, totalQuestions);

            // Initialize CKEditor for the active question
            initializeCKEditorForActiveQuestion();
        }

        function initializeCKEditorForActiveQuestion() {
            var $activeQuestion = $('.question-page.active');
            if ($activeQuestion.length === 0) return;

            var questionId = $activeQuestion.data('question-id');
            var $textarea = $activeQuestion.find('.evidence-textarea');
            var textareaId = $textarea.attr('id');

            if (!textareaId) return;

            // Destroy existing CKEditor instance for this textarea if it exists
            if (ckeditorInstances[textareaId]) {
                ckeditorInstances[textareaId].destroy();
                delete ckeditorInstances[textareaId];
            }

            // Initialize CKEditor
            try {
                CKEDITOR.replace(textareaId, {
                    //toolbar: [
                    //    { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline'] },
                    //    { name: 'paragraph', items: ['NumberedList', 'BulletedList', '-', 'Blockquote'] },
                    //    { name: 'links', items: ['Link', 'Unlink'] },
                    //    { name: 'tools', items: ['Source'] }
                    //],
                    height: 150,
                    removePlugins: 'elementspath',
                  //  resize_enabled: false
                });

                // Store the instance reference
                ckeditorInstances[textareaId] = CKEDITOR.instances[textareaId];
            } catch (error) {
                console.error('CKEditor initialization error:', error);
            }
        }

        function bindEventHandlers() {
            // Pagination buttons - Fixed click issues
            $(document).off('click.pagination').on('click.pagination', '.btn-pagination.prev', function () {
                var $activeClause = $('.clause-content.active');
                var currentPage = parseInt($activeClause.find('.question-page.active').data('page')) || 1;
                if (currentPage > 1) {
                    showQuestion($activeClause, currentPage - 1);
                }
            });

            $(document).on('click.pagination', '.btn-pagination.next', function () {
                var $activeClause = $('.clause-content.active');
                var currentPage = parseInt($activeClause.find('.question-page.active').data('page')) || 1;
                var totalPages = $activeClause.find('.question-page').length;
                if (currentPage < totalPages) {
                    showQuestion($activeClause, currentPage + 1);
                }
            });

            $(document).on('click.pagination', '.btn-page', function () {
                var pageNumber = parseInt($(this).data('page'));
                var $activeClause = $('.clause-content.active');
                showQuestion($activeClause, pageNumber);
            });

            // Response buttons
            $(document).on('click', '.btn-response', function () {
                var $this = $(this);
                var $responseGroup = $this.closest('.response-buttons');

                // Remove active state from all buttons in this group
                $responseGroup.find('.btn-response').removeClass('active');

                // Add active state to clicked button
                $this.addClass('active');

                // Store the selected value
                var selectedValue = $this.data('value');
                console.log('Selected response:', selectedValue);
            });

            // Clean up CKEditor instances when modal closes
            $(document).on('hidden.bs.modal', function () {
                for (var instance in ckeditorInstances) {
                    if (ckeditorInstances.hasOwnProperty(instance) && ckeditorInstances[instance]) {
                        ckeditorInstances[instance].destroy();
                    }
                }
                ckeditorInstances = {};
            });
        }
    };
})(jQuery);