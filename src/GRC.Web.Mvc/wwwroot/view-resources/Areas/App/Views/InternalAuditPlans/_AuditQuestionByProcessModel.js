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
                initializeFirstContent();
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
            $('.horizontal-nav .nav-link').on('click', function (e) {
                e.preventDefault();
                var $this = $(this);
                var target = $this.data('tab-target');

                console.log('Process tab clicked, target:', target);

                // Update active state
                $('.horizontal-nav .nav-link').removeClass('active');
                $this.addClass('active');

                // Show target content (use direct children only to preserve nested sub-clause active states)
                $('.horizontal-tab-content > .tab-pane').removeClass('active');
                $(target).addClass('active');

                // Initialize first sub-clause in the new process
                initializeFirstSubClauseInProcess(target);
            });

            // Vertical tabs (Sub-Clauses)
            $('.vertical-nav .nav-link').on('click', function (e) {
                e.preventDefault();
                var $this = $(this);
                var target = $this.data('tab-target');
                var processId = $this.data('process-id');
                var subClauseId = $this.data('subclause-id');

                console.log('Sub-clause tab clicked:', {
                    target: target,
                    processId: processId,
                    subClauseId: subClauseId,
                    element: $this
                });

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

        function initializeFirstContent() {
            var $firstActiveProcess = $('.horizontal-nav .nav-link.active').first();
            if ($firstActiveProcess.length) {
                var target = $firstActiveProcess.data('tab-target');
                console.log('Initial first process target:', target);
                initializeFirstSubClauseInProcess(target);
            } else {
                console.error('No active process tab found');
            }
        }

        function initializeFirstSubClauseInProcess(processTarget) {
            var $processContent = $(processTarget);
            var $firstSubClauseTab = $processContent.find('.vertical-nav .nav-link').first();

            console.log('First sub-clause tab found:', $firstSubClauseTab.length);

            if ($firstSubClauseTab.length > 0) {
                // Manually set active class and trigger initialization
                $firstSubClauseTab.closest('.vertical-nav').find('.nav-link').removeClass('active');
                $firstSubClauseTab.addClass('active');

                var target = $firstSubClauseTab.data('tab-target');
                var processId = $firstSubClauseTab.data('process-id');
                var subClauseId = $firstSubClauseTab.data('subclause-id');

                console.log('First sub-clause data:', { target, processId, subClauseId });

                // Show target content
                $firstSubClauseTab.closest('.vertical-tabs-container').find('.vertical-tab-content .tab-pane').removeClass('active');
                $(target).addClass('active');

                // Initialize pagination
                var $subClauseContent = $(target);
                initializePaginationForSubClause($subClauseContent);
            } else {
                console.error('No sub-clause tabs found in process:', processTarget);
            }
        }

        function initializePaginationForSubClause($subClauseContent) {
            var processId = $subClauseContent.data('process-id');
            var subClauseId = $subClauseContent.data('subclause-id');

            console.log('Initializing pagination for process:', processId, 'sub-clause:', subClauseId, 'content:', $subClauseContent);

            var $questionsContainer = $subClauseContent.find('.questions-container');
            var totalQuestions = $questionsContainer.find('.question-page').length;

            console.log('Total questions found:', totalQuestions);

            if (totalQuestions > 0) {
                // Ensure the first question has active class
                $questionsContainer.find('.question-page').removeClass('active');
                $questionsContainer.find('.question-page').first().addClass('active');

                renderPaginationControls($subClauseContent, 1, totalQuestions);
                updatePageCounter($subClauseContent, 1, totalQuestions);
                initializeCKEditorForActiveQuestion($subClauseContent);
            } else {
                $subClauseContent.find('.pagination-controls').html('<p class="text-muted">No questions available</p>');
            }
        }

        function showQuestion($subClauseContent, pageNumber) {
            var $questionsContainer = $subClauseContent.find('.questions-container');
            var totalQuestions = $questionsContainer.find('.question-page').length;

            console.log('Showing question:', pageNumber, 'of', totalQuestions);

            if (pageNumber < 1 || pageNumber > totalQuestions) {
                return;
            }

            // Hide all questions in this sub-clause
            $questionsContainer.find('.question-page').removeClass('active');

            // Show target question
            var $targetQuestion = $questionsContainer.find('.question-page[data-page="' + pageNumber + '"]');
            $targetQuestion.addClass('active');

            // Update page counter and pagination
            updatePageCounter($subClauseContent, pageNumber, totalQuestions);
            renderPaginationControls($subClauseContent, pageNumber, totalQuestions);

            // Initialize CKEditor for the active question
            initializeCKEditorForActiveQuestion($subClauseContent);
        }

        function updatePageCounter($subClauseContent, currentPage, totalPages) {
            var processId = $subClauseContent.data('process-id');
            var subClauseId = $subClauseContent.data('subclause-id');
            var $pageCounter = $subClauseContent.find('.page-counter');
            $pageCounter.text(currentPage + ' of ' + totalPages);
        }

        function renderPaginationControls($subClauseContent, currentPage, totalPages) {
            var $paginationContainer = $subClauseContent.find('.pagination-controls');
            var processId = $subClauseContent.data('process-id');
            var subClauseId = $subClauseContent.data('subclause-id');
            var isRTL = $('html').attr('dir') === 'rtl' || $('body').attr('dir') === 'rtl';

            console.log('Rendering pagination for:', { processId, subClauseId, currentPage, totalPages });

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

        // ... rest of the functions (initializeCKEditorForActiveQuestion, initializeCKEditorForTextarea, bindEventHandlers) remain the same
        function initializeCKEditorForActiveQuestion($subClauseContent) {
            var $activeQuestion = $subClauseContent.find('.question-page.active');
            if ($activeQuestion.length === 0) {
                console.log('No active question found for CKEditor initialization');
                return;
            }

            var questionId = $activeQuestion.data('question-id');
            var $textarea = $activeQuestion.find('.evidence-textarea');
            var textareaId = $textarea.attr('id');

            if (!textareaId) {
                console.log('No textarea found for active question');
                return;
            }

            console.log('Initializing CKEditor for textarea:', textareaId);

            setTimeout(function () {
                initializeCKEditorForTextarea(textareaId);
            }, 100);
        }

        function initializeCKEditorForTextarea(textareaId) {
            if (typeof CKEDITOR === 'undefined') {
                console.warn('CKEditor is not loaded');
                return;
            }

            if (ckeditorInstances[textareaId]) {
                console.log('CKEditor already initialized for:', textareaId);
                return;
            }

            try {
                var isRTL = $('html').attr('dir') === 'rtl' || $('body').attr('dir') === 'rtl';

                var editor = CKEDITOR.replace(textareaId, {
                    height: 100,
                    removePlugins: 'elementspath',
                    contentsLangDirection: isRTL ? 'rtl' : 'ltr'
                });

                ckeditorInstances[textareaId] = editor;

                console.log('CKEditor initialized for:', textareaId, 'in', isRTL ? 'RTL' : 'LTR', 'mode');

                editor.on('destroy', function () {
                    delete ckeditorInstances[textareaId];
                });

            } catch (error) {
                console.error('CKEditor initialization error for ' + textareaId + ':', error);
            }
        }

        function bindEventHandlers() {
            $(document).off('click.processPagination');

            // Previous button
            $(document).on('click.processPagination', '.btn-pagination.prev', function () {
                var processId = $(this).data('process');
                var subClauseId = $(this).data('subclause');
                var $subClauseContent = $('.subclause-content[data-process-id="' + processId + '"][data-subclause-id="' + subClauseId + '"]');
                var currentPage = parseInt($subClauseContent.find('.question-page.active').data('page')) || 1;
                console.log('Previous button clicked, current page:', currentPage);
                if (currentPage > 1) {
                    showQuestion($subClauseContent, currentPage - 1);
                }
            });

            // Next button
            $(document).on('click.processPagination', '.btn-pagination.next', function () {
                var processId = $(this).data('process');
                var subClauseId = $(this).data('subclause');
                var $subClauseContent = $('.subclause-content[data-process-id="' + processId + '"][data-subclause-id="' + subClauseId + '"]');
                var currentPage = parseInt($subClauseContent.find('.question-page.active').data('page')) || 1;
                var totalPages = $subClauseContent.find('.question-page').length;
                console.log('Next button clicked, current page:', currentPage, 'total pages:', totalPages);
                if (currentPage < totalPages) {
                    showQuestion($subClauseContent, currentPage + 1);
                }
            });

            // Page number buttons
            $(document).on('click.processPagination', '.btn-page', function () {
                var pageNumber = parseInt($(this).data('page'));
                var processId = $(this).data('process');
                var subClauseId = $(this).data('subclause');
                var $subClauseContent = $('.subclause-content[data-process-id="' + processId + '"][data-subclause-id="' + subClauseId + '"]');
                console.log('Page button clicked:', pageNumber);
                showQuestion($subClauseContent, pageNumber);
            });

            // Response buttons
            $(document).on('click', '.btn-response', function () {
                var $this = $(this);
                var $responseGroup = $this.closest('.response-buttons');
                $responseGroup.find('.btn-response').removeClass('active');
                $this.addClass('active');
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