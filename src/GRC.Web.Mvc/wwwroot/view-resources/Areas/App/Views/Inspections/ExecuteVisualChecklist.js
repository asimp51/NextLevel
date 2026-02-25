(function () {
    $(function () {
        var _inspectionsService = abp.services.app.inspections;

        // State
        var checklistData = {};
        var currentPageIndex = 0;
        var inspectionId = parseInt($('#InspectionId').val());
        var responses = {}; // Store responses by question ID
        var activeActionPanel = null;
        var currentActionQuestionId = null;

        // Initialize
        function init() {
            // Parse checklist JSON data from script tag (avoids HTML encoding issues)
            var jsonData = $('#ChecklistJsonData').text().trim();
            if (jsonData && jsonData !== '{}' && jsonData !== '') {
                try {
                    checklistData = JSON.parse(jsonData);
                } catch (e) {
                    console.error('Error parsing checklist JSON:', e);
                    checklistData = { titles: [] };
                }
            } else {
                checklistData = { titles: [] };
            }

            // Ensure settings exist with defaults
            if (!checklistData.settings) {
                checklistData.settings = {};
            }
            var defaults = { addNote: true, attachMedia: true, createAction: true, scoringEnabled: false, completionScreen: true, defaultRequired: false };
            for (var key in defaults) {
                if (checklistData.settings[key] === undefined) {
                    checklistData.settings[key] = defaults[key];
                }
            }

            // Display template image if exists
            if (checklistData.templateImage) {
                var $templateImg = $('<div class="checklist-template-image"><img src="' + checklistData.templateImage + '" alt="Template" /></div>');
                $('#pageContentContainer').before($templateImg);
            }

            // Render pages
            renderPages();

            // Bind events
            bindEvents();

            // Load mentionable users for @mention (internal communication)
            loadMentionableUsers();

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

            var totalPages = checklistData.titles.length;

            checklistData.titles.forEach(function (page, pageIndex) {
                // Create navigation button
                var $navBtn = $('<button type="button" class="page-nav-btn" data-page-index="' + pageIndex + '">' +
                    (page.title || app.localize('UntitledPage')) +
                    '</button>');
                $navContainer.append($navBtn);

                // Create page content
                var $page = $('<div class="checklist-page-view" data-page-index="' + pageIndex + '"></div>');

                // Page header with "Page X of Y" indicator and optional score
                var pageHeaderHtml = '<div class="page-header-view">';
                pageHeaderHtml += '<span class="page-indicator">' + app.localize('Page') + ' ' + (pageIndex + 1) + ' ' + app.localize('Of') + ' ' + totalPages + '</span>';
                if (checklistData.settings.scoringEnabled) {
                    pageHeaderHtml += '<span class="page-score" data-page-index="' + pageIndex + '">0/0 (0%)</span>';
                }
                pageHeaderHtml += '</div>';
                $page.append(pageHeaderHtml);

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
                    $title.append(' <span class="badge1 badge-info"><i class="fas fa-redo mr-1"></i>' + app.localize('Repeat') + '</span>');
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
            if (!isTitleField) {
                $text.append('<span class="question-number">Q' + questionNumber + '</span>');
            }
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

            // Question footer with action buttons (settings-driven, like SafetyCulture) - for non-title fields only
            if (!isTitleField) {
                var settings = checklistData.settings || {};
                var hasAnyAction = settings.addNote !== false || settings.attachMedia !== false || settings.createAction !== false;

                if (hasAnyAction) {
                    var $footer = $('<div class="question-footer-actions"></div>');
                    if (settings.addNote !== false) {
                        $footer.append('<button type="button" class="btn-question-action btn-add-note" data-question-id="' + questionId + '">' +
                            '<i class="far fa-sticky-note"></i> ' + app.localize('AddNote') + '</button>');
                    }
                    if (settings.attachMedia !== false) {
                        $footer.append('<button type="button" class="btn-question-action btn-attach-media" data-question-id="' + questionId + '">' +
                            '<i class="far fa-image"></i> ' + app.localize('AttachMedia') + '</button>');
                    }
                    if (settings.createAction !== false) {
                        $footer.append('<button type="button" class="btn-question-action btn-create-action" data-question-id="' + questionId + '">' +
                            '<i class="fas fa-bolt"></i> ' + app.localize('CreateAction') + '</button>');
                    }
                    $card.append($footer);
                }
            }

            // Note panel (hidden by default) - auto-saves on blur/input, no Save button
            var $notePanel = $('<div class="note-panel" data-question-id="' + questionId + '" style="display:none;"></div>');
            $notePanel.append('<textarea class="note-input" placeholder="' + app.localize('EnterNoteHere') + '"></textarea>');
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
                        '<div class="signature-name-group">' +
                        '<label class="signature-label"><i class="fas fa-user mr-1"></i>' + app.localize('FullName') + '</label>' +
                        '<input type="text" class="form-control signature-fullname" placeholder="' + app.localize('FullName') + '" />' +
                        '</div>' +
                        '<div class="signature-container">' +
                        '<label class="signature-label"><i class="fas fa-signature mr-1"></i>' + app.localize('Signature') + '</label>' +
                        '<canvas class="signature-canvas" width="400" height="200"></canvas>' +
                        '<div class="signature-actions">' +
                        '<button type="button" class="btn btn-sm btn-outline-secondary btn-clear-signature"><i class="fas fa-eraser"></i> ' + app.localize('Clear') + '</button>' +
                        '<button type="button" class="btn btn-sm btn-primary btn-done-signature"><i class="fas fa-check"></i> ' + app.localize('Done') + '</button>' +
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
                        '<div class="location-actions-bar">' +
                        '<button type="button" class="btn btn-primary btn-get-location">' +
                        '<i class="fas fa-crosshairs"></i> ' + app.localize('LocateMe') + '</button>' +
                        '<button type="button" class="btn btn-outline-secondary btn-pick-location">' +
                        '<i class="fas fa-map-marker-alt"></i> ' + app.localize('PickOnMap') + '</button>' +
                        '</div>' +
                        '<div class="location-map-container" style="display:none;">' +
                        '<div class="location-map"></div>' +
                        '</div>' +
                        '<div class="location-info" style="display:none;">' +
                        '<div class="location-coords">' +
                        '<i class="fas fa-map-pin mr-1"></i>' +
                        '<span class="location-lat"></span>, <span class="location-lng"></span>' +
                        '</div>' +
                        '<div class="location-address"></div>' +
                        '</div>' +
                        '<input type="hidden" class="location-data" data-question-id="' + questionId + '">' +
                        '</div>';
                    break;

                case 'checkbox':
                    html = '<div class="response-checkbox" data-question-id="' + questionId + '">' +
                        '<label class="toggle-switch">' +
                        '<input type="checkbox" class="checkbox-input">' +
                        '<span class="toggle-slider"></span>' +
                        '<span class="toggle-label">' + app.localize('No') + '</span>' +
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

                // Title page fields - pre-filled from inspection metadata
                case 'site':
                    var siteVal = (window.inspectionMetadata && window.inspectionMetadata.title) || '';
                    html = '<input type="text" class="title-field-input form-control" data-question-id="' + questionId + '" value="' + escapeHtml(siteVal) + '" readonly />';
                    break;
                case 'person':
                    html = '<input type="text" class="title-field-input form-control" data-question-id="' + questionId + '" placeholder="' + app.localize('EnterYourAnswer') + '" />';
                    break;
                case 'inspectionlocation':
                    var locVal = (window.inspectionMetadata && window.inspectionMetadata.location) || '';
                    html = '<input type="text" class="title-field-input form-control" data-question-id="' + questionId + '" value="' + escapeHtml(locVal) + '" readonly />';
                    break;
                case 'asset':
                    html = '<input type="text" class="title-field-input form-control" data-question-id="' + questionId + '" placeholder="' + app.localize('EnterYourAnswer') + '" />';
                    break;
                case 'company':
                    var deptVal = (window.inspectionMetadata && window.inspectionMetadata.department) || '';
                    html = '<input type="text" class="title-field-input form-control" data-question-id="' + questionId + '" value="' + escapeHtml(deptVal) + '" readonly />';
                    break;

                case 'inspectiondate':
                    var dateVal = (window.inspectionMetadata && window.inspectionMetadata.date) || '';
                    html = '<div class="response-date"><input type="date" class="title-field-input" data-question-id="' + questionId + '" value="' + dateVal + '" readonly /></div>';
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

        // Render action panel (Audit-style communication timeline)
        function renderActionPanel(questionId) {
            var html = '<div class="action-panel-header">' +
                '<span class="action-panel-title"><i class="fas fa-bolt mr-2"></i>' + app.localize('QuestionActions') + '</span>' +
                '<button type="button" class="action-panel-close">&times;</button>' +
                '</div>';

            html += '<div class="action-buttons">' +
                '<button type="button" class="action-btn internal-btn" data-comm-action="internal" data-question-id="' + questionId + '">' +
                '<i class="fas fa-user-tie"></i><span>' + app.localize('SendToInternal') + '</span></button>' +
                '<button type="button" class="action-btn external-btn" data-comm-action="external" data-question-id="' + questionId + '">' +
                '<i class="fas fa-building"></i><span>' + app.localize('SendToExternal') + '</span></button>' +
                '</div>';

            html += '<div class="communication-container" style="display: none;">' +
                '<h6 class="mb-3"><i class="fas fa-comments mr-2"></i>' + app.localize('Communications') + '</h6>' +

                // Vendor tabs (populated dynamically when external accesses exist)
                '<div class="comm-vendor-tabs" data-question-id="' + questionId + '" style="display:none;">' +
                '<ul class="nav nav-pills nav-pills-sm comm-tab-nav" data-question-id="' + questionId + '"></ul>' +
                '</div>' +

                // Loading state
                '<div class="comm-loading" data-question-id="' + questionId + '" style="display:none;">' +
                '<i class="fa fa-spinner fa-spin fa-2x"></i>' +
                '<p class="mt-2">' + app.localize('LoadingCommunications') + '</p>' +
                '</div>' +

                // Empty state
                '<div class="comm-empty" data-question-id="' + questionId + '" style="display:none;">' +
                '<i class="fa fa-comments"></i>' +
                '<p>' + app.localize('NoCommunicationsYet') + '</p>' +
                '</div>' +

                // Timeline
                '<div class="communication-timeline" data-question-id="' + questionId + '" style="display:none;"></div>' +

                // Reply section
                '<div class="comm-reply-section" data-question-id="' + questionId + '" style="display:none;">' +

                // Hidden vendorId for per-vendor thread context
                '<input type="hidden" class="comm-active-vendor-id" data-question-id="' + questionId + '" value="0" />' +

                // Mentioned users badges (internal only)
                '<div class="comm-mentioned-badges" data-question-id="' + questionId + '">' +
                '<div class="badges-wrapper">' +
                '<span class="badges-label"><i class="fas fa-at"></i> ' + app.localize('Mentioning') + ':</span>' +
                '<div class="comm-badges-container" data-question-id="' + questionId + '" style="display:inline-flex;flex-wrap:wrap;gap:6px;"></div>' +
                '<button type="button" class="btn btn-sm btn-link p-0 clear-all-btn comm-clear-mentions" data-question-id="' + questionId + '">' +
                '<i class="fas fa-times-circle"></i> ' + app.localize('ClearAll') +
                '</button></div></div>' +

                // Reply input with mention dropdown
                '<div style="position:relative;">' +
                '<textarea class="comm-reply-input" data-question-id="' + questionId + '" placeholder="' + app.localize('TypeYourReplyOrMention') + '" maxlength="1000"></textarea>' +
                '<div class="comm-mention-dropdown" data-question-id="' + questionId + '"></div>' +
                '</div>' +

                // Actions row: file attach + send
                '<div class="comm-actions">' +
                '<div class="comm-file-input">' +
                '<input type="file" class="comm-reply-files" data-question-id="' + questionId + '" multiple accept=".pdf,.doc,.docx,.xls,.xlsx,.jpg,.jpeg,.png" style="display:none;">' +
                '<button type="button" class="btn btn-outline-secondary btn-sm comm-attach-btn" data-question-id="' + questionId + '">' +
                '<i class="fa fa-paperclip"></i> ' + app.localize('AttachFiles') +
                '</button>' +
                '<span class="comm-selected-files text-muted small" data-question-id="' + questionId + '"></span>' +
                '</div>' +
                '<div class="comm-buttons">' +
                '<button type="button" class="btn btn-primary btn-sm comm-send-reply-btn" data-question-id="' + questionId + '">' +
                '<i class="fa fa-paper-plane"></i> ' + app.localize('Send') +
                '</button></div></div>' +

                '</div>' + // end reply section
                '</div>'; // end communication-container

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

            // Auto-save note on blur (when user clicks away or collapses panel)
            $(document).on('blur', '.note-input', function () {
                var $card = $(this).closest('.question-card');
                var questionId = $card.data('question-id');
                var noteText = $(this).val().trim();

                if (!responses[questionId]) responses[questionId] = {};
                responses[questionId].note = noteText;

                if (noteText) {
                    $card.find('.btn-add-note').addClass('has-content');
                } else {
                    $card.find('.btn-add-note').removeClass('has-content');
                }
                saveResponse(questionId);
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
                    if (!responses[questionId]) responses[questionId] = {};
                    if (!responses[questionId].media) responses[questionId].media = [];

                    Array.from(files).forEach(function (file) {
                        var reader = new FileReader();
                        reader.onload = function (e) {
                            var base64Data = e.target.result;
                            var isImage = file.type.startsWith('image/');
                            var preview = isImage
                                ? '<img src="' + base64Data + '" class="media-thumbnail">'
                                : '<div class="media-file-icon"><i class="fas fa-file"></i><span>' + file.name + '</span></div>';

                            var $item = $('<div class="media-preview-item" data-filename="' + file.name + '">' +
                                preview +
                                '<span class="media-uploading-badge"><i class="fas fa-spinner fa-spin"></i></span>' +
                                '<button type="button" class="media-remove-btn"><i class="fas fa-times"></i></button>' +
                                '</div>');
                            $previewList.append($item);

                            // Upload to Azure Blob
                            uploadImageToBlob(base64Data, questionId, 'media', function (url) {
                                if (url) {
                                    responses[questionId].media.push({
                                        name: file.name,
                                        type: file.type,
                                        data: url
                                    });
                                    $item.find('.media-uploading-badge').remove();
                                    if (isImage) {
                                        $item.find('.media-thumbnail').attr('src', url);
                                    }
                                    $card.find('.btn-attach-media').addClass('has-content');
                                    saveResponse(questionId);
                                } else {
                                    $item.remove();
                                }
                            });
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
            // NOTE: Using data-comm-action instead of data-action to avoid SmartAdmin's global [data-action] handler
            // which calls e.stopPropagation() and blocks delegated events
            $(document).on('click', '.action-btn[data-comm-action]', function () {
                var action = $(this).data('comm-action');
                var questionId = $(this).data('question-id');

                if (action === 'internal') {
                    openSendToInternalModal(questionId);
                } else if (action === 'external') {
                    openSendToExternalModal(questionId);
                }
            });

            // ========== VENDOR TAB CLICK HANDLER ==========
            $(document).on('click', '.comm-vendor-tab', function (e) {
                e.preventDefault();
                var vendorId = parseInt($(this).data('vendor-id'));
                var questionId = $(this).data('question-id');

                // Update active tab
                $(this).closest('.comm-tab-nav').find('.comm-vendor-tab').removeClass('active');
                $(this).addClass('active');

                // Store active vendor
                var $container = $(this).closest('.communication-container');
                $container.find('.comm-active-vendor-id[data-question-id="' + questionId + '"]').val(vendorId);

                // Clear mentions when switching tabs
                clearAllMentions(questionId);

                // Reload communications for this vendor
                loadCommunicationsForVendor(questionId, vendorId);
            });

            // ========== REPLY SECTION HANDLERS (Audit-style) ==========

            // File attach button
            $(document).on('click', '.comm-attach-btn', function () {
                var qId = $(this).data('question-id');
                $('.comm-reply-files[data-question-id="' + qId + '"]').click();
            });

            // File selection display
            $(document).on('change', '.comm-reply-files', function () {
                var qId = $(this).data('question-id');
                var files = this.files;
                var $label = $('.comm-selected-files[data-question-id="' + qId + '"]');
                if (files.length > 0) {
                    var names = Array.from(files).map(function (f) { return f.name; }).join(', ');
                    $label.text(names);
                } else {
                    $label.text('');
                }
            });

            // Send reply button (with file attachment support + vendor context)
            $(document).on('click', '.comm-send-reply-btn', function () {
                var questionId = $(this).data('question-id');
                var $replySection = $(this).closest('.comm-reply-section');
                var message = $replySection.find('.comm-reply-input').val().trim();
                var fileInput = $replySection.find('.comm-reply-files')[0];
                var files = fileInput ? fileInput.files : null;

                // Get active vendor from tab context (0 = internal, >0 = specific vendor)
                var activeVendorId = parseInt($replySection.find('.comm-active-vendor-id[data-question-id="' + questionId + '"]').val()) || 0;

                if (!message) {
                    abp.message.warn(app.localize('PleaseEnterMessage'));
                    return;
                }

                // Get mentioned users (only for internal tab)
                var mentionedUserIds = [];
                if (activeVendorId === 0 && mentionedUsers[questionId]) {
                    mentionedUserIds = mentionedUsers[questionId].map(function (u) { return u.userId; });
                }

                if (files && files.length > 0) {
                    // Upload with files via FormData (through Controller)
                    var formData = new FormData();
                    formData.append('inspectionId', inspectionId);
                    formData.append('checklistId', checklistId);
                    formData.append('questionId', questionId);
                    formData.append('message', message);
                    formData.append('isExternal', false);
                    if (activeVendorId > 0) {
                        formData.append('vendorId', activeVendorId);
                    }
                    for (var i = 0; i < mentionedUserIds.length; i++) {
                        formData.append('userIds[' + i + ']', mentionedUserIds[i]);
                    }
                    for (var j = 0; j < files.length; j++) {
                        formData.append('files', files[j]);
                    }

                    abp.ui.setBusy($replySection);
                    $.ajax({
                        url: abp.appPath + 'App/Inspections/AddCommunicationWithFiles',
                        type: 'POST',
                        data: formData,
                        processData: false,
                        contentType: false,
                        success: function () {
                            abp.notify.success(app.localize('ReplySentSuccessfully'));
                            clearReplySection(questionId, $replySection);
                            if (activeVendorId > 0) {
                                loadCommunicationsForVendor(questionId, activeVendorId);
                            } else {
                                loadCommunicationsForVendor(questionId, 0);
                            }
                        },
                        error: function () {
                            abp.message.error(app.localize('ErrorSendingReply'));
                        },
                        complete: function () {
                            abp.ui.clearBusy($replySection);
                        }
                    });
                } else {
                    // Send without files via ABP service
                    _inspectionsService.addCommunication({
                        inspectionId: inspectionId,
                        questionId: questionId,
                        message: message,
                        userIds: mentionedUserIds,
                        vendorId: activeVendorId > 0 ? activeVendorId : null,
                        isExternal: false
                    }).done(function () {
                        abp.notify.success(app.localize('ReplySentSuccessfully'));
                        clearReplySection(questionId, $replySection);
                        if (activeVendorId > 0) {
                            loadCommunicationsForVendor(questionId, activeVendorId);
                        } else {
                            loadCommunicationsForVendor(questionId, 0);
                        }
                    }).fail(function () {
                        abp.message.error(app.localize('ErrorSendingReply'));
                    });
                }
            });

            // ========== @MENTION HANDLERS (Internal only) ==========

            // @@ trigger in reply textarea
            $(document).on('keyup', '.comm-reply-input', function (e) {
                var $textarea = $(this);
                var questionId = $textarea.data('question-id');
                var text = $textarea.val();
                var cursorPos = this.selectionStart;
                var textBeforeCursor = text.substring(0, cursorPos);

                var atMatch = textBeforeCursor.match(/(^|[\s])@@(\w*)$/);
                if (atMatch) {
                    var searchTerm = atMatch[2].toLowerCase();
                    showMentionDropdown(searchTerm, $textarea, questionId);
                } else {
                    hideMentionDropdown(questionId);
                }
            });

            // Arrow key navigation in mention dropdown
            $(document).on('keydown', '.comm-reply-input', function (e) {
                var questionId = $(this).data('question-id');
                var $dropdown = $('.comm-mention-dropdown[data-question-id="' + questionId + '"]');
                if (!$dropdown.is(':visible')) return;

                var $items = $dropdown.find('.mention-item');
                var $active = $items.filter('.active');
                var index = $items.index($active);

                switch (e.keyCode) {
                    case 40: // Down
                        e.preventDefault();
                        if (index < $items.length - 1) { $items.removeClass('active'); $items.eq(index + 1).addClass('active'); }
                        break;
                    case 38: // Up
                        e.preventDefault();
                        if (index > 0) { $items.removeClass('active'); $items.eq(index - 1).addClass('active'); }
                        break;
                    case 13: // Enter
                        if ($active.length) { e.preventDefault(); selectMentionUser($active, questionId); }
                        break;
                    case 27: // Escape
                        hideMentionDropdown(questionId);
                        break;
                }
            });

            // Click on mention item
            $(document).on('click', '.comm-mention-dropdown .mention-item', function () {
                var questionId = $(this).closest('.comm-mention-dropdown').data('question-id');
                selectMentionUser($(this), questionId);
            });

            // Hover on mention item
            $(document).on('mouseenter', '.comm-mention-dropdown .mention-item', function () {
                $(this).closest('.comm-mention-dropdown').find('.mention-item').removeClass('active');
                $(this).addClass('active');
            });

            // Hide mention dropdown on click outside
            $(document).on('click', function (e) {
                if (!$(e.target).closest('.comm-mention-dropdown, .comm-reply-input').length) {
                    $('.comm-mention-dropdown').hide();
                }
            });

            // Clear all mentions button
            $(document).on('click', '.comm-clear-mentions', function () {
                var questionId = $(this).data('question-id');
                clearAllMentions(questionId);
            });

            // Remove single mention badge
            $(document).on('click', '.mention-remove-btn', function () {
                var questionId = $(this).data('question-id');
                var userId = parseInt($(this).data('user-id'));
                removeMention(questionId, userId);
            });

            // Send to Internal button in modal
            $(document).on('click', '#btnSendToInternal', function () {
                // Get selected user IDs from DropDownTree (format: "departmentId-userId")
                var selectedUsers = [];
                var ddtEl = document.getElementById('internalUserTree');
                if (ddtEl) {
                    var ddtObj = ej.base.getComponent(ddtEl, 'dropdowntree');
                    if (ddtObj && ddtObj.value && ddtObj.value.length > 0) {
                        ddtObj.value.forEach(function (val) {
                            // Extract userId from "departmentId-userId" format
                            var parts = val.split('-');
                            if (parts.length >= 2) {
                                var userId = parseInt(parts[parts.length - 1]);
                                if (!isNaN(userId) && userId > 0) {
                                    selectedUsers.push(userId);
                                }
                            }
                        });
                    }
                }
                var message = $('#internalMessage').val().trim();
                var dueDate = $('#internalDueDate').val();

                if (selectedUsers.length === 0) {
                    abp.message.warn(app.localize('PleaseSelectAtLeastOneUser'));
                    return;
                }
                if (!message) {
                    abp.message.warn(app.localize('PleaseEnterMessage'));
                    return;
                }

                _inspectionsService.addCommunication({
                    inspectionId: inspectionId,
                    questionId: currentActionQuestionId,
                    message: message,
                    userIds: selectedUsers,
                    dueDate: dueDate || null,
                    isExternal: false
                }).done(function () {
                    abp.notify.success(app.localize('MessageSent'));
                    $('#sendToInternalModal').modal('hide');
                    if (currentActionQuestionId) {
                        loadCommunications(currentActionQuestionId);
                        // Show communication container
                        var $actionPanel = $('.action-panel[data-question-id="' + currentActionQuestionId + '"]');
                        $actionPanel.find('.communication-container').show();
                    }
                }).fail(function (error) {
                    console.error('Error sending internal message:', error);
                    abp.message.error(app.localize('ErrorSendingMessage'));
                });
            });

            // Send to External button in modal - creates unique token per vendor
            $(document).on('click', '#btnSendToExternal', function () {
                var vendors = [];
                var vals = $('#externalVendorSelect').val() || [];
                vals.forEach(function (v) {
                    var $opt = $('#externalVendorSelect option[value="' + v + '"]');
                    vendors.push({
                        vendorId: parseInt(v),
                        vendorName: $opt.data('name') || $opt.text(),
                        vendorEmail: $opt.data('email') || ''
                    });
                });
                var message = $('#externalMessage').val().trim();
                var dueDate = $('#externalDueDate').val();

                if (vendors.length === 0) {
                    abp.message.warn(app.localize('PleaseSelectAtLeastOneVendor'));
                    return;
                }
                if (!message) {
                    abp.message.warn(app.localize('PleaseEnterMessage'));
                    return;
                }

                var $btn = $(this);
                $btn.prop('disabled', true);

                _inspectionsService.sendToExternalForQuestion({
                    inspectionId: inspectionId,
                    questionId: currentActionQuestionId,
                    vendors: vendors,
                    message: message,
                    dueDate: dueDate || null
                }).done(function () {
                    abp.notify.success(app.localize('ExternalLinksSentSuccessfully'));
                    $('#sendToExternalModal').modal('hide');
                    if (currentActionQuestionId) {
                        loadCommunications(currentActionQuestionId);
                        var $actionPanel = $('.action-panel[data-question-id="' + currentActionQuestionId + '"]');
                        $actionPanel.find('.communication-container').show();
                    }
                }).fail(function (error) {
                    console.error('Error sending external:', error);
                    abp.message.error(app.localize('ErrorSendingMessage'));
                }).always(function () {
                    $btn.prop('disabled', false);
                });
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
                        var base64Data = e.target.result;

                        // Show preview immediately with base64
                        var $preview = $('<div class="photo-preview-container">' +
                            '<img src="' + base64Data + '" class="photo-preview">' +
                            '<span class="photo-uploading-badge"><i class="fas fa-spinner fa-spin"></i></span>' +
                            '<button type="button" class="photo-remove-btn"><i class="fas fa-times"></i></button>' +
                            '</div>');
                        $container.find('.photo-upload-btn').before($preview);

                        $this.closest('.question-card').addClass('answered');
                        updateProgress();

                        // Upload to Azure Blob, then store URL
                        uploadImageToBlob(base64Data, questionId, 'photo', function (url) {
                            if (url) {
                                responses[questionId] = { value: url, fileName: file.name };
                                $preview.find('.photo-uploading-badge').remove();
                                $preview.find('.photo-preview').attr('src', url);
                                saveResponse(questionId);
                            } else {
                                $preview.remove();
                            }
                        });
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

            // Update scoring if enabled
            if (checklistData.settings && checklistData.settings.scoringEnabled) {
                updatePageScores();
            }

            // Re-init signature pads on newly visible page (canvas needs visible container)
            setTimeout(function () {
                initSignaturePads();
            }, 100);

            // Scroll to top
            window.scrollTo(0, 0);
        }

        // Update page scores
        function updatePageScores() {
            $('.page-score').each(function () {
                var pIdx = $(this).data('page-index');
                var $pageEl = $('.checklist-page-view[data-page-index="' + pIdx + '"]');
                var earned = 0;
                var possible = 0;

                $pageEl.find('.response-option.selected').each(function () {
                    var score = $(this).data('score');
                    if (score !== null && score !== undefined && score !== '') {
                        earned += parseFloat(score);
                        possible += 1; // Max score per question = 1 (highest option)
                    }
                });

                // Count total scorable questions on this page
                $pageEl.find('.response-options').each(function () {
                    var maxScore = 0;
                    $(this).find('.response-option').each(function () {
                        var s = $(this).data('score');
                        if (s !== null && s !== undefined && s !== '') {
                            maxScore = Math.max(maxScore, parseFloat(s));
                        }
                    });
                    if (maxScore > 0) {
                        possible = possible - 1 + maxScore; // Replace 1 with actual max
                    }
                });

                var pct = possible > 0 ? Math.round((earned / possible) * 100) : 0;
                var colorClass = pct >= 80 ? 'score-good' : (pct >= 50 ? 'score-warn' : 'score-bad');
                $(this).text(earned + '/' + possible + ' (' + pct + '%)').removeClass('score-good score-warn score-bad').addClass(colorClass);
            });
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

            // Update scores if scoring is enabled
            if (checklistData.settings && checklistData.settings.scoringEnabled) {
                updatePageScores();
            }
        }

        // Upload image to Azure Blob via controller and return URL via callback
        var checklistId = parseInt($('#ChecklistId').val()) || 0;
        function uploadImageToBlob(base64Data, questionId, imageType, callback) {
            // Convert base64 data URL to a File/Blob for FormData upload
            var blob, fileName;
            try {
                var parts = base64Data.split(',');
                var mime = parts[0].match(/:(.*?);/)[1];
                var bstr = atob(parts[1]);
                var n = bstr.length;
                var u8arr = new Uint8Array(n);
                while (n--) { u8arr[n] = bstr.charCodeAt(n); }
                var ext = mime.split('/')[1] || 'png';
                if (ext === 'jpeg') ext = 'jpg';
                fileName = (imageType || 'response') + '-' + Date.now() + '.' + ext;
                blob = new Blob([u8arr], { type: mime });
            } catch (e) {
                console.error('Could not convert base64 to blob:', e);
                abp.notify.error(app.localize('ImageUploadFailed'));
                if (callback) callback(null);
                return;
            }

            var formData = new FormData();
            formData.append('file', blob, fileName);
            formData.append('inspectionId', inspectionId);
            formData.append('checklistId', checklistId);
            formData.append('questionId', questionId ? questionId.toString() : '');
            formData.append('imageType', imageType || 'response');

            $.ajax({
                url: abp.appPath + 'App/Inspections/UploadResponseImage',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (result) {
                    if (result.success && result.url && callback) {
                        callback(result.url);
                    } else {
                        console.error('Upload failed:', result);
                        abp.notify.error(app.localize('ImageUploadFailed'));
                        if (callback) callback(null);
                    }
                },
                error: function (error) {
                    console.error('Blob upload failed:', error);
                    abp.notify.error(app.localize('ImageUploadFailed'));
                    if (callback) callback(null);
                }
            });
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
                    var val = responses[question.id].value;
                    // Skip pending signatures and base64 data — only save blob URLs
                    if (val === '__pending_signature__') return;
                    if (typeof val === 'string' && val.startsWith('data:')) return;
                    question.answer = val;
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

            // Save to server (DTO in request body to avoid URL length limits)
            _inspectionsService.updateInspectionJsonData({
                inspectionId: inspectionId,
                jsonData: JSON.stringify(checklistData)
            }).done(function () {
                // Silent save
            }).fail(function (error) {
                console.error('Error saving responses:', error);
            });
        }

        // Initialize Select2 for vendor dropdown (called once)
        var vendorSelect2Initialized = false;
        function initVendorSelect2() {
            if (vendorSelect2Initialized) return;
            $('#externalVendorSelect').select2({
                placeholder: app.localize('SelectVendors'),
                allowClear: true,
                dropdownParent: $('#sendToExternalModal'),
                width: '100%'
            }).on('change', function () {
                renderVendorCards();
            });
            vendorSelect2Initialized = true;
        }

        // Render vendor info cards based on Select2 selection
        function renderVendorCards() {
            var $container = $('#vendorCardsContainer');
            $container.empty();
            var selectedOptions = $('#externalVendorSelect option:selected');
            if (selectedOptions.length === 0) return;

            selectedOptions.each(function () {
                var $opt = $(this);
                var name = $opt.data('name') || $opt.text();
                var email = $opt.data('email') || '';
                var contact = $opt.data('contact') || '';
                var phone = $opt.data('phone') || '';
                var location = $opt.data('location') || '';
                var services = $opt.data('services') || '';

                var cardHtml = '<div class="card mb-2 vendor-info-card">' +
                    '<div class="card-body p-3">' +
                    '<h6 class="card-title mb-2"><i class="fas fa-building mr-1 text-success"></i>' + escapeHtml(name) + '</h6>' +
                    '<div class="row small">';
                if (contact) cardHtml += '<div class="col-sm-6 mb-1"><i class="fas fa-user mr-1 text-muted"></i>' + escapeHtml(contact) + '</div>';
                if (email) cardHtml += '<div class="col-sm-6 mb-1"><i class="fas fa-envelope mr-1 text-muted"></i>' + escapeHtml(email) + '</div>';
                if (phone) cardHtml += '<div class="col-sm-6 mb-1"><i class="fas fa-phone mr-1 text-muted"></i>' + escapeHtml(phone) + '</div>';
                if (location) cardHtml += '<div class="col-sm-6 mb-1"><i class="fas fa-map-marker-alt mr-1 text-muted"></i>' + escapeHtml(location) + '</div>';
                if (services) cardHtml += '<div class="col-12 mb-1"><i class="fas fa-cogs mr-1 text-muted"></i>' + escapeHtml(services) + '</div>';
                cardHtml += '</div></div></div>';
                $container.append(cardHtml);
            });
        }

        // Open Send to Internal modal
        function openSendToInternalModal(questionId) {
            currentActionQuestionId = questionId;

            // Reset DropDownTree selection
            var ddtEl = document.getElementById('internalUserTree');
            if (ddtEl) {
                var ddtObj = ej.base.getComponent(ddtEl, 'dropdowntree');
                if (ddtObj) {
                    ddtObj.value = null;
                    ddtObj.text = '';
                    ddtObj.dataBind();
                }
            }

            // Clear previous inputs
            $('#internalMessage').val('');
            $('#internalDueDate').val('');

            $('#sendToInternalModal').appendTo('body').modal('show');
        }

        // Open Send to External modal
        function openSendToExternalModal(questionId) {
            currentActionQuestionId = questionId;

            // Initialize Select2 if not done
            initVendorSelect2();

            // Clear previous selections
            $('#externalVendorSelect').val(null).trigger('change');
            $('#vendorCardsContainer').empty();
            $('#externalMessage').val('');
            $('#externalDueDate').val('');

            $('#sendToExternalModal').appendTo('body').modal('show');
        }

        // Load communications for a question (with vendor tabs, loading/empty/timeline states)
        function loadCommunications(questionId) {
            var $container = $('.communication-container:has(.communication-timeline[data-question-id="' + questionId + '"])');
            var $loading = $container.find('.comm-loading[data-question-id="' + questionId + '"]');
            var $empty = $container.find('.comm-empty[data-question-id="' + questionId + '"]');
            var $timeline = $container.find('.communication-timeline[data-question-id="' + questionId + '"]');
            var $replySection = $container.find('.comm-reply-section[data-question-id="' + questionId + '"]');
            var $vendorTabs = $container.find('.comm-vendor-tabs[data-question-id="' + questionId + '"]');
            var $tabNav = $container.find('.comm-tab-nav[data-question-id="' + questionId + '"]');

            // Show loading
            $loading.show();
            $empty.hide();
            $timeline.hide();
            $replySection.hide();

            // First, check for external accesses (vendor tabs)
            _inspectionsService.getQuestionExternalAccesses(
                inspectionId,
                questionId
            ).done(function (accesses) {
                accesses = accesses || [];

                if (accesses.length > 0) {
                    // Build vendor tabs
                    var tabHtml = '<li class="nav-item">' +
                        '<a class="nav-link active comm-vendor-tab" data-vendor-id="0" data-question-id="' + questionId + '" href="javascript:;">' +
                        '<i class="fas fa-user-tie mr-1"></i>' + app.localize('Internal') +
                        '</a></li>';

                    accesses.forEach(function (access) {
                        tabHtml += '<li class="nav-item">' +
                            '<a class="nav-link comm-vendor-tab" data-vendor-id="' + access.vendorId + '" data-question-id="' + questionId + '" href="javascript:;">' +
                            '<i class="fas fa-building mr-1"></i>' + escapeHtml(access.vendorName) +
                            '</a></li>';
                    });

                    $tabNav.html(tabHtml);
                    $vendorTabs.show();

                    // Set active vendor to "Internal" (0)
                    $container.find('.comm-active-vendor-id[data-question-id="' + questionId + '"]').val('0');
                } else {
                    $vendorTabs.hide();
                }

                // Load communications for the active vendor tab (default: internal = 0)
                var activeVendorId = parseInt($container.find('.comm-active-vendor-id[data-question-id="' + questionId + '"]').val()) || 0;
                loadCommunicationsForVendor(questionId, activeVendorId);

            }).fail(function () {
                // If external accesses fail, just load all communications
                $vendorTabs.hide();
                loadAllCommunications(questionId);
            });
        }

        // Load communications filtered by vendorId
        function loadCommunicationsForVendor(questionId, vendorId) {
            var $container = $('.communication-container:has(.communication-timeline[data-question-id="' + questionId + '"])');
            var $loading = $container.find('.comm-loading[data-question-id="' + questionId + '"]');
            var $empty = $container.find('.comm-empty[data-question-id="' + questionId + '"]');
            var $timeline = $container.find('.communication-timeline[data-question-id="' + questionId + '"]');
            var $replySection = $container.find('.comm-reply-section[data-question-id="' + questionId + '"]');
            var $mentionBadges = $container.find('.comm-mentioned-badges[data-question-id="' + questionId + '"]');

            $loading.show();
            $empty.hide();
            $timeline.hide();
            $replySection.hide();

            _inspectionsService.getQuestionCommunicationsForVendor(
                inspectionId,
                questionId,
                vendorId
            ).done(function (result) {
                var comms = result || [];
                $loading.hide();

                if (comms.length === 0) {
                    $empty.show();
                    $timeline.hide();
                    // Still show reply section so user can start conversation
                    $replySection.show();
                } else {
                    $empty.hide();
                    renderCommunications($timeline, comms);
                    $timeline.show();
                    $replySection.show();
                }

                // Show/hide @mention based on vendor tab
                // @mention only for Internal tab (vendorId = 0)
                if (vendorId === 0) {
                    $mentionBadges.closest('.comm-reply-section').find('.comm-mentioned-badges').show();
                    $replySection.find('.comm-reply-input').attr('placeholder', app.localize('TypeYourReplyOrMention'));
                } else {
                    $mentionBadges.closest('.comm-reply-section').find('.comm-mentioned-badges').hide();
                    $replySection.find('.comm-reply-input').attr('placeholder', app.localize('TypeYourReply'));
                }
            }).fail(function () {
                $loading.hide();
                $empty.show();
                $timeline.hide();
                $replySection.show();
            });
        }

        // Fallback: load all communications (no vendor filter)
        function loadAllCommunications(questionId) {
            var $container = $('.communication-container:has(.communication-timeline[data-question-id="' + questionId + '"])');
            var $loading = $container.find('.comm-loading[data-question-id="' + questionId + '"]');
            var $empty = $container.find('.comm-empty[data-question-id="' + questionId + '"]');
            var $timeline = $container.find('.communication-timeline[data-question-id="' + questionId + '"]');
            var $replySection = $container.find('.comm-reply-section[data-question-id="' + questionId + '"]');

            $loading.show();
            $empty.hide();
            $timeline.hide();
            $replySection.hide();

            _inspectionsService.getQuestionCommunications(
                inspectionId,
                questionId
            ).done(function (result) {
                var comms = result || [];
                $loading.hide();

                if (comms.length === 0) {
                    $empty.show();
                    $timeline.hide();
                    $replySection.hide();
                } else {
                    $empty.hide();
                    renderCommunications($timeline, comms);
                    $timeline.show();
                    $replySection.show();
                }
            }).fail(function () {
                $loading.hide();
                $empty.show();
                $timeline.hide();
                $replySection.hide();
            });
        }

        // Render communications (Audit-style timeline with profile pics, roles, files, status)
        function renderCommunications($timeline, communications) {
            $timeline.empty();
            var currentUserId = abp.session.userId;

            communications.forEach(function (comm) {
                var isSent = comm.userId === currentUserId;
                var messageClass = comm.isExternal ? 'external' : (isSent ? 'sent' : 'received');
                var profilePicUrl = comm.userId ? '/Profile/GetProfilePictureByUser?userId=' + comm.userId : '/Common/Images/default-profile-picture.png';
                var roleBadge = '';
                if (comm.isExternal) {
                    roleBadge = '<span class="badge1 badge-success ml-1">' + app.localize('External') + '</span>';
                }
                var roleText = isSent ? app.localize('You') : (comm.isExternal ? app.localize('Vendor') : app.localize('User'));

                // Status badge
                var statusHtml = '';
                if (comm.isApproved === true) {
                    statusHtml = '<span class="comm-status approved">' + app.localize('Approved') + '</span>';
                } else if (comm.isRejected === true) {
                    statusHtml = '<span class="comm-status rejected">' + app.localize('Rejected') + '</span>';
                }

                // File attachments
                var filesHtml = '';
                if (comm.files && comm.files.length > 0) {
                    filesHtml = '<div class="comm-files">';
                    comm.files.forEach(function (file) {
                        var icon = getFileIcon(file.fileExtension || file.fileName);
                        filesHtml += '<a href="' + file.filePath + '" target="_blank" class="comm-file" title="' + escapeHtml(file.fileName) + '">';
                        filesHtml += '<i class="' + icon + '"></i> ' + truncateFileName(file.fileName, 20);
                        filesHtml += '</a>';
                    });
                    filesHtml += '</div>';
                }

                var messageHtml = '<div class="comm-message ' + messageClass + '">' +
                    statusHtml +
                    '<div class="comm-header">' +
                    '<div class="comm-sender">' +
                    '<img src="' + profilePicUrl + '" alt="' + escapeHtml(comm.userName) + '" onerror="this.src=\'/Common/Images/default-profile-picture.png\'">' +
                    '<div>' +
                    '<div class="comm-sender-name">' + escapeHtml(comm.userName) + ' ' + roleBadge + '</div>' +
                    '<div class="comm-sender-role">' + roleText + '</div>' +
                    '</div>' +
                    '</div>' +
                    '<div class="comm-time">' + moment(comm.timestamp).format('DD MMM YYYY HH:mm') + '</div>' +
                    '</div>' +
                    '<div class="comm-body">' + escapeHtml(comm.message) + '</div>' +
                    filesHtml +
                    '</div>';

                $timeline.append(messageHtml);
            });

            // Scroll to bottom
            $timeline.scrollTop($timeline[0].scrollHeight);
        }

        // Get file icon by extension
        function getFileIcon(nameOrExtension) {
            if (!nameOrExtension) return 'fa fa-file';
            var ext = nameOrExtension.toLowerCase().replace('.', '');
            if (ext.indexOf('.') >= 0) ext = ext.split('.').pop();

            var icons = {
                'pdf': 'fa fa-file-pdf text-danger',
                'doc': 'fa fa-file-word text-primary',
                'docx': 'fa fa-file-word text-primary',
                'xls': 'fa fa-file-excel text-success',
                'xlsx': 'fa fa-file-excel text-success',
                'jpg': 'fa fa-file-image text-info',
                'jpeg': 'fa fa-file-image text-info',
                'png': 'fa fa-file-image text-info',
                'gif': 'fa fa-file-image text-info'
            };
            return icons[ext] || 'fa fa-file';
        }

        // Truncate file name
        function truncateFileName(name, maxLength) {
            if (!name || name.length <= maxLength) return name;
            var ext = name.split('.').pop();
            var baseName = name.substring(0, name.length - ext.length - 1);
            return baseName.substring(0, maxLength - ext.length - 4) + '...' + ext;
        }

        // Send communication (simple inline - used by old comm-reply-btn)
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

        // ========== @MENTION SYSTEM (Internal only) ==========
        var mentionableUsers = []; // loaded once
        var mentionedUsers = {}; // per questionId: [{userId, userName}, ...]

        function loadMentionableUsers() {
            $.ajax({
                url: abp.appPath + 'api/services/app/CommonLookup/GetUserForAutoComplete',
                type: 'GET',
                data: { filter: '' },
                success: function (result) {
                    mentionableUsers = result.items || result || [];
                },
                error: function () {
                    mentionableUsers = [];
                }
            });
        }

        function showMentionDropdown(searchTerm, $textarea, questionId) {
            var $dropdown = $('.comm-mention-dropdown[data-question-id="' + questionId + '"]');
            var filtered = mentionableUsers.filter(function (user) {
                var name = (user.name || user.displayName || '').toLowerCase();
                return name.indexOf(searchTerm) >= 0;
            }).slice(0, 8);

            if (filtered.length === 0) {
                $dropdown.html('<div class="no-results">' + app.localize('NoUsersFound') + '</div>');
            } else {
                var html = '';
                filtered.forEach(function (user, idx) {
                    var userName = user.name || user.displayName || '';
                    var userDept = user.departmentName || user.roleName || '';
                    var profilePic = '/Profile/GetProfilePictureByUser?userId=' + user.id;
                    html += '<div class="mention-item' + (idx === 0 ? ' active' : '') + '" data-user-id="' + user.id + '" data-user-name="' + escapeHtml(userName) + '">' +
                        '<img src="' + profilePic + '" alt="' + escapeHtml(userName) + '" onerror="this.src=\'/Common/Images/default-profile-picture.png\'">' +
                        '<div class="user-info">' +
                        '<div class="user-name">' + escapeHtml(userName) + '</div>' +
                        (userDept ? '<div class="user-dept">' + escapeHtml(userDept) + '</div>' : '') +
                        '</div></div>';
                });
                $dropdown.html(html);
            }

            var textareaOffset = $textarea.position();
            $dropdown.css({
                top: textareaOffset.top + $textarea.outerHeight() + 5,
                left: textareaOffset.left,
                minWidth: Math.min($textarea.outerWidth(), 300)
            }).show();
        }

        function hideMentionDropdown(questionId) {
            if (questionId) {
                $('.comm-mention-dropdown[data-question-id="' + questionId + '"]').hide();
            } else {
                $('.comm-mention-dropdown').hide();
            }
        }

        function selectMentionUser($item, questionId) {
            var userId = parseInt($item.data('user-id'));
            var userName = $item.data('user-name');

            if (!mentionedUsers[questionId]) mentionedUsers[questionId] = [];

            // Check already mentioned
            var alreadyMentioned = mentionedUsers[questionId].some(function (u) { return u.userId === userId; });
            if (alreadyMentioned) {
                abp.notify.warn(userName + ' ' + app.localize('IsAlreadyMentioned'));
                hideMentionDropdown(questionId);
                return;
            }

            mentionedUsers[questionId].push({ userId: userId, userName: userName });

            // Replace @@partial in textarea
            var $textarea = $('.comm-reply-input[data-question-id="' + questionId + '"]');
            var text = $textarea.val();
            var cursorPos = $textarea[0].selectionStart;
            var textBeforeCursor = text.substring(0, cursorPos);
            var textAfterCursor = text.substring(cursorPos);
            var newTextBefore = textBeforeCursor.replace(/(^|[\s])@@\w*$/, '$1@@' + userName + ' ');

            $textarea.val(newTextBefore + textAfterCursor);
            var newCursorPos = newTextBefore.length;
            $textarea[0].setSelectionRange(newCursorPos, newCursorPos);

            hideMentionDropdown(questionId);
            updateMentionBadges(questionId);
            $textarea.focus();
        }

        function updateMentionBadges(questionId) {
            var $wrapper = $('.comm-mentioned-badges[data-question-id="' + questionId + '"]');
            var $container = $('.comm-badges-container[data-question-id="' + questionId + '"]');
            var users = mentionedUsers[questionId] || [];

            if (users.length === 0) {
                $wrapper.hide();
                $container.empty();
                return;
            }

            var html = '';
            users.forEach(function (user) {
                html += '<span class="mention-badge">' +
                    '<span>@@' + escapeHtml(user.userName) + '</span>' +
                    '<button type="button" class="remove-btn mention-remove-btn" data-question-id="' + questionId + '" data-user-id="' + user.userId + '">' +
                    '<i class="fas fa-times"></i></button>' +
                    '</span>';
            });
            $container.html(html);
            $wrapper.show();
        }

        function removeMention(questionId, userId) {
            var users = mentionedUsers[questionId] || [];
            var userToRemove = users.find(function (u) { return u.userId === userId; });
            if (!userToRemove) return;

            mentionedUsers[questionId] = users.filter(function (u) { return u.userId !== userId; });

            // Remove @@name from textarea
            var $textarea = $('.comm-reply-input[data-question-id="' + questionId + '"]');
            var text = $textarea.val();
            var pattern = new RegExp('@@' + escapeRegExp(userToRemove.userName) + '\\s?', 'g');
            $textarea.val(text.replace(pattern, ''));

            updateMentionBadges(questionId);
            $textarea.focus();
        }

        function clearAllMentions(questionId) {
            var users = mentionedUsers[questionId] || [];
            var $textarea = $('.comm-reply-input[data-question-id="' + questionId + '"]');
            var text = $textarea.val();

            users.forEach(function (user) {
                var pattern = new RegExp('@@' + escapeRegExp(user.userName) + '\\s?', 'g');
                text = text.replace(pattern, '');
            });

            $textarea.val(text);
            mentionedUsers[questionId] = [];
            updateMentionBadges(questionId);
            $textarea.focus();
        }

        function escapeRegExp(string) {
            return string.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
        }

        function clearReplySection(questionId, $replySection) {
            $replySection.find('.comm-reply-input').val('');
            $replySection.find('.comm-reply-files').val('');
            $replySection.find('.comm-selected-files').text('');
            mentionedUsers[questionId] = [];
            updateMentionBadges(questionId);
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
            var $mapContainer = $container.find('.location-map-container');
            var $mapDiv = $container.find('.location-map');

            // Show map container
            $mapContainer.show();

            if ($mapDiv.data('map-initialized')) {
                // Map already exists, just update marker position
                var map = $mapDiv.data('map');
                var marker = $mapDiv.data('marker');
                if (map && marker) {
                    marker.setLatLng([lat, lng]);
                    map.setView([lat, lng], 15);
                    marker.bindPopup(app.localize('YourLocation')).openPopup();
                    setTimeout(function () { map.invalidateSize(); }, 100);
                }
            } else {
                // Create new map
                $mapDiv.css({ height: '250px' });

                setTimeout(function () {
                    var map = L.map($mapDiv[0]).setView([lat, lng], 15);
                    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                        attribution: '&copy; OpenStreetMap contributors'
                    }).addTo(map);

                    var questionId = $container.data('question-id');
                    var marker = L.marker([lat, lng], { draggable: true }).addTo(map);
                    marker.bindPopup(app.localize('YourLocation')).openPopup();

                    // Click on map to move marker
                    map.on('click', function (e) {
                        marker.setLatLng(e.latlng);
                        updateLocationFromMarker($container, questionId, e.latlng.lat, e.latlng.lng);
                    });

                    // Drag marker
                    marker.on('dragend', function () {
                        var pos = marker.getLatLng();
                        updateLocationFromMarker($container, questionId, pos.lat, pos.lng);
                    });

                    $mapDiv.data('map-initialized', true);
                    $mapDiv.data('map', map);
                    $mapDiv.data('marker', marker);

                    setTimeout(function () { map.invalidateSize(); }, 100);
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

            // Save signature on "Done" button click
            $(document).on('click', '.btn-done-signature', function () {
                var $btn = $(this);
                var $container = $btn.closest('.response-signature');
                var canvas = $container.find('.signature-canvas')[0];
                var fullName = $container.find('.signature-fullname').val().trim();
                var questionId = $container.data('question-id');

                if (!fullName) {
                    abp.message.warn(app.localize('PleaseEnterFullName'));
                    $container.find('.signature-fullname').focus();
                    return;
                }
                if (canvas && canvas.signaturePad && canvas.signaturePad.isEmpty()) {
                    abp.message.warn(app.localize('PleaseProvideSignature'));
                    return;
                }

                var base64Data = canvas.signaturePad.toDataURL();
                $btn.prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i> ' + app.localize('Uploading'));

                // Upload signature image to Azure Blob
                uploadImageToBlob(base64Data, questionId, 'signature', function (url) {
                    responses[questionId] = {
                        value: url,
                        fullName: fullName,
                        type: 'signature'
                    };
                    $container.closest('.question-card').addClass('answered');
                    updateProgress();
                    saveResponse(questionId);
                    $btn.prop('disabled', false).html('<i class="fas fa-check"></i> ' + app.localize('Done'));
                    abp.notify.success(app.localize('SignatureSaved'));
                });
            });

            // Mark signature as pending on stroke end (actual upload happens on "Done" click)
            $(document).on('mouseup touchend', '.signature-canvas', function () {
                var $container = $(this).closest('.response-signature');
                var canvas = this;
                if (canvas.signaturePad && !canvas.signaturePad.isEmpty()) {
                    var questionId = $container.data('question-id');
                    // Mark as pending — do NOT store base64 (will be uploaded on "Done" click)
                    if (!responses[questionId] || !responses[questionId].value || responses[questionId].value.startsWith('data:')) {
                        responses[questionId] = {
                            value: '__pending_signature__',
                            fullName: $container.find('.signature-fullname').val().trim(),
                            type: 'signature'
                        };
                    }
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

            // ========== PICK ON MAP (Location) ==========
            $(document).on('click', '.btn-pick-location', function () {
                var $container = $(this).closest('.response-location');
                var $mapContainer = $container.find('.location-map-container');
                var $mapDiv = $container.find('.location-map');
                var questionId = $container.data('question-id');

                // Toggle map visibility
                $mapContainer.slideToggle(200);

                // Initialize map if not already done
                if (!$mapDiv.data('map-initialized')) {
                    $mapDiv.css({ height: '250px' });

                    setTimeout(function () {
                        var defaultLat = 26.0667;
                        var defaultLng = 50.5577;
                        var map = L.map($mapDiv[0]).setView([defaultLat, defaultLng], 13);
                        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                            attribution: '&copy; OpenStreetMap contributors'
                        }).addTo(map);

                        var marker = L.marker([defaultLat, defaultLng], { draggable: true }).addTo(map);

                        // Click on map to move marker
                        map.on('click', function (e) {
                            marker.setLatLng(e.latlng);
                            updateLocationFromMarker($container, questionId, e.latlng.lat, e.latlng.lng);
                        });

                        // Drag marker
                        marker.on('dragend', function () {
                            var pos = marker.getLatLng();
                            updateLocationFromMarker($container, questionId, pos.lat, pos.lng);
                        });

                        $mapDiv.data('map-initialized', true);
                        $mapDiv.data('map', map);
                        $mapDiv.data('marker', marker);

                        setTimeout(function () { map.invalidateSize(); }, 100);
                    }, 100);
                }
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

            // ========== CHECKBOX/TOGGLE EVENTS ==========
            $(document).on('change', '.checkbox-input', function () {
                var $container = $(this).closest('.response-checkbox');
                var questionId = $container.data('question-id');
                var checked = $(this).is(':checked');

                // Update toggle label
                $container.find('.toggle-label').text(checked ? app.localize('Yes') : app.localize('No'));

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
                        var base64Data = e.target.result;
                        var isImage = file.type.startsWith('image/');
                        var isVideo = file.type.startsWith('video/');

                        var preview = '';
                        if (isImage) {
                            preview = '<img src="' + base64Data + '" class="media-thumb">';
                        } else if (isVideo) {
                            preview = '<video src="' + base64Data + '" class="media-thumb"></video>';
                        } else {
                            preview = '<div class="media-file-thumb"><i class="fas fa-file"></i></div>';
                        }

                        var $item = $('<div class="media-grid-item" data-filename="' + escapeHtml(file.name) + '">' +
                            preview +
                            '<span class="media-uploading-badge"><i class="fas fa-spinner fa-spin"></i></span>' +
                            '<button type="button" class="media-grid-remove"><i class="fas fa-times"></i></button>' +
                            '</div>');
                        $grid.append($item);

                        // Upload to Azure Blob
                        uploadImageToBlob(base64Data, questionId, 'media', function (url) {
                            if (url) {
                                responses[questionId].media.push({
                                    name: file.name,
                                    type: file.type,
                                    data: url
                                });
                                $item.find('.media-uploading-badge').remove();
                                if (isImage) {
                                    $item.find('.media-thumb').attr('src', url);
                                }
                                $container.closest('.question-card').addClass('answered');
                                updateProgress();
                                saveResponse(questionId);
                            } else {
                                $item.remove();
                            }
                        });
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
                var base64Data = fabricCanvas.toDataURL();
                var jsonData = fabricCanvas.toJSON();

                // Upload annotated image to Azure Blob
                uploadImageToBlob(base64Data, questionId, 'annotation', function (url) {
                    responses[questionId] = {
                        value: url,
                        json: jsonData,
                        type: 'annotation'
                    };
                    $container.closest('.question-card').addClass('answered');
                    updateProgress();
                    saveResponse(questionId);
                });
            }
        }

        // Update location from map marker click/drag
        function updateLocationFromMarker($container, questionId, lat, lng) {
            $container.find('.location-lat').text(lat.toFixed(6));
            $container.find('.location-lng').text(lng.toFixed(6));
            $container.find('.location-info').show();

            responses[questionId] = {
                value: { lat: lat, lng: lng },
                type: 'location'
            };

            reverseGeocode(lat, lng, function (address) {
                $container.find('.location-address').text(address);
                responses[questionId].address = address;
                saveResponse(questionId);
            });

            $container.closest('.question-card').addClass('answered');
            updateProgress();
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
