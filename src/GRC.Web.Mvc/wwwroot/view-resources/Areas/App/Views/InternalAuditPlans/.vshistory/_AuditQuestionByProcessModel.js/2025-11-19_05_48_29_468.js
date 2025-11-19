(function ($) {
    app.modals.ProcessAuditPlanChecklist = function () {
        var _modalManager;
        var ckeditorInstances = {};

        this.init = function (modalManager) {
            _modalManager = modalManager;
            console.log('Initializing Process-based audit system...');

            // Detect RTL and apply if needed
            detectAndApplyRTL();

            initializeTabs();
            bindEventHandlers();

            // Initialize first process and sub-clause
            setTimeout(function () {
                var $firstActiveProcess = $('.horizontal-nav .nav-link.active').first();
                if ($firstActiveProcess.length) {
                    initializeFirstSubClause($firstActiveProcess);
                }
            }, 100);
        };

        function detectAndApplyRTL() {
            var isRTL = $('html').attr('dir') === 'rtl' || $('body').attr('dir') === 'rtl';
            if (isRTL) {
                console.log('RTL mode detected');
            }
        }

        function initializeTabs() {
            // Horizontal tabs (Processes)
            $('.horizontal-nav .nav-link').on('click', function () {
                var $this = $(this);
                var target = $this.data('tab-target');

                // Update active state
                $('.horizontal-nav .nav-link').removeClass('active');
                $this.addClass('active');

                // Show target content
                $('.horizontal-tab-content .tab-pane').removeClass('active');
                $(target).addClass('active');

                // Reset to first sub-clause in the new process
                resetSubClauseTabs(target);
            });

            // Vertical tabs (Sub-Clauses)
            $('.vertical-nav .nav-link').on('click', function () {
                var $this = $(this);
                var target = $this.data('tab-target');
                var processId = $this.data('process-id');
                var subClauseId = $this.data('subclause-id');

                // Update active state
                $this.closest('.vertical-nav').find('.nav-link').removeClass('active');
                $this.addClass('active');

                // Show target content
                $this.closest('.vertical-tabs-container').find('.vertical-tab-content .tab-pane').removeClass('active');
                $(target).addClass('active');

                // Initialize pagination for this sub-clause
                var $subClauseContent = $(target);
                initializePaginationForSubClause($subClauseContent);
            });
        }

        function resetSubClauseTabs(processTabId) {
            var $processTab = $(processTabId);
            var $firstSubClauseTab = $processTab.find('.vertical-nav .nav-link').first();

            if ($firstSubClauseTab.length > 0) {
                $firstSubClauseTab.trigger('click');
            }
        }

        function initializeFirstSubClause($processTab) {
            var target = $processTab.data('tab-target');
            var $processContent = $(target);
            var $firstSubClauseTab = $processContent.find('.vertical-nav .nav-link').first();

            if ($firstSubClauseTab.length > 0) {
                $firstSubClauseTab.trigger('click');
            }
        }

        function initializePaginationForSubClause($subClauseContent) {
            var processId = $subClauseContent.data('process-id');
            var subClauseId = $subClauseContent.data('subclause-id');

            console.log('Initializing pagination for process:', processId, 'sub-clause:', subClauseId);

            var $questionsContainer = $subClauseContent.find('.questions-container');
            var totalQuestions = $questionsContainer.find('.question-page').length;

            console.log('Total questions found for process ' + processId + ' sub-clause ' + subClauseId + ':', totalQuestions);

            if (totalQuestions > 0) {
                renderPaginationControls($subClauseContent, 1, totalQuestions);
                showQuestion($subClauseContent, 1);
            } else {
                $subClauseContent.find('.pagination-controls').html('<p class="text-muted">No questions available</p>');
            }
        }

        function showQuestion($subClauseContent, pageNumber) {
            var $questionsContainer = $subClauseContent.find('.questions-container');
            var totalQuestions = $questionsContainer.find('.question-page').length;

            if (pageNumber < 1 || pageNumber > totalQuestions) {
                return;
            }

            // Hide all questions in this sub-clause
            $questionsContainer.find('.question-page').removeClass('active');

            // Show target question
            var $targetQuestion = $questionsContainer.find('.question-page[data-page="' + pageNumber + '"]');
            $targetQuestion.addClass('active');

            // Update page counter for this sub-clause
            var processId = $subClauseContent.data('process-id');
            var subClauseId = $subClauseContent.data('subclause-id');
            $subClauseContent.find('.page-counter').text(pageNumber + ' of ' + totalQuestions);

            // Update pagination for this sub-clause
            renderPaginationControls($subClauseContent, pageNumber, totalQuestions);

            // Initialize CKEditor for the active question in this sub-clause
            initializeCKEditorForActiveQuestion($subClauseContent);
        }

        function renderPaginationControls($subClauseContent, currentPage, totalPages) {
            var $paginationContainer = $subClauseContent.find('.pagination-controls');
            var processId = $subClauseContent.data('process-id');
            var subClauseId = $subClauseContent.data('subclause-id');
            var isRTL = $('html').attr('dir') === 'rtl' || $('body').attr('dir') === 'rtl';

            if (totalPages <= 1) {
                $paginationContainer.html('<p class="text-muted">Single question</p>');
                return;
            }

            var paginationHtml = '';

            // Previous button - adjust for RTL
            var prevText = isRTL ? 'Next <i class="fas fa-chevron-right"></i>' : '<i class="fas fa-chevron-left"></i> Previous';
            var nextText = isRTL ? 'Previous <i class="fas fa-chevron-left"></i>' : 'Next <i class="fas fa-chevron-right"></i>';

            if (currentPage > 1) {
                paginationHtml += '<button type="button" class="btn btn-pagination prev" data-process="' + processId + '" data-subclause="' + subClauseId + '">';
                paginationHtml += prevText;
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-pagination prev" disabled data-process="' + processId + '" data-subclause="' + subClauseId + '">';
                paginationHtml += prevText;
                paginationHtml += '</button>';
            }

            // Page numbers
            paginationHtml += '<div class="page-numbers">';

            // Always show first page
            paginationHtml += '<button type="button" class="btn btn-page ' + (1 === currentPage ? 'active' : '') + '" data-page="1" data-process="' + processId + '" data-subclause="' + subClauseId + '">1</button>';

            // Calculate which pages to show
            var startPage = Math.max(2, currentPage - 1);
            var endPage = Math.min(totalPages - 1, currentPage + 1);

            // Show ellipsis after first page if needed
            if (startPage > 2) {
                paginationHtml += '<span class="pagination-ellipsis">...</span>';
            }

            // Show middle pages
            for (var i = startPage; i <= endPage; i++) {
                if (i !== 1 && i !== totalPages) {
                    var activeClass = (i === currentPage) ? 'active' : '';
                    paginationHtml += '<button type="button" class="btn btn-page ' + activeClass + '" data-page="' + i + '" data-process="' + processId + '" data-subclause="' + subClauseId + '">' + i + '</button>';
                }
            }

            // Show ellipsis before last page if needed
            if (endPage < totalPages - 1) {
                paginationHtml += '<span class="pagination-ellipsis">...</span>';
            }

            // Always show last page if there is more than 1 page
            if (totalPages > 1) {
                paginationHtml += '<button type="button" class="btn btn-page ' + (totalPages === currentPage ? 'active' : '') + '" data-page="' + totalPages + '" data-process="' + processId + '" data-subclause="' + subClauseId + '">' + totalPages + '</button>';
            }

            paginationHtml += '</div>';

            // Next button - adjust for RTL
            if (currentPage < totalPages) {
                paginationHtml += '<button type="button" class="btn btn-pagination next" data-process="' + processId + '" data-subclause="' + subClauseId + '">';
                paginationHtml += nextText;
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-pagination next" disabled data-process="' + processId + '" data-subclause="' + subClauseId + '">';
                paginationHtml += nextText;
                paginationHtml += '</button>';
            }

            $paginationContainer.html(paginationHtml);
        }

        function initializeCKEditorForActiveQuestion($subClauseContent) {
            var $activeQuestion = $subClauseContent.find('.question-page.active');
            if ($activeQuestion.length === 0) return;

            var questionId = $activeQuestion.data('question-id');
            var $textarea = $activeQuestion.find('.evidence-textarea');
            var textareaId = $textarea.attr('id');

            if (!textareaId) return;

            // Wait a bit to ensure the textarea is visible before initializing CKEditor
            setTimeout(function () {
                initializeCKEditorForTextarea(textareaId);
            }, 100);
        }

        function initializeCKEditorForTextarea(textareaId) {
            // Check if CKEditor is available
            if (typeof CKEDITOR === 'undefined') {
                console.warn('CKEditor is not loaded');
                return;
            }

            // Check if already initialized
            if (ckeditorInstances[textareaId]) {
                console.log('CKEditor already initialized for:', textareaId);
                return;
            }

            try {
                var isRTL = $('html').attr('dir') === 'rtl' || $('body').attr('dir') === 'rtl';

                // Initialize CKEditor with RTL support
                var editor = CKEDITOR.replace(textareaId, {
                    height: 100,
                    removePlugins: 'elementspath',
                    contentsLangDirection: isRTL ? 'rtl' : 'ltr'
                });

                // Store the instance reference
                ckeditorInstances[textareaId] = editor;

                console.log('CKEditor initialized for:', textareaId, 'in', isRTL ? 'RTL' : 'LTR', 'mode');

                // Handle editor destruction
                editor.on('destroy', function () {
                    delete ckeditorInstances[textareaId];
                });

            } catch (error) {
                console.error('CKEditor initialization error for ' + textareaId + ':', error);
            }
        }

        function bindEventHandlers() {
            // Remove existing pagination handlers to prevent duplicates
            $(document).off('click.processPagination');

            // Previous button - scoped to specific process/sub-clause
            $(document).on('click.processPagination', '.btn-pagination.prev', function () {
                var processId = $(this).data('process');
                var subClauseId = $(this).data('subclause');
                var $subClauseContent = $('#process_' + processId + '_subclause_' + subClauseId);
                var currentPage = parseInt($subClauseContent.find('.question-page.active').data('page')) || 1;
                if (currentPage > 1) {
                    showQuestion($subClauseContent, currentPage - 1);
                }
            });

            // Next button - scoped to specific process/sub-clause
            $(document).on('click.processPagination', '.btn-pagination.next', function () {
                var processId = $(this).data('process');
                var subClauseId = $(this).data('subclause');
                var $subClauseContent = $('#process_' + processId + '_subclause_' + subClauseId);
                var currentPage = parseInt($subClauseContent.find('.question-page.active').data('page')) || 1;
                var totalPages = $subClauseContent.find('.question-page').length;
                if (currentPage < totalPages) {
                    showQuestion($subClauseContent, currentPage + 1);
                }
            });

            // Page number buttons - scoped to specific process/sub-clause
            $(document).on('click.processPagination', '.btn-page', function () {
                var pageNumber = parseInt($(this).data('page'));
                var processId = $(this).data('process');
                var subClauseId = $(this).data('subclause');
                var $subClauseContent = $('#process_' + processId + '_subclause_' + subClauseId);
                showQuestion($subClauseContent, pageNumber);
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
                console.log('Cleaning up CKEditor instances...');
                for (var instanceId in ckeditorInstances) {
                    if (ckeditorInstances.hasOwnProperty(instanceId) && ckeditorInstances[instanceId]) {
                        try {
                            ckeditorInstances[instanceId].destroy();
                            console.log('Destroyed CKEditor instance:', instanceId);
                        } catch (error) {
                            console.error('Error destroying CKEditor instance:', error);
                        }
                    }
                }
                ckeditorInstances = {};
            });
        }
    };
})(jQuery);