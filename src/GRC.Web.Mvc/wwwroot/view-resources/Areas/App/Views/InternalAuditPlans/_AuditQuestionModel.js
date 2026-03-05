(function ($) {
    app.modals.ClauseAuditPlanChecklist = function () {
        var _modalManager;
        var ckeditorInstances = {};

        this.init = function (modalManager) {
            _modalManager = modalManager;
            console.log('Initializing RTL-compatible tab system...');

            // Detect RTL and adjust if needed
            detectAndApplyRTL();

            initializeTabs();
            bindEventHandlers();

            // Initialize pagination for the first active clause
            setTimeout(function () {
                var $firstActiveClause = $('.clause-content.active').first();
                if ($firstActiveClause.length) {
                    initializePaginationForClause($firstActiveClause);
                    initializeCKEditorForActiveQuestion($firstActiveClause);
                }
            }, 100);
        };

        function detectAndApplyRTL() {
            var isRTL = $('html').attr('dir') === 'rtl' || $('body').attr('dir') === 'rtl';
            if (isRTL) {
                console.log('RTL mode detected');
                // Additional RTL adjustments can be done here
            }
        }

        function initializeTabs() {
            // Horizontal tabs
            $('.horizontal-nav .nav-link').on('click', function () {
                var $this = $(this);
                var target = $this.data('tab-target');

                // Update active state
                $('.horizontal-nav .nav-link').removeClass('active');
                $this.addClass('active');

                // Show target content (use direct children only to preserve nested clause active states)
                $('.horizontal-tab-content > .tab-pane').removeClass('active');
                $(target).addClass('active');

                // Reset to first vertical tab in the new horizontal tab
                resetVerticalTabs(target);
            });

            // Vertical tabs
            $('.vertical-nav .nav-link').on('click', function () {
                var $this = $(this);
                var target = $this.data('tab-target');

                // Update active state
                $this.closest('.vertical-nav').find('.nav-link').removeClass('active');
                $this.addClass('active');

                // Show target content
                $this.closest('.vertical-tabs-container').find('.vertical-tab-content .tab-pane').removeClass('active');
                $(target).addClass('active');

                // Initialize pagination and CKEditor for this specific clause
                var $clauseContent = $(target);
                initializePaginationForClause($clauseContent);
                initializeCKEditorForActiveQuestion($clauseContent);
            });
        }

        function resetVerticalTabs(horizontalTabId) {
            var $horizontalTab = $(horizontalTabId);
            var $firstVerticalTab = $horizontalTab.find('.vertical-nav .nav-link').first();

            if ($firstVerticalTab.length > 0) {
                $firstVerticalTab.trigger('click');
            }
        }

        function initializePaginationForClause($clauseContent) {
            var clauseId = $clauseContent.data('clause-id');
            console.log('Initializing pagination for clause:', clauseId);

            var $questionsContainer = $clauseContent.find('.questions-container');
            var totalQuestions = $questionsContainer.find('.question-page').length;

            console.log('Total questions found for clause ' + clauseId + ':', totalQuestions);

            if (totalQuestions > 0) {
                renderPaginationControls($clauseContent, 1, totalQuestions);
                showQuestion($clauseContent, 1);
            } else {
                $clauseContent.find('.pagination-controls').html('<p class="text-muted">No questions available</p>');
            }
        }

        // Replace the renderPaginationControls function with this:
        function renderPaginationControls($clauseContent, currentPage, totalPages) {
            var $paginationContainer = $clauseContent.find('.pagination-controls');
            var clauseId = $clauseContent.data('clause-id');
            var isRTL = $('html').attr('dir') === 'rtl' || $('body').attr('dir') === 'rtl';

            if (totalPages <= 1) {
                $paginationContainer.html('<p class="text-muted">Single question</p>');
                return;
            }

            var paginationHtml = '';

            // Previous button - adjust for RTL
            var prevText = isRTL ? 'Next <i class="fas fa-chevron-right"></i>' : 'Previous';
            var nextText = isRTL ? 'Previous' : 'Next <i class="fas fa-chevron-right"></i>';

            if (currentPage > 1) {
                paginationHtml += '<button type="button" class="btn btn-pagination prev" data-clause="' + clauseId + '">';
                paginationHtml += prevText;
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-pagination prev" disabled data-clause="' + clauseId + '">';
                paginationHtml += prevText;
                paginationHtml += '</button>';
            }

            // Page numbers with ellipsis
            paginationHtml += '<div class="page-numbers">';

            // Always show first page
            paginationHtml += '<button type="button" class="btn btn-page ' + (1 === currentPage ? 'active' : '') + '" data-page="1" data-clause="' + clauseId + '">1</button>';

            // Calculate which pages to show
            var startPage = Math.max(2, currentPage - 1);
            var endPage = Math.min(totalPages - 1, currentPage + 1);

            // Show ellipsis after first page if needed
            if (startPage > 2) {
                paginationHtml += '<span class="pagination-ellipsis">...</span>';
            }

            // Show middle pages
            for (var i = startPage; i <= endPage; i++) {
                if (i !== 1 && i !== totalPages) { // Skip first and last as they're always shown
                    var activeClass = (i === currentPage) ? 'active' : '';
                    paginationHtml += '<button type="button" class="btn btn-page ' + activeClass + '" data-page="' + i + '" data-clause="' + clauseId + '">' + i + '</button>';
                }
            }

            // Show ellipsis before last page if needed
            if (endPage < totalPages - 1) {
                paginationHtml += '<span class="pagination-ellipsis">...</span>';
            }

            // Always show last page if there is more than 1 page
            if (totalPages > 1) {
                paginationHtml += '<button type="button" class="btn btn-page ' + (totalPages === currentPage ? 'active' : '') + '" data-page="' + totalPages + '" data-clause="' + clauseId + '">' + totalPages + '</button>';
            }

            paginationHtml += '</div>';

            // Next button - adjust for RTL
            if (currentPage < totalPages) {
                paginationHtml += '<button type="button" class="btn btn-pagination next" data-clause="' + clauseId + '">';
                paginationHtml += nextText;
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-pagination next" disabled data-clause="' + clauseId + '">';
                paginationHtml += nextText;
                paginationHtml += '</button>';
            }

            $paginationContainer.html(paginationHtml);
        }
        function showQuestion($clauseContent, pageNumber) {
            var $questionsContainer = $clauseContent.find('.questions-container');
            var totalQuestions = $questionsContainer.find('.question-page').length;

            if (pageNumber < 1 || pageNumber > totalQuestions) {
                return;
            }

            // Hide all questions in this clause
            $questionsContainer.find('.question-page').removeClass('active');

            // Show target question
            var $targetQuestion = $questionsContainer.find('.question-page[data-page="' + pageNumber + '"]');
            $targetQuestion.addClass('active');

            // Update page counter for this clause
            $clauseContent.find('.page-counter').text(pageNumber + ' of ' + totalQuestions);

            // Update pagination for this clause
            renderPaginationControls($clauseContent, pageNumber, totalQuestions);

            // Initialize CKEditor for the active question in this clause
            initializeCKEditorForActiveQuestion($clauseContent);
        }

        function initializeCKEditorForActiveQuestion($clauseContent) {
            var $activeQuestion = $clauseContent.find('.question-page.active');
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
                    //toolbar: [
                    //    { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline'] },
                    //    { name: 'paragraph', items: ['NumberedList', 'BulletedList', '-', 'Blockquote'] },
                    //    { name: 'links', items: ['Link', 'Unlink'] },
                    //    { name: 'tools', items: ['Source'] }
                    //],
                    height: 100,
                    removePlugins: 'elementspath',
                    //resize_enabled: false,
                    //autoGrow_minHeight: 150,
                    //autoGrow_maxHeight: 300,
                    //autoGrow_bottomSpace: 10,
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
            $(document).off('click.pagination');

            // Previous button - scoped to specific clause
            $(document).on('click.pagination', '.btn-pagination.prev', function () {
                var clauseId = $(this).data('clause');
                var $clauseContent = $('#clause_' + clauseId);
                var currentPage = parseInt($clauseContent.find('.question-page.active').data('page')) || 1;
                if (currentPage > 1) {
                    showQuestion($clauseContent, currentPage - 1);
                }
            });

            // Next button - scoped to specific clause
            $(document).on('click.pagination', '.btn-pagination.next', function () {
                var clauseId = $(this).data('clause');
                var $clauseContent = $('#clause_' + clauseId);
                var currentPage = parseInt($clauseContent.find('.question-page.active').data('page')) || 1;
                var totalPages = $clauseContent.find('.question-page').length;
                if (currentPage < totalPages) {
                    showQuestion($clauseContent, currentPage + 1);
                }
            });

            // Page number buttons - scoped to specific clause
            $(document).on('click.pagination', '.btn-page', function () {
                var pageNumber = parseInt($(this).data('page'));
                var clauseId = $(this).data('clause');
                var $clauseContent = $('#clause_' + clauseId);
                showQuestion($clauseContent, pageNumber);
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