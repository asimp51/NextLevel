(function () {
    $(function () {
        var _inspectionsService = abp.services.app.inspections;

        // State
        var checklistData = {};
        var currentPageIndex = 0;
        var inspectionId = parseInt($('#InspectionId').val());
        var responses = {}; // Store responses by question ID
        var activeActionPanel = null;

        // Initialize
        function init() {
            // Parse checklist JSON data
            var jsonData = $('#ChecklistJsonData').val();
            if (jsonData && jsonData !== '{}') {
                try {
                    checklistData = JSON.parse(jsonData);
                } catch (e) {
                    console.error('Error parsing checklist JSON:', e);
                    checklistData = { titles: [] };
                }
            } else {
                checklistData = { titles: [] };
            }

            // Render pages
            renderPages();

            // Bind events
            bindEvents();

            // Show first page
            if (checklistData.titles && checklistData.titles.length > 0) {
                showPage(0);
            }

            // Update progress
            updateProgress();
        }

        // Render all pages
        function renderPages() {
            var $navContainer = $('#pageNavigation');
            var $contentContainer = $('#pageContentContainer');

            $navContainer.empty();
            $contentContainer.empty();

            if (!checklistData.titles || checklistData.titles.length === 0) {
                $contentContainer.html('<div class="alert alert-warning m-4"><i class="fas fa-exclamation-triangle mr-2"></i>' + app.localize('NoChecklistDataAvailable') + '</div>');
                return;
            }

            checklistData.titles.forEach(function (page, pageIndex) {
                // Create navigation button
                var $navBtn = $('<button type="button" class="page-nav-btn" data-page-index="' + pageIndex + '">' +
                    (page.title || app.localize('UntitledPage')) +
                    '</button>');
                $navContainer.append($navBtn);

                // Create page content
                var $page = $('<div class="checklist-page-view" data-page-index="' + pageIndex + '"></div>');

                // Page title
                if (page.title) {
                    $page.append('<h3 class="page-title-view">' + escapeHtml(page.title) + '</h3>');
                }

                // Page description (if exists)
                if (page.description) {
                    $page.append('<p class="page-description-view text-muted">' + escapeHtml(page.description) + '</p>');
                }

                // Track question number across sections for this page
                var questionCounter = 0;

                // Check for new mixed items structure first
                if (page.items && page.items.length > 0) {
                    page.items.forEach(function (item, itemIndex) {
                        if (item.type === 'section' || item.subtitle !== undefined) {
                            // It's a section
                            var $section = renderSection(item, pageIndex, itemIndex, questionCounter);
                            $page.append($section);
                            // Count questions in this section
                            if (item.questions) {
                                questionCounter += item.questions.length;
                            }
                        } else {
                            // It's a standalone question
                            questionCounter++;
                            var $question = renderQuestion(item, pageIndex, -1, questionCounter - 1);
                            $page.append($question);
                        }
                    });
                }
                // Fall back to old subtitles structure
                else if (page.subtitles && page.subtitles.length > 0) {
                    page.subtitles.forEach(function (section, sectionIndex) {
                        var $section = renderSection(section, pageIndex, sectionIndex, questionCounter);
                        $page.append($section);
                        if (section.questions) {
                            questionCounter += section.questions.length;
                        }
                    });
                }

                $contentContainer.append($page);
            });
        }

        // Render a section
        function renderSection(section, pageIndex, sectionIndex, baseQuestionNumber) {
            baseQuestionNumber = baseQuestionNumber || 0;
            var isRepeat = section.isRepeat === true || section.isRepeat === 'true';
            var $section = $('<div class="checklist-section-view' + (isRepeat ? ' repeat-section' : '') + '" data-section-index="' + sectionIndex + '"></div>');

            // Section header
            if (section.subtitle) {
                var $header = $('<div class="section-header-view"></div>');
                var $title = $('<div class="section-title-view">' + escapeHtml(section.subtitle));
                if (isRepeat) {
                    $title.append(' <span class="badge badge-info"><i class="fas fa-redo mr-1"></i>' + app.localize('Repeat') + '</span>');
                }
                $title.append('</div>');
                $header.append($title);
                $section.append($header);
            }

            // Questions container
            var $questionsContainer = $('<div class="section-questions-view"></div>');

            if (section.questions && section.questions.length > 0) {
                section.questions.forEach(function (question, questionIndex) {
                    var $question = renderQuestion(question, pageIndex, sectionIndex, baseQuestionNumber + questionIndex);
                    $questionsContainer.append($question);
                });
            }

            $section.append($questionsContainer);

            // Add repeat button for repeat sections
            if (isRepeat) {
                var $repeatBtn = $('<button type="button" class="btn btn-outline-info btn-sm repeat-section-btn">' +
                    '<i class="fas fa-plus mr-1"></i>' + app.localize('AddAnotherResponse') +
                    '</button>');
                $section.append($repeatBtn);
            }

            return $section;
        }

        // Render a question
        function renderQuestion(question, pageIndex, sectionIndex, questionIndex) {
            var questionId = question.id;
            var responseType = question.responseType || 'yesnona';
            var isTitleField = question.isTitleField === true;
            var isRequired = question.required === true;
            var questionNumber = questionIndex + 1;

            var $card = $('<div class="question-card' + (isRequired ? ' required' : '') + '" data-question-id="' + questionId + '" data-response-type="' + responseType + '"></div>');

            // Question header
            var $header = $('<div class="question-header"></div>');
            var $text = $('<div class="question-text"></div>');
            $text.append('<span class="question-number">Q' + questionNumber + '</span>');
            $text.append(escapeHtml(question.question || ''));
            if (isRequired) {
                $text.append('<span class="required-indicator">*</span>');
            }
            $header.append($text);
            $card.append($header);

            // Response input
            var $response = $('<div class="question-response"></div>');
            $response.append(renderResponseInput(question));
            $card.append($response);

            // Question footer with 3 action buttons (like SafetyCulture) - for non-title fields only
            if (!isTitleField) {
                var $footer = $('<div class="question-footer-actions"></div>');
                $footer.append('<button type="button" class="btn-question-action btn-add-note" data-question-id="' + questionId + '">' +
                    '<i class="far fa-sticky-note"></i> ' + app.localize('AddNote') + '</button>');
                $footer.append('<button type="button" class="btn-question-action btn-attach-media" data-question-id="' + questionId + '">' +
                    '<i class="far fa-image"></i> ' + app.localize('AttachMedia') + '</button>');
                $footer.append('<button type="button" class="btn-question-action btn-create-action" data-question-id="' + questionId + '">' +
                    '<i class="fas fa-plus"></i> ' + app.localize('CreateAction') + '</button>');
                $card.append($footer);
            }

            // Note panel (hidden by default)
            var $notePanel = $('<div class="note-panel" data-question-id="' + questionId + '" style="display:none;"></div>');
            $notePanel.append('<textarea class="note-input" placeholder="' + app.localize('EnterNoteHere') + '"></textarea>');
            $notePanel.append('<div class="note-actions"><button type="button" class="btn btn-sm btn-primary btn-save-note">' +
                '<i class="fas fa-check"></i> ' + app.localize('Save') + '</button></div>');
            $card.append($notePanel);

            // Media panel (hidden by default)
            var $mediaPanel = $('<div class="media-panel" data-question-id="' + questionId + '" style="display:none;"></div>');
            $mediaPanel.append('<div class="media-preview-list"></div>');
            $mediaPanel.append('<div class="media-upload-area">' +
                '<input type="file" class="media-file-input" multiple accept="image/*,video/*,.pdf,.doc,.docx" style="display:none;">' +
                '<button type="button" class="btn btn-outline-primary btn-sm btn-upload-media">' +
                '<i class="fas fa-cloud-upload-alt"></i> ' + app.localize('UploadFiles') + '</button>' +
                '<button type="button" class="btn btn-outline-info btn-sm btn-take-photo">' +
                '<i class="fas fa-camera"></i> ' + app.localize('TakePhoto') + '</button>' +
                '</div>');
            $card.append($mediaPanel);

            // Action/Finding panel (hidden by default)
            var $actionPanel = $('<div class="action-panel" data-question-id="' + questionId + '" style="display:none;"></div>');
            $actionPanel.append(renderActionPanel(questionId));
            $card.append($actionPanel);

            return $card;
        }

        // Render response input based on type
        function renderResponseInput(question) {
            var type = question.responseType || 'yesnona';
            var options = question.options || [];
            var settings = question.settings || {};
            var questionId = question.id;
            var html = '';

            switch (type) {
                case 'yesno':
                case 'yesnona':
                case 'safeunsafe':
                case 'passfail':
                case 'compliant':
                case 'multiplechoice':
                    html = renderMultipleChoiceInput(questionId, type, options);
                    break;

                case 'text':
                    html = '<textarea class="response-text" data-question-id="' + questionId + '" placeholder="' + app.localize('EnterYourAnswer') + '"></textarea>';
                    break;

                case 'number':
                    html = '<div class="response-number">' +
                        '<input type="number" data-question-id="' + questionId + '" placeholder="' + app.localize('EnterNumber') + '"' +
                        (settings.min !== null ? ' min="' + settings.min + '"' : '') +
                        (settings.max !== null ? ' max="' + settings.max + '"' : '') + '>' +
                        (settings.unit ? '<span class="unit">' + escapeHtml(settings.unit) + '</span>' : '') +
                        '</div>';
                    break;

                case 'slider':
                    var min = settings.min || 0;
                    var max = settings.max || 100;
                    var step = settings.step || 1;
                    var unit = settings.unit || '%';
                    html = '<div class="response-slider">' +
                        '<input type="range" data-question-id="' + questionId + '" min="' + min + '" max="' + max + '" step="' + step + '" value="' + min + '">' +
                        '<div class="slider-values">' +
                        '<span>' + min + ' ' + escapeHtml(unit) + '</span>' +
                        '<span class="slider-current">' + min + ' ' + escapeHtml(unit) + '</span>' +
                        '<span>' + max + ' ' + escapeHtml(unit) + '</span>' +
                        '</div></div>';
                    break;

                case 'date':
                    html = '<div class="response-date"><input type="date" data-question-id="' + questionId + '"></div>';
                    break;

                case 'datetime':
                    html = '<div class="response-datetime"><input type="datetime-local" data-question-id="' + questionId + '"></div>';
                    break;

                case 'time':
                    html = '<div class="response-time"><input type="time" data-question-id="' + questionId + '"></div>';
                    break;

                case 'photo':
                    html = '<div class="response-photo" data-question-id="' + questionId + '">' +
                        '<div class="photo-upload-btn" onclick="$(this).siblings(\'.photo-file-input\').click();">' +
                        '<i class="fas fa-camera"></i><span>' + app.localize('AddPhoto') + '</span></div>' +
                        '<input type="file" class="photo-file-input" accept="image/*" capture="environment" style="display:none;">' +
                        '</div>';
                    break;

                case 'signature':
                    html = '<div class="response-signature" data-question-id="' + questionId + '">' +
                        '<div class="signature-container">' +
                        '<canvas class="signature-canvas" width="400" height="200"></canvas>' +
                        '<div class="signature-actions">' +
                        '<button type="button" class="btn btn-sm btn-outline-secondary btn-clear-signature"><i class="fas fa-eraser"></i> ' + app.localize('Clear') + '</button>' +
                        '</div>' +
                        '</div>' +
                        '</div>';
                    break;

                case 'annotation':
                    html = '<div class="response-annotation" data-question-id="' + questionId + '">' +
                        '<div class="annotation-upload-area">' +
                        '<div class="annotation-upload-btn">' +
                        '<i class="fas fa-image"></i><span>' + app.localize('SelectImageToAnnotate') + '</span>' +
                        '</div>' +
                        '<input type="file" class="annotation-file-input" accept="image/*" style="display:none;">' +
                        '</div>' +
                        '<div class="annotation-editor" style="display:none;">' +
                        '<div class="annotation-toolbar">' +
                        '<button type="button" class="btn btn-sm btn-tool active" data-tool="select" title="Select"><i class="fas fa-mouse-pointer"></i></button>' +
                        '<button type="button" class="btn btn-sm btn-tool" data-tool="pencil" title="Draw"><i class="fas fa-pencil-alt"></i></button>' +
                        '<button type="button" class="btn btn-sm btn-tool" data-tool="circle" title="Circle"><i class="far fa-circle"></i></button>' +
                        '<button type="button" class="btn btn-sm btn-tool" data-tool="rect" title="Rectangle"><i class="far fa-square"></i></button>' +
                        '<button type="button" class="btn btn-sm btn-tool" data-tool="arrow" title="Arrow"><i class="fas fa-long-arrow-alt-right"></i></button>' +
                        '<button type="button" class="btn btn-sm btn-tool" data-tool="text" title="Text"><i class="fas fa-font"></i></button>' +
                        '<span class="toolbar-separator"></span>' +
                        '<input type="color" class="annotation-color" value="#ff0000" title="Color">' +
                        '<button type="button" class="btn btn-sm btn-outline-secondary btn-undo-annotation" title="Undo"><i class="fas fa-undo"></i></button>' +
                        '<button type="button" class="btn btn-sm btn-outline-danger btn-clear-annotation" title="Clear All"><i class="fas fa-trash"></i></button>' +
                        '</div>' +
                        '<canvas class="annotation-canvas"></canvas>' +
                        '</div>' +
                        '</div>';
                    break;

                case 'location':
                    html = '<div class="response-location" data-question-id="' + questionId + '">' +
                        '<button type="button" class="btn btn-primary btn-get-location">' +
                        '<i class="fas fa-map-marker-alt"></i> ' + app.localize('GetCurrentLocation') + '</button>' +
                        '<div class="location-info" style="display:none;">' +
                        '<div class="location-coords">' +
                        '<span class="location-lat"></span>, <span class="location-lng"></span>' +
                        '</div>' +
                        '<div class="location-address"></div>' +
                        '</div>' +
                        '<div class="location-map" style="display:none;"></div>' +
                        '<input type="hidden" class="location-data" data-question-id="' + questionId + '">' +
                        '</div>';
                    break;

                case 'checkbox':
                    html = '<div class="response-checkbox" data-question-id="' + questionId + '">' +
                        '<label class="checkbox-container">' +
                        '<input type="checkbox" class="checkbox-input">' +
                        '<span class="checkbox-checkmark"></span>' +
                        '<span class="checkbox-label">' + app.localize('Yes') + '</span>' +
                        '</label>' +
                        '</div>';
                    break;

                case 'media':
                    html = '<div class="response-media" data-question-id="' + questionId + '">' +
                        '<div class="media-preview-grid"></div>' +
                        '<div class="media-upload-buttons">' +
                        '<button type="button" class="btn btn-outline-primary btn-sm btn-add-media">' +
                        '<i class="fas fa-plus"></i> ' + app.localize('AddMedia') + '</button>' +
                        '<button type="button" class="btn btn-outline-info btn-sm btn-take-photo-media">' +
                        '<i class="fas fa-camera"></i> ' + app.localize('TakePhoto') + '</button>' +
                        '</div>' +
                        '<input type="file" class="media-file-input" multiple accept="image/*,video/*" style="display:none;">' +
                        '</div>';
                    break;

                case 'instruction':
                    var instructionText = settings.instructionText || '';
                    html = '<div class="response-instruction"><i class="fas fa-info-circle mr-2"></i>' + escapeHtml(instructionText) + '</div>';
                    break;

                // Title page fields
                case 'site':
                case 'person':
                case 'inspectionlocation':
                case 'asset':
                case 'company':
                    html = '<select class="title-field-input form-control" data-question-id="' + questionId + '">' +
                        '<option value="">' + app.localize('Select') + '...</option>' +
                        '</select>';
                    break;

                case 'inspectiondate':
                    html = '<div class="response-date"><input type="date" class="title-field-input" data-question-id="' + questionId + '"></div>';
                    break;

                default:
                    html = '<textarea class="response-text" data-question-id="' + questionId + '" placeholder="' + app.localize('EnterYourAnswer') + '"></textarea>';
            }

            return html;
        }

        // Render multiple choice input
        function renderMultipleChoiceInput(questionId, type, customOptions) {
            var options = [];

            // Get preset options or use custom
            if (customOptions && customOptions.length > 0) {
                options = customOptions;
            } else {
                // Default presets
                switch (type) {
                    case 'yesno':
                        options = [
                            { text: app.localize('Yes'), color: '#28a745', score: 1, flagged: false },
                            { text: app.localize('No'), color: '#dc3545', score: 0, flagged: true }
                        ];
                        break;
                    case 'yesnona':
                        options = [
                            { text: app.localize('Yes'), color: '#28a745', score: 1, flagged: false },
                            { text: app.localize('No'), color: '#dc3545', score: 0, flagged: true },
                            { text: app.localize('NA'), color: '#6c757d', score: null, flagged: false }
                        ];
                        break;
                    case 'safeunsafe':
                        options = [
                            { text: app.localize('Safe'), color: '#28a745', score: 1, flagged: false },
                            { text: app.localize('Unsafe'), color: '#dc3545', score: 0, flagged: true },
                            { text: app.localize('NA'), color: '#6c757d', score: null, flagged: false }
                        ];
                        break;
                    case 'passfail':
                        options = [
                            { text: app.localize('Pass'), color: '#28a745', score: 1, flagged: false },
                            { text: app.localize('Fail'), color: '#dc3545', score: 0, flagged: true },
                            { text: app.localize('NA'), color: '#6c757d', score: null, flagged: false }
                        ];
                        break;
                    case 'compliant':
                        options = [
                            { text: app.localize('Compliant'), color: '#28a745', score: 1, flagged: false },
                            { text: app.localize('NonCompliant'), color: '#dc3545', score: 0, flagged: true },
                            { text: app.localize('NA'), color: '#6c757d', score: null, flagged: false }
                        ];
                        break;
                    default:
                        options = [
                            { text: app.localize('Option') + ' 1', color: '#28a745', score: 1, flagged: false },
                            { text: app.localize('Option') + ' 2', color: '#dc3545', score: 0, flagged: false }
                        ];
                }
            }

            var html = '<div class="response-options" data-question-id="' + questionId + '">';
            options.forEach(function (opt, idx) {
                var color = opt.color || '#6c757d';
                var flagged = opt.flagged ? ' data-flagged="true"' : '';
                var score = opt.score !== null && opt.score !== undefined ? ' data-score="' + opt.score + '"' : '';
                html += '<button type="button" class="response-option" style="border-color: ' + color + '; color: ' + color + ';" data-value="' + idx + '"' + flagged + score + '>' +
                    escapeHtml(opt.text) + '</button>';
            });
            html += '</div>';

            return html;
        }

        // Render action panel
        function renderActionPanel(questionId) {
            var html = '<div class="action-panel-header">' +
                '<span class="action-panel-title"><i class="fas fa-bolt mr-2"></i>' + app.localize('QuestionActions') + '</span>' +
                '<button type="button" class="action-panel-close">&times;</button>' +
                '</div>';

            html += '<div class="action-buttons">' +
                '<button type="button" class="action-btn internal-btn" data-action="internal" data-question-id="' + questionId + '">' +
                '<i class="fas fa-user-tie"></i><span>' + app.localize('SendToInternal') + '</span></button>' +
                '<button type="button" class="action-btn external-btn" data-action="external" data-question-id="' + questionId + '">' +
                '<i class="fas fa-building"></i><span>' + app.localize('SendToExternal') + '</span></button>' +
                '</div>';

            html += '<div class="communication-container" style="display: none;">' +
                '<h6 class="mb-3"><i class="fas fa-comments mr-2"></i>' + app.localize('Communications') + '</h6>' +
                '<div class="communication-thread" data-question-id="' + questionId + '"></div>' +
                '<div class="comm-reply-form">' +
                '<textarea class="comm-reply-input" placeholder="' + app.localize('TypeYourMessage') + '" rows="2"></textarea>' +
                '<button type="button" class="btn btn-primary comm-reply-btn"><i class="fas fa-paper-plane"></i></button>' +
                '</div>' +
                '</div>';

            return html;
        }

        // Bind events
        function bindEvents() {
            // Page navigation
            $(document).on('click', '.page-nav-btn', function () {
                var pageIndex = parseInt($(this).data('page-index'));
                showPage(pageIndex);
            });

            // Multiple choice selection
            $(document).on('click', '.response-option', function () {
                var $this = $(this);
                var $container = $this.closest('.response-options');
                var questionId = $container.data('question-id');

                $container.find('.response-option').removeClass('selected').each(function () {
                    var color = $(this).css('border-color');
                    $(this).css('background-color', 'white');
                    $(this).css('color', color);
                });

                $this.addClass('selected');
                var color = $this.css('border-color');
                $this.css('background-color', color);
                $this.css('color', 'white');

                // Store response
                var value = $this.data('value');
                var isFlagged = $this.data('flagged') === true;
                responses[questionId] = { value: value, flagged: isFlagged };

                // Mark card as answered or flagged
                var $card = $this.closest('.question-card');
                $card.removeClass('answered flagged');
                if (isFlagged) {
                    $card.addClass('flagged');
                } else {
                    $card.addClass('answered');
                }

                updateProgress();
                saveResponse(questionId);
            });

            // Text/number/date input changes
            $(document).on('change', '.response-text, .response-number input, .response-date input, .response-datetime input, .response-time input, .title-field-input', function () {
                var $this = $(this);
                var questionId = $this.data('question-id');
                responses[questionId] = { value: $this.val() };

                var $card = $this.closest('.question-card');
                if ($this.val()) {
                    $card.addClass('answered');
                } else {
                    $card.removeClass('answered');
                }

                updateProgress();
                saveResponse(questionId);
            });

            // Slider change
            $(document).on('input', '.response-slider input[type="range"]', function () {
                var $this = $(this);
                var val = $this.val();
                var questionId = $this.data('question-id');
                var unit = $this.closest('.response-slider').find('.slider-values span:last').text().replace(/[\d.]+\s*/, '');

                $this.siblings('.slider-values').find('.slider-current').text(val + ' ' + unit);
                responses[questionId] = { value: val };
            });

            $(document).on('change', '.response-slider input[type="range"]', function () {
                var questionId = $(this).data('question-id');
                var $card = $(this).closest('.question-card');
                $card.addClass('answered');
                updateProgress();
                saveResponse(questionId);
            });

            // ========== ADD NOTE BUTTON ==========
            $(document).on('click', '.btn-add-note', function (e) {
                e.stopPropagation();
                var $card = $(this).closest('.question-card');
                var questionId = $(this).data('question-id');
                var $notePanel = $card.find('.note-panel');

                // Close other panels
                $card.find('.media-panel, .action-panel').slideUp(200);

                // Toggle note panel
                $notePanel.slideToggle(200);

                // Mark button as active
                $(this).toggleClass('active');
                if ($notePanel.is(':visible')) {
                    $notePanel.find('.note-input').focus();
                }
            });

            // Save note
            $(document).on('click', '.btn-save-note', function () {
                var $card = $(this).closest('.question-card');
                var questionId = $card.data('question-id');
                var noteText = $card.find('.note-input').val().trim();

                if (noteText) {
                    // Save note to responses
                    if (!responses[questionId]) responses[questionId] = {};
                    responses[questionId].note = noteText;

                    // Mark button as having content
                    $card.find('.btn-add-note').addClass('has-content');
                    abp.notify.success(app.localize('NoteSaved'));
                    saveResponse(questionId);
                }

                $card.find('.note-panel').slideUp(200);
            });

            // ========== ATTACH MEDIA BUTTON ==========
            $(document).on('click', '.btn-attach-media', function (e) {
                e.stopPropagation();
                var $card = $(this).closest('.question-card');
                var $mediaPanel = $card.find('.media-panel');

                // Close other panels
                $card.find('.note-panel, .action-panel').slideUp(200);

                // Toggle media panel
                $mediaPanel.slideToggle(200);
                $(this).toggleClass('active');
            });

            // Upload media button click
            $(document).on('click', '.btn-upload-media', function () {
                $(this).closest('.media-panel').find('.media-file-input').click();
            });

            // Take photo button
            $(document).on('click', '.btn-take-photo', function () {
                var $mediaPanel = $(this).closest('.media-panel');
                var $fileInput = $mediaPanel.find('.media-file-input');
                // Set capture attribute for camera
                $fileInput.attr('capture', 'environment');
                $fileInput.click();
            });

            // Media file selected
            $(document).on('change', '.media-file-input', function () {
                var $this = $(this);
                var $mediaPanel = $this.closest('.media-panel');
                var $card = $mediaPanel.closest('.question-card');
                var questionId = $card.data('question-id');
                var $previewList = $mediaPanel.find('.media-preview-list');
                var files = this.files;

                if (files.length > 0) {
                    Array.from(files).forEach(function (file) {
                        var reader = new FileReader();
                        reader.onload = function (e) {
                            var isImage = file.type.startsWith('image/');
                            var preview = isImage
                                ? '<img src="' + e.target.result + '" class="media-thumbnail">'
                                : '<div class="media-file-icon"><i class="fas fa-file"></i><span>' + file.name + '</span></div>';

                            var $item = $('<div class="media-preview-item" data-filename="' + file.name + '">' +
                                preview +
                                '<button type="button" class="media-remove-btn"><i class="fas fa-times"></i></button>' +
                                '</div>');
                            $previewList.append($item);

                            // Store file data (will be uploaded to Azure Blob on save)
                            if (!responses[questionId]) responses[questionId] = {};
                            if (!responses[questionId].media) responses[questionId].media = [];
                            responses[questionId].media.push({
                                name: file.name,
                                type: file.type,
                                data: e.target.result // Base64 data - will upload to Azure Blob
                            });

                            // Mark button as having content
                            $card.find('.btn-attach-media').addClass('has-content');
                        };
                        reader.readAsDataURL(file);
                    });
                }

                // Reset input and remove capture attribute
                $this.val('');
                $this.removeAttr('capture');
            });

            // Remove media item
            $(document).on('click', '.media-remove-btn', function () {
                var $item = $(this).closest('.media-preview-item');
                var $card = $item.closest('.question-card');
                var questionId = $card.data('question-id');
                var filename = $item.data('filename');

                // Remove from responses
                if (responses[questionId] && responses[questionId].media) {
                    responses[questionId].media = responses[questionId].media.filter(function (m) {
                        return m.name !== filename;
                    });

                    // Update button state
                    if (responses[questionId].media.length === 0) {
                        $card.find('.btn-attach-media').removeClass('has-content');
                    }
                }

                $item.remove();
            });

            // ========== CREATE ACTION BUTTON (Finding/Corrective Action) ==========
            $(document).on('click', '.btn-create-action', function (e) {
                e.stopPropagation();
                var $card = $(this).closest('.question-card');
                var questionId = $(this).data('question-id');
                var $actionPanel = $card.find('.action-panel');

                // Close other panels
                $card.find('.note-panel, .media-panel').slideUp(200);

                // Toggle action panel
                $actionPanel.slideToggle(200);
                $(this).toggleClass('active');
            });

            // Close action panel
            $(document).on('click', '.action-panel-close', function () {
                $(this).closest('.action-panel').slideUp(200);
                $(this).closest('.question-card').find('.btn-create-action').removeClass('active');
            });

            // Send to Internal/External buttons in action panel
            $(document).on('click', '.action-btn[data-action]', function () {
                var action = $(this).data('action');
                var questionId = $(this).data('question-id');

                if (action === 'internal') {
                    openSendToInternalModal(questionId);
                } else if (action === 'external') {
                    openSendToExternalModal(questionId);
                }
            });

            // Send reply in communication thread
            $(document).on('click', '.comm-reply-btn', function () {
                var $form = $(this).closest('.comm-reply-form');
                var $input = $form.find('.comm-reply-input');
                var message = $input.val().trim();
                var questionId = $form.closest('.action-panel').data('question-id');

                if (message) {
                    sendCommunication(questionId, message);
                    $input.val('');
                }
            });

            // Photo upload
            $(document).on('change', '.photo-file-input', function () {
                var $this = $(this);
                var $container = $this.closest('.response-photo');
                var questionId = $container.data('question-id');
                var file = this.files[0];

                if (file) {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        var $preview = $('<div class="photo-preview-container">' +
                            '<img src="' + e.target.result + '" class="photo-preview">' +
                            '<button type="button" class="photo-remove-btn"><i class="fas fa-times"></i></button>' +
                            '</div>');
                        $container.find('.photo-upload-btn').before($preview);

                        responses[questionId] = { value: e.target.result, fileName: file.name };
                        $this.closest('.question-card').addClass('answered');
                        updateProgress();
                    };
                    reader.readAsDataURL(file);
                }
            });

            // Remove photo
            $(document).on('click', '.photo-remove-btn', function () {
                var $container = $(this).closest('.response-photo');
                var questionId = $container.data('question-id');
                $(this).closest('.photo-preview-container').remove();
                delete responses[questionId];
                $container.closest('.question-card').removeClass('answered');
                updateProgress();
            });

            // Previous/Next page buttons
            $(document).on('click', '#btnPrevPage', function () {
                if (currentPageIndex > 0) {
                    showPage(currentPageIndex - 1);
                }
            });

            $(document).on('click', '#btnNextPage', function () {
                if (currentPageIndex < checklistData.titles.length - 1) {
                    showPage(currentPageIndex + 1);
                }
            });

            // Complete button
            $(document).on('click', '#btnComplete', function () {
                completeInspection();
            });

            // Repeat section button
            $(document).on('click', '.repeat-section-btn', function () {
                var $section = $(this).closest('.checklist-section-view');
                duplicateSection($section);
            });
        }

        // Show specific page
        function showPage(pageIndex) {
            currentPageIndex = pageIndex;

            // Update navigation
            $('.page-nav-btn').removeClass('active');
            $('.page-nav-btn[data-page-index="' + pageIndex + '"]').addClass('active');

            // Update content
            $('.checklist-page-view').removeClass('active');
            $('.checklist-page-view[data-page-index="' + pageIndex + '"]').addClass('active');

            // Update footer navigation buttons
            $('#btnPrevPage').prop('disabled', pageIndex === 0);
            $('#btnNextPage').prop('disabled', pageIndex >= checklistData.titles.length - 1);

            // Scroll to top
            window.scrollTo(0, 0);
        }

        // Update progress
        function updateProgress() {
            var totalQuestions = 0;
            var answeredQuestions = 0;

            $('.question-card').each(function () {
                var questionId = $(this).data('question-id');
                totalQuestions++;
                if (responses[questionId]) {
                    answeredQuestions++;
                }
            });

            var percentage = totalQuestions > 0 ? Math.round((answeredQuestions / totalQuestions) * 100) : 0;
            $('#progressBar').css('width', percentage + '%');
            $('#progressText').text(answeredQuestions + ' / ' + totalQuestions + ' (' + percentage + '%)');
        }

        // Save individual response (auto-save)
        function saveResponse(questionId) {
            // Debounce save
            clearTimeout(window.saveTimeout);
            window.saveTimeout = setTimeout(function () {
                saveAllResponses();
            }, 1000);
        }

        // Save all responses
        function saveAllResponses() {
            // Helper to update question with response
            function updateQuestion(question) {
                if (responses[question.id]) {
                    question.answer = responses[question.id].value;
                    question.isFlagged = responses[question.id].flagged;
                    question.note = responses[question.id].note;
                    question.media = responses[question.id].media;
                    question.responseType = responses[question.id].type || question.responseType;
                }
            }

            // Update checklistData with responses
            if (checklistData.titles) {
                checklistData.titles.forEach(function (page) {
                    // Handle new mixed items structure
                    if (page.items && page.items.length > 0) {
                        page.items.forEach(function (item) {
                            if (item.type === 'section' || item.subtitle !== undefined) {
                                // It's a section
                                if (item.questions) {
                                    item.questions.forEach(updateQuestion);
                                }
                            } else {
                                // It's a standalone question
                                updateQuestion(item);
                            }
                        });
                    }
                    // Handle old subtitles structure
                    if (page.subtitles) {
                        page.subtitles.forEach(function (section) {
                            if (section.questions) {
                                section.questions.forEach(updateQuestion);
                            }
                        });
                    }
                });
            }

            // Save to server
            _inspectionsService.updateChecklistResponses({
                inspectionId: inspectionId,
                jsonData: JSON.stringify(checklistData)
            }).done(function () {
                // Silent save
            }).fail(function (error) {
                console.error('Error saving responses:', error);
            });
        }

        // Open Send to Internal modal
        function openSendToInternalModal(questionId) {
            // Use existing modal or create simple prompt
            abp.message.info(app.localize('SendToInternalFeatureComingSoon'), app.localize('SendToInternal'));
            // TODO: Implement full modal with user selection
        }

        // Open Send to External modal
        function openSendToExternalModal(questionId) {
            // Redirect to existing SendToExternal modal
            var ncId = questionId; // Use question ID as NC ID for now
            window.location.href = abp.appPath + 'App/Inspections/SendToExternalModal?inspectionId=' + inspectionId + '&ncId=' + ncId;
        }

        // Load communications for a question
        function loadCommunications(questionId) {
            var $thread = $('.communication-thread[data-question-id="' + questionId + '"]');
            $thread.html('<div class="text-center py-3"><i class="fas fa-spinner fa-spin"></i> ' + app.localize('Loading') + '...</div>');

            _inspectionsService.getCommunications({
                inspectionId: inspectionId,
                questionId: questionId
            }).done(function (result) {
                renderCommunications($thread, result.items || []);
            }).fail(function () {
                $thread.html('<div class="text-center text-muted py-3">' + app.localize('NoCommunicationsYet') + '</div>');
            });
        }

        // Render communications
        function renderCommunications($thread, communications) {
            if (communications.length === 0) {
                $thread.html('<div class="text-center text-muted py-3">' + app.localize('NoCommunicationsYet') + '</div>');
                return;
            }

            var html = '';
            communications.forEach(function (comm) {
                var messageClass = comm.isExternal ? 'external' : (comm.userId === abp.session.userId ? 'sent' : 'received');
                var badge = comm.isExternal ? '<span class="badge badge-success">' + app.localize('External') + '</span>' : '';

                html += '<div class="comm-message ' + messageClass + '">' +
                    '<div class="comm-header">' +
                    '<span class="comm-sender">' + escapeHtml(comm.userName) + ' ' + badge + '</span>' +
                    '<span class="comm-time">' + moment(comm.timestamp).format('DD MMM YYYY HH:mm') + '</span>' +
                    '</div>' +
                    '<div class="comm-body">' + escapeHtml(comm.message) + '</div>' +
                    '</div>';
            });

            $thread.html(html);
            $thread.scrollTop($thread[0].scrollHeight);
        }

        // Send communication
        function sendCommunication(questionId, message) {
            _inspectionsService.addCommunication({
                inspectionId: inspectionId,
                questionId: questionId,
                message: message
            }).done(function () {
                loadCommunications(questionId);
                abp.notify.success(app.localize('MessageSent'));
            }).fail(function (error) {
                console.error('Error sending message:', error);
                abp.message.error(app.localize('ErrorSendingMessage'));
            });
        }

        // Complete inspection
        function completeInspection() {
            // Check required questions
            var missingRequired = [];
            $('.question-card.required').each(function () {
                var questionId = $(this).data('question-id');
                if (!responses[questionId]) {
                    var questionText = $(this).find('.question-text').text().trim();
                    missingRequired.push(questionText);
                }
            });

            if (missingRequired.length > 0) {
                abp.message.warn(
                    app.localize('PleaseAnswerRequiredQuestions') + ':<br><br>' + missingRequired.slice(0, 5).join('<br>') +
                    (missingRequired.length > 5 ? '<br>... ' + app.localize('AndMore', missingRequired.length - 5) : ''),
                    app.localize('RequiredQuestionsNotAnswered')
                );
                return;
            }

            abp.message.confirm(
                app.localize('CompleteInspectionConfirmation'),
                app.localize('AreYouSure'),
                function (confirmed) {
                    if (confirmed) {
                        saveAllResponses();
                        _inspectionsService.completeInspection({
                            inspectionId: inspectionId
                        }).done(function () {
                            abp.notify.success(app.localize('InspectionCompletedSuccessfully'));
                            window.location.href = abp.appPath + 'App/Inspections';
                        }).fail(function (error) {
                            console.error('Error completing inspection:', error);
                            abp.message.error(app.localize('ErrorCompletingInspection'));
                        });
                    }
                }
            );
        }

        // Duplicate section for repeat
        function duplicateSection($section) {
            var $clone = $section.clone();

            // Update question IDs to make them unique
            $clone.find('.question-card').each(function () {
                var oldId = $(this).data('question-id');
                var newId = oldId + '_' + Date.now() + '_' + Math.random().toString(36).substr(2, 9);
                $(this).attr('data-question-id', newId);
                $(this).find('[data-question-id="' + oldId + '"]').attr('data-question-id', newId);
            });

            // Reset responses in clone
            $clone.find('.question-card').removeClass('answered flagged');
            $clone.find('.response-option').removeClass('selected').each(function () {
                var color = $(this).css('border-color');
                $(this).css('background-color', 'white');
                $(this).css('color', color);
            });
            $clone.find('input, textarea, select').val('');

            // Insert after current section
            $section.after($clone);

            // Scroll to new section
            $clone[0].scrollIntoView({ behavior: 'smooth', block: 'start' });

            updateProgress();
        }

        // Escape HTML
        function escapeHtml(text) {
            if (!text) return '';
            var div = document.createElement('div');
            div.textContent = text;
            return div.innerHTML;
        }

        // ========== SIGNATURE PAD INITIALIZATION ==========
        function initSignaturePads() {
            $('.response-signature').each(function () {
                var $container = $(this);
                var canvas = $container.find('.signature-canvas')[0];
                if (canvas && !canvas.signaturePad) {
                    canvas.signaturePad = new SignaturePad(canvas, {
                        backgroundColor: 'rgb(255, 255, 255)',
                        penColor: 'rgb(0, 0, 0)'
                    });

                    // Resize canvas to fit container
                    var ratio = Math.max(window.devicePixelRatio || 1, 1);
                    canvas.width = canvas.offsetWidth * ratio;
                    canvas.height = canvas.offsetHeight * ratio;
                    canvas.getContext("2d").scale(ratio, ratio);
                    canvas.signaturePad.clear();
                }
            });
        }

        // ========== LOCATION MAP INITIALIZATION ==========
        function initLocationMap($container, lat, lng) {
            var $mapDiv = $container.find('.location-map');
            if ($mapDiv.length && !$mapDiv.data('map-initialized')) {
                $mapDiv.css({ height: '200px', marginTop: '10px' }).show();

                var map = L.map($mapDiv[0]).setView([lat, lng], 15);
                L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                    attribution: '&copy; OpenStreetMap contributors'
                }).addTo(map);

                var marker = L.marker([lat, lng]).addTo(map);
                marker.bindPopup(app.localize('YourLocation')).openPopup();

                $mapDiv.data('map-initialized', true);
                $mapDiv.data('map', map);
                $mapDiv.data('marker', marker);

                // Force map to recalculate size after DOM updates
                setTimeout(function () {
                    map.invalidateSize();
                }, 100);
            }
        }

        // ========== ANNOTATION CANVAS INITIALIZATION ==========
        function initAnnotationCanvas($container, imageUrl) {
            var $editor = $container.find('.annotation-editor');
            var canvas = $container.find('.annotation-canvas')[0];

            if (!canvas || canvas.fabricCanvas) return;

            $editor.show();
            $container.find('.annotation-upload-area').hide();

            // Create Fabric canvas
            var fabricCanvas = new fabric.Canvas(canvas, {
                isDrawingMode: false,
                selection: true
            });
            canvas.fabricCanvas = fabricCanvas;
            $container.data('fabricCanvas', fabricCanvas);
            $container.data('undoStack', []);

            // Load background image
            fabric.Image.fromURL(imageUrl, function (img) {
                // Scale image to fit canvas
                var canvasWidth = $container.width() - 20;
                var scale = canvasWidth / img.width;
                var canvasHeight = img.height * scale;

                fabricCanvas.setDimensions({
                    width: canvasWidth,
                    height: canvasHeight
                });

                fabricCanvas.setBackgroundImage(img, fabricCanvas.renderAll.bind(fabricCanvas), {
                    scaleX: scale,
                    scaleY: scale
                });
            });

            // Set default drawing settings
            fabricCanvas.freeDrawingBrush.color = '#ff0000';
            fabricCanvas.freeDrawingBrush.width = 3;
        }

        // Bind additional events for new response types
        function bindAdvancedResponseEvents() {
            // ========== SIGNATURE EVENTS ==========
            $(document).on('click', '.btn-clear-signature', function () {
                var $container = $(this).closest('.response-signature');
                var canvas = $container.find('.signature-canvas')[0];
                if (canvas && canvas.signaturePad) {
                    canvas.signaturePad.clear();
                    var questionId = $container.data('question-id');
                    delete responses[questionId];
                    $container.closest('.question-card').removeClass('answered');
                    updateProgress();
                }
            });

            // Save signature on end
            $(document).on('mouseup touchend', '.signature-canvas', function () {
                var $container = $(this).closest('.response-signature');
                var canvas = this;
                if (canvas.signaturePad && !canvas.signaturePad.isEmpty()) {
                    var questionId = $container.data('question-id');
                    responses[questionId] = {
                        value: canvas.signaturePad.toDataURL(),
                        type: 'signature'
                    };
                    $container.closest('.question-card').addClass('answered');
                    updateProgress();
                    saveResponse(questionId);
                }
            });

            // ========== LOCATION EVENTS ==========
            $(document).on('click', '.btn-get-location', function () {
                var $btn = $(this);
                var $container = $btn.closest('.response-location');
                var questionId = $container.data('question-id');

                if (!navigator.geolocation) {
                    abp.message.error(app.localize('GeolocationNotSupported'));
                    return;
                }

                $btn.prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i> ' + app.localize('GettingLocation') + '...');

                navigator.geolocation.getCurrentPosition(
                    function (position) {
                        var lat = position.coords.latitude;
                        var lng = position.coords.longitude;

                        // Update display
                        $container.find('.location-lat').text(lat.toFixed(6));
                        $container.find('.location-lng').text(lng.toFixed(6));
                        $container.find('.location-info').show();

                        // Store response
                        responses[questionId] = {
                            value: { lat: lat, lng: lng },
                            type: 'location'
                        };

                        // Reverse geocoding to get address
                        reverseGeocode(lat, lng, function (address) {
                            $container.find('.location-address').text(address);
                            responses[questionId].address = address;
                            saveResponse(questionId);
                        });

                        // Initialize map
                        initLocationMap($container, lat, lng);

                        $container.closest('.question-card').addClass('answered');
                        updateProgress();

                        $btn.prop('disabled', false).html('<i class="fas fa-map-marker-alt"></i> ' + app.localize('UpdateLocation'));
                    },
                    function (error) {
                        var errorMsg = app.localize('LocationError');
                        switch (error.code) {
                            case error.PERMISSION_DENIED:
                                errorMsg = app.localize('LocationPermissionDenied');
                                break;
                            case error.POSITION_UNAVAILABLE:
                                errorMsg = app.localize('LocationUnavailable');
                                break;
                            case error.TIMEOUT:
                                errorMsg = app.localize('LocationTimeout');
                                break;
                        }
                        abp.message.error(errorMsg);
                        $btn.prop('disabled', false).html('<i class="fas fa-map-marker-alt"></i> ' + app.localize('GetCurrentLocation'));
                    },
                    {
                        enableHighAccuracy: true,
                        timeout: 10000,
                        maximumAge: 0
                    }
                );
            });

            // ========== ANNOTATION EVENTS ==========
            // Upload image for annotation
            $(document).on('click', '.annotation-upload-btn', function () {
                $(this).closest('.annotation-upload-area').find('.annotation-file-input').click();
            });

            $(document).on('change', '.annotation-file-input', function () {
                var file = this.files[0];
                if (!file) return;

                var $container = $(this).closest('.response-annotation');
                var reader = new FileReader();

                reader.onload = function (e) {
                    initAnnotationCanvas($container, e.target.result);
                };
                reader.readAsDataURL(file);
            });

            // Annotation tool selection
            $(document).on('click', '.annotation-toolbar .btn-tool', function () {
                var $btn = $(this);
                var $container = $btn.closest('.response-annotation');
                var tool = $btn.data('tool');
                var fabricCanvas = $container.data('fabricCanvas');

                if (!fabricCanvas) return;

                $btn.siblings('.btn-tool').removeClass('active');
                $btn.addClass('active');

                // Save current state for undo
                var undoStack = $container.data('undoStack') || [];
                undoStack.push(fabricCanvas.toJSON());
                $container.data('undoStack', undoStack);

                switch (tool) {
                    case 'select':
                        fabricCanvas.isDrawingMode = false;
                        fabricCanvas.selection = true;
                        break;
                    case 'pencil':
                        fabricCanvas.isDrawingMode = true;
                        fabricCanvas.selection = false;
                        break;
                    case 'circle':
                    case 'rect':
                    case 'arrow':
                    case 'text':
                        fabricCanvas.isDrawingMode = false;
                        fabricCanvas.selection = false;
                        addShapeToCanvas(fabricCanvas, tool, $container);
                        break;
                }
            });

            // Annotation color change
            $(document).on('change', '.annotation-color', function () {
                var color = $(this).val();
                var $container = $(this).closest('.response-annotation');
                var fabricCanvas = $container.data('fabricCanvas');

                if (fabricCanvas) {
                    fabricCanvas.freeDrawingBrush.color = color;
                    // Update selected object color
                    var activeObj = fabricCanvas.getActiveObject();
                    if (activeObj) {
                        activeObj.set('stroke', color);
                        if (activeObj.type === 'i-text') {
                            activeObj.set('fill', color);
                        }
                        fabricCanvas.renderAll();
                    }
                }
            });

            // Annotation undo
            $(document).on('click', '.btn-undo-annotation', function () {
                var $container = $(this).closest('.response-annotation');
                var fabricCanvas = $container.data('fabricCanvas');
                var undoStack = $container.data('undoStack') || [];

                if (fabricCanvas && undoStack.length > 0) {
                    var lastState = undoStack.pop();
                    $container.data('undoStack', undoStack);
                    fabricCanvas.loadFromJSON(lastState, function () {
                        fabricCanvas.renderAll();
                    });
                }
            });

            // Annotation clear
            $(document).on('click', '.btn-clear-annotation', function () {
                var $container = $(this).closest('.response-annotation');
                var fabricCanvas = $container.data('fabricCanvas');

                if (fabricCanvas) {
                    // Save state for undo
                    var undoStack = $container.data('undoStack') || [];
                    undoStack.push(fabricCanvas.toJSON());
                    $container.data('undoStack', undoStack);

                    // Clear all objects (keep background)
                    fabricCanvas.getObjects().forEach(function (obj) {
                        fabricCanvas.remove(obj);
                    });
                    fabricCanvas.renderAll();
                }
            });

            // Save annotation on canvas change
            $(document).on('object:added object:modified', '.annotation-canvas', function () {
                saveAnnotation($(this).closest('.response-annotation'));
            });

            // ========== CHECKBOX EVENTS ==========
            $(document).on('change', '.checkbox-input', function () {
                var $container = $(this).closest('.response-checkbox');
                var questionId = $container.data('question-id');
                var checked = $(this).is(':checked');

                responses[questionId] = { value: checked, type: 'checkbox' };

                var $card = $container.closest('.question-card');
                $card.addClass('answered');
                updateProgress();
                saveResponse(questionId);
            });

            // ========== MEDIA RESPONSE TYPE EVENTS ==========
            $(document).on('click', '.btn-add-media', function () {
                $(this).closest('.response-media').find('.media-file-input').click();
            });

            $(document).on('click', '.btn-take-photo-media', function () {
                var $input = $(this).closest('.response-media').find('.media-file-input');
                $input.attr('capture', 'environment');
                $input.click();
            });

            $(document).on('change', '.response-media .media-file-input', function () {
                var $container = $(this).closest('.response-media');
                var questionId = $container.data('question-id');
                var $grid = $container.find('.media-preview-grid');
                var files = this.files;

                if (!responses[questionId]) {
                    responses[questionId] = { media: [], type: 'media' };
                }
                if (!responses[questionId].media) {
                    responses[questionId].media = [];
                }

                Array.from(files).forEach(function (file) {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        var isImage = file.type.startsWith('image/');
                        var isVideo = file.type.startsWith('video/');

                        var preview = '';
                        if (isImage) {
                            preview = '<img src="' + e.target.result + '" class="media-thumb">';
                        } else if (isVideo) {
                            preview = '<video src="' + e.target.result + '" class="media-thumb"></video>';
                        } else {
                            preview = '<div class="media-file-thumb"><i class="fas fa-file"></i></div>';
                        }

                        var $item = $('<div class="media-grid-item" data-filename="' + escapeHtml(file.name) + '">' +
                            preview +
                            '<button type="button" class="media-grid-remove"><i class="fas fa-times"></i></button>' +
                            '</div>');
                        $grid.append($item);

                        responses[questionId].media.push({
                            name: file.name,
                            type: file.type,
                            data: e.target.result
                        });

                        $container.closest('.question-card').addClass('answered');
                        updateProgress();
                        saveResponse(questionId);
                    };
                    reader.readAsDataURL(file);
                });

                $(this).val('');
                $(this).removeAttr('capture');
            });

            $(document).on('click', '.media-grid-remove', function () {
                var $item = $(this).closest('.media-grid-item');
                var $container = $item.closest('.response-media');
                var questionId = $container.data('question-id');
                var filename = $item.data('filename');

                if (responses[questionId] && responses[questionId].media) {
                    responses[questionId].media = responses[questionId].media.filter(function (m) {
                        return m.name !== filename;
                    });

                    if (responses[questionId].media.length === 0) {
                        delete responses[questionId];
                        $container.closest('.question-card').removeClass('answered');
                    }
                    updateProgress();
                    saveResponse(questionId);
                }

                $item.remove();
            });
        }

        // Add shape to annotation canvas
        function addShapeToCanvas(fabricCanvas, tool, $container) {
            var color = $container.find('.annotation-color').val() || '#ff0000';
            var shape;

            switch (tool) {
                case 'circle':
                    shape = new fabric.Circle({
                        radius: 30,
                        fill: 'transparent',
                        stroke: color,
                        strokeWidth: 3,
                        left: 100,
                        top: 100
                    });
                    break;
                case 'rect':
                    shape = new fabric.Rect({
                        width: 80,
                        height: 50,
                        fill: 'transparent',
                        stroke: color,
                        strokeWidth: 3,
                        left: 100,
                        top: 100
                    });
                    break;
                case 'arrow':
                    shape = new fabric.Line([50, 50, 150, 50], {
                        stroke: color,
                        strokeWidth: 3,
                        left: 100,
                        top: 100
                    });
                    // Add arrowhead
                    var arrowHead = new fabric.Triangle({
                        width: 15,
                        height: 20,
                        fill: color,
                        left: 150,
                        top: 40,
                        angle: 90
                    });
                    var group = new fabric.Group([shape, arrowHead], {
                        left: 100,
                        top: 100
                    });
                    fabricCanvas.add(group);
                    fabricCanvas.setActiveObject(group);
                    return;
                case 'text':
                    shape = new fabric.IText(app.localize('TypeHere'), {
                        left: 100,
                        top: 100,
                        fontFamily: 'Arial',
                        fontSize: 20,
                        fill: color
                    });
                    break;
            }

            if (shape) {
                fabricCanvas.add(shape);
                fabricCanvas.setActiveObject(shape);
            }
        }

        // Save annotation canvas data
        function saveAnnotation($container) {
            var fabricCanvas = $container.data('fabricCanvas');
            var questionId = $container.data('question-id');

            if (fabricCanvas) {
                responses[questionId] = {
                    value: fabricCanvas.toDataURL(),
                    json: fabricCanvas.toJSON(),
                    type: 'annotation'
                };
                $container.closest('.question-card').addClass('answered');
                updateProgress();
                saveResponse(questionId);
            }
        }

        // Reverse geocoding using OpenStreetMap Nominatim
        function reverseGeocode(lat, lng, callback) {
            $.ajax({
                url: 'https://nominatim.openstreetmap.org/reverse',
                data: {
                    format: 'json',
                    lat: lat,
                    lon: lng,
                    addressdetails: 1
                },
                success: function (data) {
                    var address = data.display_name || (lat + ', ' + lng);
                    callback(address);
                },
                error: function () {
                    callback(lat + ', ' + lng);
                }
            });
        }

        // Initialize on document ready
        init();

        // Initialize advanced response types after DOM is ready
        setTimeout(function () {
            initSignaturePads();
            bindAdvancedResponseEvents();
        }, 500);
    });
})();
