(function () {
    // Compress/resize image before upload to avoid server size limits
    // Returns compressed base64 via callback
    function compressImage(base64Data, maxWidth, maxHeight, quality, callback) {
        var img = new Image();
        img.onload = function () {
            var width = img.width;
            var height = img.height;

            // Only resize if larger than max dimensions
            if (width > maxWidth || height > maxHeight) {
                var ratio = Math.min(maxWidth / width, maxHeight / height);
                width = Math.round(width * ratio);
                height = Math.round(height * ratio);
            }

            var canvas = document.createElement('canvas');
            canvas.width = width;
            canvas.height = height;
            var ctx = canvas.getContext('2d');
            ctx.drawImage(img, 0, 0, width, height);

            // Compress as JPEG
            var compressed = canvas.toDataURL('image/jpeg', quality);
            callback(compressed);
        };
        img.onerror = function () {
            // If compression fails, use original
            callback(base64Data);
        };
        img.src = base64Data;
    }

    $(function () {
        var _checklistDetailsService = abp.services.app.checklistDetails;

        // State
        var checklistData = {
            settings: {
                addNote: true,
                attachMedia: true,
                createAction: true,
                defaultRequired: false,
                completionScreen: true,
                scoringEnabled: false
            },
            reportSettings: {
                sections: {
                    header: true,
                    titlePageInfo: true,
                    summary: true,
                    questionsAnswers: true,
                    flaggedItems: true,
                    actions: true,
                    mediaGallery: true,
                    signatures: true,
                    score: true
                },
                sectionOrder: ['header', 'titlePageInfo', 'summary', 'questionsAnswers', 'flaggedItems', 'actions', 'mediaGallery', 'signatures', 'score'],
                branding: {
                    logoUrl: '',
                    primaryColor: '#6366f1',
                    secondaryColor: '#1e293b'
                },
                format: {
                    pageSize: 'A4',
                    orientation: 'portrait',
                    includePageNumbers: true,
                    includeFooter: true
                }
            },
            titles: [] // Pages > Items (mixed questions and sections)
        };

        // Current active step (1 = Build, 2 = Report, 3 = Access)
        var currentStep = 1;

        // Insert line template reference
        var insertLineTemplate = document.getElementById('insertLineTemplate');
        var undoStack = [];
        var redoStack = [];
        var pageCounter = 0;
        var sectionCounter = 0;
        var questionCounter = 0;
        var optionCounter = 0;
        var conditionCounter = 0;

        // Preset response options for different multiple choice types (using localized text)
        var presetOptions = {
            'yesno': [
                { text: app.localize('Yes'), color: '#28a745', score: 1, flagged: false },
                { text: app.localize('No'), color: '#dc3545', score: 0, flagged: true }
            ],
            'yesnona': [
                { text: app.localize('Yes'), color: '#28a745', score: 1, flagged: false },
                { text: app.localize('No'), color: '#dc3545', score: 0, flagged: true },
                { text: app.localize('NA'), color: '#6c757d', score: null, flagged: false }
            ],
            'safeunsafe': [
                { text: app.localize('Safe'), color: '#28a745', score: 1, flagged: false },
                { text: app.localize('Unsafe'), color: '#dc3545', score: 0, flagged: true },
                { text: app.localize('NA'), color: '#6c757d', score: null, flagged: false }
            ],
            'passfail': [
                { text: app.localize('Pass'), color: '#28a745', score: 1, flagged: false },
                { text: app.localize('Fail'), color: '#dc3545', score: 0, flagged: true },
                { text: app.localize('NA'), color: '#6c757d', score: null, flagged: false }
            ],
            'compliant': [
                { text: app.localize('Compliant'), color: '#28a745', score: 1, flagged: false },
                { text: app.localize('NonCompliant'), color: '#dc3545', score: 0, flagged: true },
                { text: app.localize('NA'), color: '#6c757d', score: null, flagged: false }
            ]
        };

        // Title page field configurations (all text is now localized)
        var titlePageFields = {
            'site': { icon: 'fa-building', label: app.localize('Site'), hint: app.localize('SiteHint') },
            'inspectiondate': { icon: 'fa-calendar-check', label: app.localize('InspectionDate'), hint: app.localize('InspectionDateHint') },
            'person': { icon: 'fa-user', label: app.localize('Person'), hint: app.localize('PersonHint') },
            'inspectionlocation': { icon: 'fa-map-marker-alt', label: app.localize('InspectionLocation'), hint: app.localize('InspectionLocationHint') },
            'documentnumber': { icon: 'fa-hashtag', label: app.localize('DocumentNumber'), hint: app.localize('DocumentNumberHint') },
            'asset': { icon: 'fa-box', label: app.localize('Asset'), hint: app.localize('AssetHint') },
            'company': { icon: 'fa-briefcase', label: app.localize('Company'), hint: app.localize('CompanyHint') }
        };

        // DOM References
        var $pagesContainer = $('#pagesContainer');
        var $previewContent = $('#previewContent');

        // Templates
        var pageTemplate = document.getElementById('pageTemplate');
        var sectionTemplate = document.getElementById('sectionTemplate');
        var questionTemplate = document.getElementById('questionTemplate');
        var optionTemplate = document.getElementById('optionTemplate');
        var logicConditionTemplate = document.getElementById('logicConditionTemplate');
        var titlePageQuestionTemplate = document.getElementById('titlePageQuestionTemplate');

        // AI Modal Manager
        var _aiGenerateModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Inspections/AIGenerateChecklistModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_AIGenerateChecklistModal.js',
            modalClass: 'AIGenerateChecklistModal'
        });

        // Initialize
        function init() {
            console.log('ChecklistVisualBuilder: init() started');
            try {
                console.log('ChecklistVisualBuilder: loadExistingData()');
                loadExistingData();
                console.log('ChecklistVisualBuilder: bindEvents()');
                bindEvents();
                console.log('ChecklistVisualBuilder: initSidebarDragDrop()');
                initSidebarDragDrop();
                console.log('ChecklistVisualBuilder: updatePreview()');
                updatePreview();
                console.log('ChecklistVisualBuilder: updateUndoRedoButtons()');
                updateUndoRedoButtons();
                console.log('ChecklistVisualBuilder: init() completed successfully');
            } catch (e) {
                console.error('ChecklistVisualBuilder: Error during init()', e);
            }
        }

        // Load existing checklist data if editing
        function loadExistingData() {
            var existingJson = $('#ExistingJsonData').val();
            if (existingJson) {
                try {
                    var parsed = JSON.parse(existingJson);
                    if (parsed && parsed.titles) {
                        checklistData = parsed;
                        // Ensure settings exist with defaults
                        if (!checklistData.settings) {
                            checklistData.settings = {
                                addNote: true,
                                attachMedia: true,
                                createAction: true,
                                defaultRequired: false,
                                completionScreen: true,
                                scoringEnabled: false
                            };
                        }
                        // Ensure reportSettings exist with defaults
                        if (!checklistData.reportSettings) {
                            checklistData.reportSettings = {
                                sections: {
                                    header: true,
                                    titlePageInfo: true,
                                    summary: true,
                                    questionsAnswers: true,
                                    flaggedItems: true,
                                    actions: true,
                                    mediaGallery: true,
                                    signatures: true,
                                    score: true
                                },
                                sectionOrder: ['header', 'titlePageInfo', 'summary', 'questionsAnswers', 'flaggedItems', 'actions', 'mediaGallery', 'signatures', 'score'],
                                branding: {
                                    logoUrl: '',
                                    primaryColor: '#6366f1',
                                    secondaryColor: '#1e293b'
                                },
                                format: {
                                    pageSize: 'A4',
                                    orientation: 'portrait',
                                    includePageNumbers: true,
                                    includeFooter: true
                                }
                            };
                        }
                        renderChecklistFromData();
                        // Load settings into UI
                        loadSettingsToUI();
                        return;
                    }
                } catch (e) {
                    console.error('Error parsing existing JSON:', e);
                }
            }
            // If no existing data, add a default title page and inspection page
            addTitlePage();
            addPage();
        }

        // Render checklist from loaded data
        function renderChecklistFromData() {
            $pagesContainer.empty();

            checklistData.titles.forEach(function (page, pageIndex) {
                var isTitlePage = page.isTitlePage || false;
                var $page = createPageElement(page.title || (isTitlePage ? app.localize('TitlePage') : app.localize('UntitledPage')), pageIndex, isTitlePage);
                $pagesContainer.append($page);

                // Set page description if available
                if (page.description) {
                    $page.find('.page-description-input').val(page.description);
                }

                // Get the items container (prefer new structure, fall back to old)
                var $itemsContainer = $page.find('.page-items-container');
                if ($itemsContainer.length === 0) {
                    $itemsContainer = $page.find('.sections-container');
                }

                // Check for new items structure first
                if (page.items && page.items.length > 0) {
                    page.items.forEach(function (item, itemIndex) {
                        if (item.type === 'section' || item.subtitle !== undefined) {
                            // It's a section
                            renderSection($itemsContainer, item, itemIndex);
                        } else {
                            // It's a standalone question
                            var $question = renderQuestion(item, itemIndex);
                            $itemsContainer.append($question);

                            // Initialize sortable for options list
                            var $optionsList = $question.find('.options-list');
                            if ($optionsList.length > 0) {
                                initSortable($optionsList[0], 'option');
                            }
                        }
                    });
                }
                // Fall back to old subtitles structure
                else if (page.subtitles && page.subtitles.length > 0) {
                    page.subtitles.forEach(function (section, sectionIndex) {
                        renderSection($itemsContainer, section, sectionIndex);
                    });
                }

                initSortable($itemsContainer[0], 'section');
            });

            // Initialize pages sortable
            initSortable($pagesContainer[0], 'page');
            updatePreview();
        }

        // Render a section element with its questions
        function renderSection($container, section, sectionIndex) {
            var $section = createSectionElement(section.subtitle || '', sectionIndex, section.isRepeat || false);
            $container.append($section);

            var $questionsContainer = $section.find('.section-questions');

            if (section.questions && section.questions.length > 0) {
                section.questions.forEach(function (question, questionIndex) {
                    var $question = renderQuestion(question, questionIndex);
                    $questionsContainer.append($question);

                    // Initialize sortable for options list
                    var $optionsList = $question.find('.options-list');
                    if ($optionsList.length > 0) {
                        initSortable($optionsList[0], 'option');
                    }
                });
            }

            initSortable($questionsContainer[0], 'question');
        }

        // Render a question element
        function renderQuestion(question, questionIndex) {
            var $question;
            if (question.isTitleField) {
                $question = createTitlePageQuestionElement(
                    question.responseType,
                    question.question || '',
                    question.required || false,
                    questionIndex
                );
            } else {
                $question = createQuestionElement(
                    question.question || '',
                    question.responseType || 'yesnona',
                    question.required || false,
                    question.options || null,
                    question.settings || null,
                    question.logic || null,
                    questionIndex
                );
            }
            return $question;
        }

        // Create page element
        function createPageElement(title, index, isTitlePage) {
            var $page = $(pageTemplate.content.cloneNode(true));
            var $pageDiv = $page.find('.checklist-page');

            $pageDiv.attr('data-page-index', index !== undefined ? index : pageCounter++);
            $pageDiv.attr('data-is-title-page', isTitlePage ? 'true' : 'false');
            $pageDiv.find('.page-title-input').val(title || app.localize('UntitledPage'));

            if (isTitlePage) {
                $pageDiv.addClass('title-page');
            }

            return $pageDiv;
        }

        // Create section element
        function createSectionElement(title, index, isRepeat) {
            var $section = $(sectionTemplate.content.cloneNode(true));
            var $sectionDiv = $section.find('.checklist-section');

            $sectionDiv.attr('data-section-index', index !== undefined ? index : sectionCounter++);
            $sectionDiv.attr('data-is-repeat', isRepeat ? 'true' : 'false');
            $sectionDiv.find('.section-title-input').val(title || '');

            if (isRepeat) {
                // Use css() instead of show() since element is not yet in DOM
                $sectionDiv.find('.repeat-badge').css('display', 'inline-block');
            }

            return $sectionDiv;
        }

        // Create question element
        function createQuestionElement(questionText, responseType, required, options, settings, logic, index) {
            var $question = $(questionTemplate.content.cloneNode(true));
            var $questionDiv = $question.find('.checklist-question');

            $questionDiv.attr('data-question-index', index !== undefined ? index : questionCounter++);
            $questionDiv.find('.question-text-input').val(questionText || '');
            $questionDiv.find('.response-type-select').val(responseType || 'yesnona');
            $questionDiv.find('.question-required').prop('checked', required || false);

            // Show appropriate settings container based on type
            updateQuestionTypeUI($questionDiv, responseType, options, settings);

            // Apply logic conditions if present
            if (logic && logic.length > 0) {
                $questionDiv.attr('data-has-logic', 'true');
                $questionDiv.find('.logic-btn').addClass('active');
            }

            return $questionDiv;
        }

        // Create title page question element
        function createTitlePageQuestionElement(type, customLabel, required, index) {
            var $question = $(titlePageQuestionTemplate.content.cloneNode(true));
            var $questionDiv = $question.find('.checklist-question');
            var config = titlePageFields[type] || {};

            $questionDiv.attr('data-question-index', index !== undefined ? index : questionCounter++);
            $questionDiv.attr('data-response-type', type);
            $questionDiv.find('.title-field-icon').html('<i class="fas ' + config.icon + '"></i>');
            $questionDiv.find('.question-text-input').val(customLabel || config.label);
            $questionDiv.find('.question-text-input').attr('placeholder', config.label);
            $questionDiv.find('.title-field-hint').text(config.hint || '');
            $questionDiv.find('.question-required').prop('checked', required || false);

            return $questionDiv;
        }

        // Update question UI based on response type
        // Note: Using css('display', ...) instead of show()/hide() because element may not be in DOM yet
        function updateQuestionTypeUI($question, type, options, settings) {
            // Hide all type-specific containers first
            $question.find('.response-options-container').css('display', 'none');
            $question.find('.number-settings-container').css('display', 'none');
            $question.find('.slider-settings-container').css('display', 'none');
            $question.find('.annotation-settings-container').css('display', 'none');
            $question.find('.instruction-settings-container').css('display', 'none');

            var $optionsContainer = $question.find('.response-options-container');
            var $optionsList = $optionsContainer.find('.options-list');
            var $optionsHeader = $optionsContainer.find('.response-options-header');
            var $optionsBody = $optionsContainer.find('.response-options-body');

            // Handle based on type
            switch (type) {
                case 'multiplechoice':
                    $optionsList.empty();
                    if (options && options.length > 0) {
                        options.forEach(function (opt) {
                            addOptionToList($optionsList, opt.text, opt.color, opt.score, opt.flagged);
                        });
                    } else {
                        // Default custom options
                        addOptionToList($optionsList, app.localize('Option') + ' 1', '#28a745', 1, false);
                        addOptionToList($optionsList, app.localize('Option') + ' 2', '#dc3545', 0, false);
                    }
                    $optionsContainer.css('display', 'block');
                    // Update options count badge
                    updateOptionsCount($question);
                    // Start collapsed by default
                    $optionsHeader.addClass('collapsed');
                    $optionsBody.css('display', 'none');
                    initSortable($optionsList[0], 'option');
                    break;

                case 'yesno':
                case 'yesnona':
                case 'safeunsafe':
                case 'passfail':
                case 'compliant':
                    $optionsList.empty();
                    var preset = presetOptions[type] || presetOptions['yesnona'];
                    preset.forEach(function (opt) {
                        addOptionToList($optionsList, opt.text, opt.color, opt.score, opt.flagged);
                    });
                    $optionsContainer.css('display', 'block');
                    // Update options count badge
                    updateOptionsCount($question);
                    // Start collapsed by default
                    $optionsHeader.addClass('collapsed');
                    $optionsBody.css('display', 'none');
                    break;

                case 'number':
                    var $numberSettings = $question.find('.number-settings-container');
                    if (settings) {
                        $numberSettings.find('.number-unit').val(settings.unit || '');
                        $numberSettings.find('.number-min').val(settings.min || '');
                        $numberSettings.find('.number-max').val(settings.max || '');
                    }
                    $numberSettings.css('display', 'block');
                    break;

                case 'slider':
                    var $sliderSettings = $question.find('.slider-settings-container');
                    if (settings) {
                        $sliderSettings.find('.slider-min').val(settings.min || 0);
                        $sliderSettings.find('.slider-max').val(settings.max || 100);
                        $sliderSettings.find('.slider-step').val(settings.step || 1);
                        $sliderSettings.find('.slider-unit').val(settings.unit || '%');
                    }
                    $sliderSettings.css('display', 'block');
                    break;

                case 'annotation':
                    $question.find('.annotation-settings-container').css('display', 'block');
                    break;

                case 'instruction':
                    var $instructionSettings = $question.find('.instruction-settings-container');
                    if (settings && settings.instructionText) {
                        $instructionSettings.find('.instruction-text').val(settings.instructionText);
                    }
                    $instructionSettings.css('display', 'block');
                    break;
            }

            // Update response type icon
            updateResponseTypeIcon($question, type);
        }

        // Update the response type icon next to select
        function updateResponseTypeIcon($question, type) {
            var iconMap = {
                'multiplechoice': 'fa-check-circle text-success',
                'yesno': 'fa-check-circle text-success',
                'yesnona': 'fa-check-circle text-success',
                'safeunsafe': 'fa-shield-alt text-warning',
                'passfail': 'fa-clipboard-check text-info',
                'compliant': 'fa-gavel text-primary',
                'text': 'fa-font text-info',
                'number': 'fa-calculator text-warning',
                'checkbox': 'fa-check-square text-primary',
                'datetime': 'fa-clock text-danger',
                'slider': 'fa-sliders-h text-info',
                'media': 'fa-camera text-secondary',
                'annotation': 'fa-pencil-alt text-warning',
                'signature': 'fa-signature text-dark',
                'location': 'fa-location-arrow text-danger',
                'instruction': 'fa-info-circle text-muted'
            };
            var iconClass = iconMap[type] || 'fa-question-circle';
            $question.find('.response-type-icon').html('<i class="fas ' + iconClass + '"></i>');
        }

        // Add option to multiple choice list
        function addOptionToList($optionsList, text, color, score, flagged) {
            var $option = $(optionTemplate.content.cloneNode(true));
            var $optionDiv = $option.find('.choice-option');

            $optionDiv.attr('data-option-index', optionCounter++);
            $optionDiv.find('.option-text-input').val(text || '');
            $optionDiv.find('.option-color').val(color || '#28a745');
            $optionDiv.find('.option-score').val(score !== null && score !== undefined ? score : '');
            $optionDiv.find('.option-flagged').prop('checked', flagged || false);

            // Apply color styling
            $optionDiv.css('border-left-color', color || '#28a745');

            $optionsList.append($optionDiv);
        }

        // Update options count badge
        function updateOptionsCount($question) {
            var count = $question.find('.choice-option').length;
            $question.find('.response-options-count').text(count);
        }

        // Create insert line element
        function createInsertLine(position) {
            if (!insertLineTemplate) return $();
            var $insertLine = $(insertLineTemplate.content.cloneNode(true));
            var $insertLineDiv = $insertLine.find('.insert-line');
            $insertLineDiv.attr('data-insert-position', position);
            return $insertLineDiv;
        }

        // Add insert lines to a container
        function addInsertLinesToContainer($container, containerType) {
            // Remove existing insert lines
            $container.find('.insert-line').remove();

            // Add insert line at the beginning
            var $topInsertLine = createInsertLine('top');
            $container.prepend($topInsertLine);

            // Add insert lines after each item
            $container.children('.checklist-question, .checklist-section').each(function (index) {
                var $item = $(this);
                var $insertLine = createInsertLine(index);
                $item.after($insertLine);
            });
        }

        // Insert question at specific position
        function insertQuestionAtPosition($container, position, type) {
            saveState();
            type = type || 'yesnona';
            var $question = createQuestionElement('', type, false);

            // Find the position to insert
            var $items = $container.children('.checklist-question, .checklist-section');
            if (position === 'top' || position === 0 || $items.length === 0) {
                $container.prepend($question);
            } else if (position >= $items.length) {
                $container.append($question);
            } else {
                $items.eq(position).before($question);
            }

            // Initialize sortable for options list
            var $optionsList = $question.find('.options-list');
            if ($optionsList.length > 0) {
                initSortable($optionsList[0], 'option');
            }

            // Focus on the question input
            $question.find('.question-text-input').focus();

            updatePreview();
            updateDataFromDOM();
        }

        // Insert section at specific position
        function insertSectionAtPosition($container, position) {
            saveState();
            var $section = createSectionElement('', null, false);

            // Find the position to insert
            var $items = $container.children('.checklist-question, .checklist-section');
            if (position === 'top' || position === 0 || $items.length === 0) {
                $container.prepend($section);
            } else if (position >= $items.length) {
                $container.append($section);
            } else {
                $items.eq(position).before($section);
            }

            // Initialize sortable for questions in section
            var $questionsContainer = $section.find('.section-questions');
            initSortable($questionsContainer[0], 'question');

            // Add default question to section
            addQuestionToSection($section);

            updatePreview();
            updateDataFromDOM();
        }

        // Add title page
        function addTitlePage() {
            saveState();
            var $page = createPageElement(app.localize('TitlePage'), null, true);
            $pagesContainer.prepend($page);

            // Initialize sortable for items container
            var $itemsContainer = $page.find('.page-items-container');
            if ($itemsContainer.length === 0) {
                $itemsContainer = $page.find('.sections-container');
            }
            initSortable($itemsContainer[0], 'section');

            // Add default section with title page fields
            var $section = createSectionElement('', null, false);
            $itemsContainer.append($section);

            // Add default title page fields
            var $questionsContainer = $section.find('.section-questions');
            $questionsContainer.append(createTitlePageQuestionElement('site', '', false));
            $questionsContainer.append(createTitlePageQuestionElement('inspectiondate', '', true));
            $questionsContainer.append(createTitlePageQuestionElement('person', '', true));

            initSortable($questionsContainer[0], 'question');

            updatePreview();
            updateDataFromDOM();
        }

        // Add new page
        function addPage() {
            saveState();
            var $page = createPageElement(app.localize('UntitledPage'), null, false);
            $pagesContainer.append($page);

            // Initialize sortable for items container
            var $itemsContainer = $page.find('.page-items-container');
            if ($itemsContainer.length === 0) {
                $itemsContainer = $page.find('.sections-container');
            }
            initSortable($itemsContainer[0], 'section');

            // Add default section with a question
            addSectionToPage($page);

            updatePreview();
            updateDataFromDOM();
        }

        // Add section to page
        function addSectionToPage($page) {
            saveState();
            var $section = createSectionElement('', null, false);
            var $itemsContainer = $page.find('.page-items-container');
            if ($itemsContainer.length === 0) {
                $itemsContainer = $page.find('.sections-container');
            }
            $itemsContainer.append($section);

            // Initialize sortable for questions
            var $questionsContainer = $section.find('.section-questions');
            initSortable($questionsContainer[0], 'question');

            // Add default question to section
            addQuestionToSection($section);

            updatePreview();
            updateDataFromDOM();
        }

        // Add repeat section to page
        function addRepeatSectionToPage($page) {
            saveState();
            var $section = createSectionElement(app.localize('RepeatSection'), null, true);
            var $itemsContainer = $page.find('.page-items-container');
            if ($itemsContainer.length === 0) {
                $itemsContainer = $page.find('.sections-container');
            }
            $itemsContainer.append($section);

            // Initialize sortable for questions
            var $questionsContainer = $section.find('.section-questions');
            initSortable($questionsContainer[0], 'question');

            // Add default question to section
            addQuestionToSection($section);

            updatePreview();
            updateDataFromDOM();
        }

        // Add question to page (finds or creates default section)
        function addQuestionToPage($page, type) {
            saveState();

            // Find or create a default section
            var $itemsContainer = $page.find('.page-items-container');
            if ($itemsContainer.length === 0) {
                $itemsContainer = $page.find('.sections-container');
            }
            var $defaultSection = $itemsContainer.find('.checklist-section').last();

            if ($defaultSection.length === 0) {
                $defaultSection = createSectionElement('', null, false);
                $itemsContainer.append($defaultSection);
                initSortable($defaultSection.find('.section-questions')[0], 'question');
            }

            addQuestionToSection($defaultSection, type);
        }

        // Add question to section
        function addQuestionToSection($section, type) {
            type = type || 'yesnona';
            var $question;

            // Check if this is a title page field
            if (titlePageFields[type]) {
                $question = createTitlePageQuestionElement(type, '', false);
            } else {
                $question = createQuestionElement('', type, false);
            }

            var $questionsContainer = $section.find('.section-questions');
            $questionsContainer.append($question);

            // Initialize sortable for options list (now that element is in DOM)
            var $optionsList = $question.find('.options-list');
            if ($optionsList.length > 0) {
                initSortable($optionsList[0], 'option');
            }

            // Focus on the question input
            $question.find('.question-text-input').focus();

            updatePreview();
            updateDataFromDOM();
        }

        // Duplicate page
        function duplicatePage($page) {
            saveState();
            var $clone = $page.clone(true);
            $clone.attr('data-page-index', pageCounter++);
            $clone.find('[data-section-index]').each(function () {
                $(this).attr('data-section-index', sectionCounter++);
            });
            $clone.find('[data-question-index]').each(function () {
                $(this).attr('data-question-index', questionCounter++);
            });
            $clone.find('[data-option-index]').each(function () {
                $(this).attr('data-option-index', optionCounter++);
            });
            $page.after($clone);

            // Re-initialize sortables
            var $cloneItemsContainer = $clone.find('.page-items-container');
            if ($cloneItemsContainer.length === 0) {
                $cloneItemsContainer = $clone.find('.sections-container');
            }
            initSortable($cloneItemsContainer[0], 'section');
            $clone.find('.section-questions').each(function () {
                initSortable(this, 'question');
            });
            $clone.find('.options-list').each(function () {
                initSortable(this, 'option');
            });

            updatePreview();
            updateDataFromDOM();
        }

        // Duplicate section
        function duplicateSection($section) {
            saveState();
            var $clone = $section.clone(true);
            $clone.attr('data-section-index', sectionCounter++);
            $clone.find('[data-question-index]').each(function () {
                $(this).attr('data-question-index', questionCounter++);
            });
            $clone.find('[data-option-index]').each(function () {
                $(this).attr('data-option-index', optionCounter++);
            });
            $section.after($clone);

            // Re-initialize sortables
            initSortable($clone.find('.section-questions')[0], 'question');
            $clone.find('.options-list').each(function () {
                initSortable(this, 'option');
            });

            updatePreview();
            updateDataFromDOM();
        }

        // Toggle section repeat
        function toggleSectionRepeat($section) {
            saveState();
            var isRepeat = $section.attr('data-is-repeat') === 'true';
            $section.attr('data-is-repeat', !isRepeat ? 'true' : 'false');
            $section.find('.repeat-badge').toggle(!isRepeat);
            updateDataFromDOM();
        }

        // Initialize Sortable.js for drag and drop
        function initSortable(container, type) {
            if (!container) return;
            // Skip if element is not in the DOM yet (prevents SortableJS errors)
            if (!document.body.contains(container)) return;

            var config = {
                group: type + 's',
                animation: 150,
                ghostClass: 'sortable-ghost',
                chosenClass: 'sortable-chosen',
                dragClass: 'sortable-drag',
                onEnd: function () {
                    saveState();
                    updateDataFromDOM();
                    updatePreview();
                }
            };

            // Set handle based on type
            if (type === 'question' || type === 'section') {
                config.handle = '.' + type + '-drag-handle';
            } else if (type === 'option') {
                config.handle = '.option-drag-handle';
            } else if (type === 'page') {
                config.handle = '.page-header';
            }

            new Sortable(container, config);

            // For question containers (section-questions), also set up native HTML5 drop handlers
            // These work alongside SortableJS to handle drops from the sidebar
            if (type === 'question') {
                setupSidebarDropHandler(container);
            }
        }

        // Set up native HTML5 drop handler for sidebar items on a container
        function setupSidebarDropHandler(container) {
            var $container = $(container);

            // Remove any existing handlers to prevent duplicates
            $container.off('dragover.sidebar dragleave.sidebar drop.sidebar');

            $container.on('dragover.sidebar', function (e) {
                // Only activate for sidebar drags (SortableJS handles internal drags)
                if (e.originalEvent.dataTransfer.types.indexOf('text/plain') !== -1) {
                    e.preventDefault();
                    e.stopPropagation();
                    $(this).addClass('drop-zone-active');
                }
            });

            $container.on('dragleave.sidebar', function (e) {
                // Check if we're leaving to a child element
                var rect = this.getBoundingClientRect();
                var x = e.originalEvent.clientX;
                var y = e.originalEvent.clientY;
                if (x < rect.left || x >= rect.right || y < rect.top || y >= rect.bottom) {
                    $(this).removeClass('drop-zone-active');
                }
            });

            $container.on('drop.sidebar', function (e) {
                e.preventDefault();
                e.stopPropagation();
                $(this).removeClass('drop-zone-active');

                try {
                    var dataStr = e.originalEvent.dataTransfer.getData('text/plain');
                    if (dataStr) {
                        var data = JSON.parse(dataStr);
                        if (data && data.type) {
                            var $section = $(this).closest('.checklist-section');
                            addQuestionToSection($section, data.type);
                        }
                    }
                } catch (ex) {
                    // Not a sidebar drop, ignore (might be SortableJS internal)
                }
            });
        }

        // Initialize sidebar drag and drop
        function initSidebarDragDrop() {
            console.log('ChecklistVisualBuilder: initSidebarDragDrop() started');
            console.log('ChecklistVisualBuilder: response-type-item count:', $('.response-type-item').length);
            $('.response-type-item').each(function () {
                var $item = $(this);
                $item.on('dragstart', function (e) {
                    e.originalEvent.dataTransfer.setData('text/plain', JSON.stringify({
                        type: $item.data('type'),
                        titleOnly: $item.data('title-only') || false
                    }));
                    e.originalEvent.dataTransfer.effectAllowed = 'copy';
                    $item.addClass('dragging');

                    // Add visual feedback to all drop zones
                    setTimeout(function() {
                        $('.section-questions').addClass('drop-zone-hint');
                    }, 0);
                });
                $item.on('dragend', function () {
                    $item.removeClass('dragging');
                    // Remove visual feedback from all drop zones
                    $('.section-questions').removeClass('drop-zone-hint drop-zone-active');
                });
            });

            // Also allow click to add
            $('.response-type-item').on('click', function () {
                console.log('ChecklistVisualBuilder: response-type-item clicked');
                var type = $(this).data('type');
                var titleOnly = $(this).data('title-only');
                console.log('ChecklistVisualBuilder: type=' + type + ', titleOnly=' + titleOnly);

                var $activePage;
                if (titleOnly) {
                    // Add to title page
                    $activePage = $pagesContainer.find('.checklist-page[data-is-title-page="true"]').first();
                    if ($activePage.length === 0) {
                        addTitlePage();
                        $activePage = $pagesContainer.find('.checklist-page[data-is-title-page="true"]').first();
                    }
                } else {
                    $activePage = $pagesContainer.find('.checklist-page[data-is-title-page="false"]').last();
                    if ($activePage.length === 0) {
                        addPage();
                        $activePage = $pagesContainer.find('.checklist-page[data-is-title-page="false"]').last();
                    }
                }

                addQuestionToPage($activePage, type);
            });

            // Note: Drop zone handlers are now set up directly on each .section-questions
            // container via setupSidebarDropHandler() called from initSortable()
        }

        // Update checklistData from DOM
        function updateDataFromDOM() {
            // Sync settings from templateSettings object
            checklistData.settings = {
                addNote: templateSettings.addNote,
                attachMedia: templateSettings.attachMedia,
                createAction: templateSettings.createAction,
                defaultRequired: templateSettings.defaultRequired,
                completionScreen: templateSettings.completionScreen,
                scoringEnabled: templateSettings.scoringEnabled
            };

            checklistData.titles = [];

            $pagesContainer.find('.checklist-page').each(function () {
                var $page = $(this);
                var isTitlePage = $page.attr('data-is-title-page') === 'true';

                var pageData = {
                    id: $page.attr('data-page-id') || generateGuid(),
                    title: $page.find('.page-title-input').first().val(),
                    description: $page.find('.page-description-input').val() || '',
                    isTitlePage: isTitlePage,
                    items: [], // New mixed items array (questions and sections)
                    subtitles: [] // Keep for backward compatibility
                };

                // Get the items container (new structure) or sections container (old structure)
                var $itemsContainer = $page.find('.page-items-container');
                if ($itemsContainer.length === 0) {
                    $itemsContainer = $page.find('.sections-container');
                }

                // Process items in order (can be questions or sections)
                $itemsContainer.children('.checklist-question, .checklist-section').each(function () {
                    var $item = $(this);

                    if ($item.hasClass('checklist-section')) {
                        // It's a section
                        var sectionData = {
                            type: 'section',
                            id: $item.attr('data-section-id') || generateGuid(),
                            subtitle: $item.find('.section-title-input').val(),
                            isRepeat: $item.attr('data-is-repeat') === 'true',
                            questions: []
                        };

                        $item.find('.checklist-question').each(function () {
                            sectionData.questions.push(extractQuestionData($(this)));
                        });

                        pageData.items.push(sectionData);
                        pageData.subtitles.push(sectionData); // Backward compatibility
                    } else {
                        // It's a standalone question
                        var questionData = extractQuestionData($item);
                        questionData.type = 'question';
                        pageData.items.push(questionData);
                    }
                });

                // Also check old structure (sections-container) if items is empty
                if (pageData.items.length === 0) {
                    $page.find('.checklist-section').each(function () {
                        var $section = $(this);
                        var sectionData = {
                            type: 'section',
                            id: $section.attr('data-section-id') || generateGuid(),
                            subtitle: $section.find('.section-title-input').val(),
                            isRepeat: $section.attr('data-is-repeat') === 'true',
                            questions: []
                        };

                        $section.find('.checklist-question').each(function () {
                            sectionData.questions.push(extractQuestionData($(this)));
                        });

                        pageData.items.push(sectionData);
                        pageData.subtitles.push(sectionData);
                    });
                }

                checklistData.titles.push(pageData);
            });
        }

        // Extract question data from a question element
        function extractQuestionData($question) {
            var isTitleField = $question.hasClass('title-page-question');
            var responseType = isTitleField
                ? $question.attr('data-response-type')
                : $question.find('.response-type-select').val();

            var questionData = {
                id: $question.attr('data-question-id') || generateGuid(),
                question: $question.find('.question-text-input').val(),
                responseType: responseType,
                required: $question.find('.question-required').is(':checked'),
                isTitleField: isTitleField,
                // Note/Media/Action button states
                noteEnabled: $question.find('.add-note-btn').hasClass('active'),
                mediaEnabled: $question.find('.add-media-btn').hasClass('active'),
                actionEnabled: $question.find('.add-action-btn').hasClass('active'),
                options: [],
                settings: {},
                logic: []
            };

            // Collect options for multiple choice types
            if (isMultipleChoiceType(responseType)) {
                $question.find('.choice-option').each(function () {
                    var $opt = $(this);
                    questionData.options.push({
                        text: $opt.find('.option-text-input').val(),
                        color: $opt.find('.option-color').val(),
                        score: $opt.find('.option-score').val() ? parseFloat($opt.find('.option-score').val()) : null,
                        flagged: $opt.find('.option-flagged').is(':checked')
                    });
                });
            }

            // Collect settings based on type
            if (responseType === 'number') {
                questionData.settings = {
                    unit: $question.find('.number-unit').val(),
                    min: $question.find('.number-min').val() ? parseFloat($question.find('.number-min').val()) : null,
                    max: $question.find('.number-max').val() ? parseFloat($question.find('.number-max').val()) : null
                };
            } else if (responseType === 'slider') {
                questionData.settings = {
                    min: parseFloat($question.find('.slider-min').val()) || 0,
                    max: parseFloat($question.find('.slider-max').val()) || 100,
                    step: parseFloat($question.find('.slider-step').val()) || 1,
                    unit: $question.find('.slider-unit').val() || '%'
                };
            } else if (responseType === 'instruction') {
                questionData.settings = {
                    instructionText: $question.find('.instruction-text').val()
                };
            }

            // Collect logic conditions
            $question.find('.logic-condition').each(function () {
                var $cond = $(this);
                questionData.logic.push({
                    questionId: $cond.find('.condition-question-select').val(),
                    operator: $cond.find('.condition-operator-select').val(),
                    value: $cond.find('.condition-value').val(),
                    action: $cond.find('.condition-action-select').val()
                });
            });

            return questionData;
        }

        // Check if type is a multiple choice variant
        function isMultipleChoiceType(type) {
            return ['multiplechoice', 'yesno', 'yesnona', 'safeunsafe', 'passfail', 'compliant'].indexOf(type) >= 0;
        }

        // Preview state
        var currentPreviewPageIndex = 0;

        // Update mobile preview (SafetyCulture-style)
        function updatePreview() {
            updateDataFromDOM();

            var totalPages = checklistData.titles.length;
            var totalQuestions = countTotalQuestions();
            var checklistTitle = getChecklistTitle();

            // Build the preview structure
            var html = '';

            // App Header (inside phone)
            html += '<div class="preview-app-header">';
            html += '<div class="app-title"><i class="fas fa-clipboard-check mr-1"></i> ' + app.localize('Inspection') + '</div>';
            html += '<div class="checklist-title">' + escapeHtml(checklistTitle || app.localize('UntitledChecklist')) + '</div>';
            html += '<div class="header-meta">';
            html += '<span><i class="fas fa-list-ol mr-1"></i>' + totalQuestions + ' ' + app.localize('Questions') + '</span>';
            html += '<span><i class="fas fa-file-alt mr-1"></i>' + totalPages + ' ' + app.localize('Pages') + '</span>';
            html += '</div>';
            html += '</div>';

            // Progress Bar
            html += '<div class="preview-progress-container">';
            html += '<div class="preview-progress-bar"><div class="preview-progress-fill" style="width: 0%"></div></div>';
            html += '<div class="preview-progress-text">0% ' + app.localize('Complete') + '</div>';
            html += '</div>';

            // Scrollable Content Area
            html += '<div class="preview-scroll-area">';

            // Render current page only (for better preview experience)
            if (totalPages > 0) {
                var pageIndex = Math.min(currentPreviewPageIndex, totalPages - 1);
                var page = checklistData.titles[pageIndex];
                html += renderPreviewPage(page, pageIndex, totalPages);
            } else {
                html += '<div class="text-center text-muted p-4">';
                html += '<i class="fas fa-plus-circle fa-2x mb-2 d-block"></i>';
                html += '<span>' + app.localize('AddPageToStart') + '</span>';
                html += '</div>';
            }

            html += '</div>'; // End scroll area

            // Page Navigation Dots
            if (totalPages > 1) {
                html += '<div class="preview-page-dots">';
                for (var i = 0; i < totalPages; i++) {
                    var isActive = i === currentPreviewPageIndex;
                    html += '<div class="preview-dot' + (isActive ? ' active' : '') + '" data-page="' + i + '"></div>';
                }
                html += '</div>';
            }

            $previewContent.html(html);

            // Bind dot click events
            $previewContent.find('.preview-dot').on('click', function () {
                currentPreviewPageIndex = parseInt($(this).data('page'));
                updatePreview();
            });
        }

        // Render a single preview page
        function renderPreviewPage(page, pageIndex, totalPages) {
            var isTitlePage = page.isTitlePage;
            var questionNumber = 0;

            var html = '<div class="preview-page ' + (isTitlePage ? 'preview-title-page' : '') + '">';

            // Page Header
            html += '<div class="preview-page-header">';
            if (!isTitlePage) {
                html += '<div class="preview-question-number">' + app.localize('PageOf').replace('{0}', pageIndex + 1).replace('{1}', totalPages) + '</div>';
            }
            html += '<div class="preview-page-title">' + escapeHtml(page.title || app.localize('UntitledPage')) + '</div>';
            if (page.description) {
                html += '<div class="preview-page-description">' + escapeHtml(page.description) + '</div>';
            }
            html += '</div>';

            // Render items (new mixed structure)
            if (page.items && page.items.length > 0) {
                page.items.forEach(function (item) {
                    if (item.type === 'section' || item.subtitle !== undefined) {
                        html += renderPreviewSection(item, questionNumber);
                        if (item.questions) questionNumber += item.questions.length;
                    } else {
                        questionNumber++;
                        html += renderPreviewQuestion(item, questionNumber);
                    }
                });
            }
            // Fall back to old subtitles structure
            else if (page.subtitles && page.subtitles.length > 0) {
                page.subtitles.forEach(function (section) {
                    html += renderPreviewSection(section, questionNumber);
                    if (section.questions) questionNumber += section.questions.length;
                });
            }

            html += '</div>';
            return html;
        }

        // Render preview section (helper for updatePreview)
        function renderPreviewSection(section, startNumber) {
            var html = '<div class="preview-section">';

            if (section.subtitle) {
                html += '<div class="preview-section-header">';
                html += '<div class="preview-section-title">';
                html += escapeHtml(section.subtitle);
                html += '</div>';
                if (section.isRepeat) {
                    html += '<span class="preview-section-badge"><i class="fas fa-redo mr-1"></i>' + app.localize('Repeat') + '</span>';
                }
                html += '</div>';
            }

            if (section.questions && section.questions.length > 0) {
                section.questions.forEach(function (question, idx) {
                    html += renderPreviewQuestion(question, startNumber + idx + 1);
                });
            }

            html += '</div>';
            return html;
        }

        // Render preview question (helper for updatePreview)
        function renderPreviewQuestion(question, questionNumber) {
            var html = '<div class="preview-question">';

            // Question number
            if (!question.isTitleField && questionNumber) {
                html += '<div class="preview-question-number">Q' + questionNumber + '</div>';
            }

            // Question text
            html += '<div class="preview-question-text' + (question.required ? ' required' : '') + '">';
            html += escapeHtml(question.question || (question.isTitleField ? getTitleFieldLabel(question.responseType) : app.localize('TypeQuestion')));
            html += '</div>';

            // Response input
            html += renderPreviewResponse(question.responseType, question.options, question.settings, question.isTitleField);

            // Action buttons (Note, Media, Action) - only for non-title fields
            if (!question.isTitleField) {
                html += '<div class="preview-question-actions">';
                html += '<span class="preview-action-btn"><i class="far fa-sticky-note"></i> ' + app.localize('Note') + '</span>';
                html += '<span class="preview-action-btn"><i class="far fa-image"></i> ' + app.localize('Media') + '</span>';
                html += '<span class="preview-action-btn"><i class="fas fa-bolt"></i> ' + app.localize('Action') + '</span>';
                html += '</div>';
            }

            html += '</div>';
            return html;
        }

        // Count total questions across all pages
        function countTotalQuestions() {
            var count = 0;
            checklistData.titles.forEach(function (page) {
                if (page.items) {
                    page.items.forEach(function (item) {
                        if (item.type === 'section' || item.subtitle !== undefined) {
                            if (item.questions) count += item.questions.length;
                        } else {
                            count++;
                        }
                    });
                } else if (page.subtitles) {
                    page.subtitles.forEach(function (section) {
                        if (section.questions) count += section.questions.length;
                    });
                }
            });
            return count;
        }

        // Get checklist title (from first non-title page or title page)
        function getChecklistTitle() {
            for (var i = 0; i < checklistData.titles.length; i++) {
                if (checklistData.titles[i].title) {
                    return checklistData.titles[i].title;
                }
            }
            return '';
        }

        // Get title field label
        function getTitleFieldLabel(type) {
            return titlePageFields[type] ? titlePageFields[type].label : type;
        }

        // Render preview response based on type (SafetyCulture-style)
        function renderPreviewResponse(type, options, settings, isTitleField) {
            var html = '<div class="preview-response">';

            if (isTitleField) {
                // Title page field preview
                switch (type) {
                    case 'site':
                        html += '<div class="preview-title-field"><i class="fas fa-building"></i><span>' + app.localize('SelectSite') + '</span></div>';
                        break;
                    case 'inspectiondate':
                        html += '<div class="preview-title-field"><i class="fas fa-calendar-alt"></i><span>' + new Date().toLocaleDateString() + '</span></div>';
                        break;
                    case 'person':
                        html += '<div class="preview-title-field"><i class="fas fa-user"></i><span>' + app.localize('SelectPerson') + '</span></div>';
                        break;
                    case 'inspectionlocation':
                        html += '<div class="preview-title-field"><i class="fas fa-map-marker-alt"></i><span>' + app.localize('SelectLocation') + '</span></div>';
                        break;
                    case 'documentnumber':
                        html += '<div class="preview-title-field"><i class="fas fa-hashtag"></i><span>AUTO-001</span></div>';
                        break;
                    case 'asset':
                        html += '<div class="preview-title-field"><i class="fas fa-box"></i><span>' + app.localize('SelectAsset') + '</span></div>';
                        break;
                    case 'company':
                        html += '<div class="preview-title-field"><i class="fas fa-briefcase"></i><span>' + app.localize('SelectCompany') + '</span></div>';
                        break;
                }
            } else {
                // Regular response type preview
                switch (type) {
                    case 'multiplechoice':
                    case 'yesno':
                    case 'yesnona':
                    case 'safeunsafe':
                    case 'passfail':
                    case 'compliant':
                        if (options && options.length > 0) {
                            options.forEach(function (opt) {
                                var color = opt.color || '#6b7280';
                                var btnClass = '';
                                if (color === '#28a745' || color === '#10b981') btnClass = 'btn-yes';
                                else if (color === '#dc3545' || color === '#ef4444') btnClass = 'btn-no';
                                else btnClass = 'btn-na';
                                html += '<span class="preview-response-btn ' + btnClass + '" style="border-color:' + color + ';color:' + color + '">';
                                if (opt.flagged) html += '<i class="fas fa-flag fa-xs mr-1"></i>';
                                html += escapeHtml(opt.text || '');
                                html += '</span>';
                            });
                        }
                        break;
                    case 'text':
                        html += '<textarea class="preview-textarea" placeholder="' + app.localize('EnterYourAnswer') + '..." readonly></textarea>';
                        break;
                    case 'number':
                        var unit = settings && settings.unit ? ' (' + settings.unit + ')' : '';
                        html += '<input type="text" class="preview-input" placeholder="' + app.localize('EnterNumber') + unit + '..." readonly />';
                        break;
                    case 'checkbox':
                        html += '<div class="preview-checkbox">';
                        html += '<div class="preview-checkbox-box"></div>';
                        html += '<span>' + app.localize('TapToCheck') + '</span>';
                        html += '</div>';
                        break;
                    case 'datetime':
                    case 'date':
                        html += '<input type="text" class="preview-input" placeholder="' + app.localize('SelectDateTime') + '..." readonly />';
                        break;
                    case 'time':
                        html += '<input type="text" class="preview-input" placeholder="' + app.localize('SelectTime') + '..." readonly />';
                        break;
                    case 'slider':
                        var min = settings && settings.min !== undefined ? settings.min : 0;
                        var max = settings && settings.max !== undefined ? settings.max : 100;
                        var sUnit = settings && settings.unit ? settings.unit : '%';
                        html += '<div class="preview-slider">';
                        html += '<input type="range" min="' + min + '" max="' + max + '" value="' + Math.round((max - min) / 2 + min) + '" disabled />';
                        html += '<div class="preview-slider-labels"><span>' + min + ' ' + sUnit + '</span><span>' + max + ' ' + sUnit + '</span></div>';
                        html += '</div>';
                        break;
                    case 'media':
                    case 'photo':
                        html += '<div class="preview-media-placeholder">';
                        html += '<i class="fas fa-camera"></i>';
                        html += '<span>' + app.localize('TapToAddMedia') + '</span>';
                        html += '</div>';
                        break;
                    case 'annotation':
                        html += '<div class="preview-media-placeholder">';
                        html += '<i class="fas fa-pencil-alt"></i>';
                        html += '<span>' + app.localize('TapToAnnotate') + '</span>';
                        html += '</div>';
                        break;
                    case 'signature':
                        html += '<div class="preview-signature">';
                        html += '<i class="fas fa-signature"></i>';
                        html += '<span>' + app.localize('TapToSign') + '</span>';
                        html += '</div>';
                        break;
                    case 'location':
                        html += '<div class="preview-location">';
                        html += '<i class="fas fa-location-arrow"></i>';
                        html += '<span>' + app.localize('GetCurrentLocation') + '</span>';
                        html += '</div>';
                        break;
                    case 'instruction':
                        var instructionText = settings && settings.instructionText ? settings.instructionText : app.localize('InstructionPlaceholder');
                        html += '<div class="preview-instruction">';
                        html += '<i class="fas fa-info-circle"></i>';
                        html += '<span>' + escapeHtml(instructionText) + '</span>';
                        html += '</div>';
                        break;
                    default:
                        html += '<input type="text" class="preview-input" placeholder="' + app.localize('EnterYourAnswer') + '..." readonly />';
                }
            }

            html += '</div>';
            return html;
        }

        // Add logic condition
        function addLogicCondition($question) {
            var $panel = $question.find('.logic-settings-panel');
            var $container = $panel.find('.logic-conditions');
            var $condition = $(logicConditionTemplate.content.cloneNode(true));
            var $conditionDiv = $condition.find('.logic-condition');

            $conditionDiv.attr('data-condition-index', conditionCounter++);

            // Populate question dropdown with all questions
            var $select = $conditionDiv.find('.condition-question-select');
            $pagesContainer.find('.checklist-question').each(function () {
                var $q = $(this);
                var qIndex = $q.attr('data-question-index');
                var qText = $q.find('.question-text-input').val() || 'Question ' + qIndex;
                if ($q[0] !== $question[0]) {
                    $select.append('<option value="' + qIndex + '">' + escapeHtml(qText.substring(0, 50)) + '</option>');
                }
            });

            $container.append($conditionDiv);
        }

        // Update scoring panel
        function updateScoringPanel($question) {
            var $panel = $question.find('.scoring-settings-panel');
            var $container = $panel.find('.scoring-options');
            $container.empty();

            var type = $question.find('.response-type-select').val();
            if (isMultipleChoiceType(type)) {
                $question.find('.choice-option').each(function (idx) {
                    var $opt = $(this);
                    var text = $opt.find('.option-text-input').val() || 'Option ' + (idx + 1);
                    var score = $opt.find('.option-score').val() || '';

                    var html = '<div class="scoring-option">';
                    html += '<span class="scoring-option-text">' + escapeHtml(text) + '</span>';
                    html += '<input type="number" class="form-control form-control-sm scoring-value" value="' + score + '" data-option-index="' + idx + '" placeholder="Score" />';
                    html += '</div>';
                    $container.append(html);
                });

                // Bind score input changes
                $container.find('.scoring-value').on('input', function () {
                    var idx = $(this).data('option-index');
                    var val = $(this).val();
                    $question.find('.choice-option').eq(idx).find('.option-score').val(val);
                    updateDataFromDOM();
                });
            } else {
                $container.html('<p class="text-muted small">' + app.localize('ScoringNotAvailable') + '</p>');
            }
        }

        // Save state for undo
        function saveState() {
            updateDataFromDOM();
            undoStack.push(JSON.stringify(checklistData));
            if (undoStack.length > 50) undoStack.shift(); // Limit stack size
            redoStack = [];
            updateUndoRedoButtons();
        }

        // Undo
        function undo() {
            if (undoStack.length > 0) {
                updateDataFromDOM();
                redoStack.push(JSON.stringify(checklistData));
                var previousState = undoStack.pop();
                checklistData = JSON.parse(previousState);
                renderChecklistFromData();
                updateUndoRedoButtons();
            }
        }

        // Redo
        function redo() {
            if (redoStack.length > 0) {
                updateDataFromDOM();
                undoStack.push(JSON.stringify(checklistData));
                var nextState = redoStack.pop();
                checklistData = JSON.parse(nextState);
                renderChecklistFromData();
                updateUndoRedoButtons();
            }
        }

        // Update undo/redo button states
        function updateUndoRedoButtons() {
            $('#undoBtn').prop('disabled', undoStack.length === 0);
            $('#redoBtn').prop('disabled', redoStack.length === 0);
        }

        // Save checklist
        function save() {
            var checklistName = $('#ChecklistName').val();
            if (!checklistName || checklistName.trim() === '') {
                abp.message.warn(app.localize('PleaseEnterChecklistName') || 'Please enter a checklist name');
                $('#ChecklistName').focus();
                return;
            }

            updateDataFromDOM();

            var input = {
                id: $('#ChecklistId').val() ? parseInt($('#ChecklistId').val()) : null,
                checklistName: checklistName,
                description: $('#Description').val() || '',
                jsonData: JSON.stringify(checklistData)
            };

            abp.ui.setBusy();

            _checklistDetailsService.createOrEdit(input)
                .done(function (result) {
                    abp.notify.success(app.localize('SavedSuccessfully'));
                    $('#lastSavedText').text(app.localize('LastSaved') + ': ' + new Date().toLocaleTimeString());
                    // Update last published date in settings panel
                    $('#lastPublishedDate').text((app.localize('LastPublished') || 'Last published') + ': ' + new Date().toLocaleString());
                    // Clear unsaved changes indicator
                    clearUnsavedChanges();
                    // Update checklist ID if this was a new checklist
                    if (result && result.id) {
                        $('#ChecklistId').val(result.id);
                        $('#revertTemplateBtn').prop('disabled', false);
                    }
                })
                .always(function () {
                    abp.ui.clearBusy();
                });
        }

        // Bind all events
        function bindEvents() {
            console.log('ChecklistVisualBuilder: bindEvents() started');
            console.log('ChecklistVisualBuilder: #addPageBtn exists:', $('#addPageBtn').length > 0);
            console.log('ChecklistVisualBuilder: #addQuestionBtn exists:', $('#addQuestionBtn').length > 0);
            console.log('ChecklistVisualBuilder: #addSectionBtn exists:', $('#addSectionBtn').length > 0);
            console.log('ChecklistVisualBuilder: .response-type-item count:', $('.response-type-item').length);

            // Add page
            $('#addPageBtn').on('click', function () {
                console.log('ChecklistVisualBuilder: addPageBtn clicked');
                addPage();
            });

            // Add question from sidebar
            $('#addQuestionBtn').on('click', function () {
                var $activePage = $pagesContainer.find('.checklist-page[data-is-title-page="false"]').last();
                if ($activePage.length === 0) {
                    addPage();
                    $activePage = $pagesContainer.find('.checklist-page[data-is-title-page="false"]').last();
                }
                addQuestionToPage($activePage);
            });

            // Add section from sidebar
            $('#addSectionBtn').on('click', function () {
                var $activePage = $pagesContainer.find('.checklist-page[data-is-title-page="false"]').last();
                if ($activePage.length === 0) {
                    addPage();
                    $activePage = $pagesContainer.find('.checklist-page[data-is-title-page="false"]').last();
                }
                addSectionToPage($activePage);
            });

            // AI Generate button
            $('#aiGenerateBtn').on('click', function () {
                _aiGenerateModal.open();
            });

            // Settings Panel
            initSettingsPanel();

            // Handle AI generated checklist
            $(document).on('ai:checklist:generated', function (e, checklistData, name, description) {
                handleAIGeneratedChecklist(checklistData, name, description);
            });

            // AI Suggest button in section header
            $(document).on('click', '.ai-suggest-btn', function (e) {
                e.preventDefault();
                e.stopPropagation();
                var $section = $(this).closest('.checklist-section');
                suggestQuestionsForSection($section);
            });

            // Add question to page (delegated)
            $(document).on('click', '.add-question-to-page', function () {
                var $page = $(this).closest('.checklist-page');
                addQuestionToPage($page);
            });

            // Add section to page (delegated)
            $(document).on('click', '.add-section-to-page', function () {
                var $page = $(this).closest('.checklist-page');
                addSectionToPage($page);
            });

            // Add repeat section to page (delegated)
            $(document).on('click', '.add-repeat-section-to-page', function (e) {
                e.preventDefault();
                e.stopPropagation();
                var $page = $(this).closest('.checklist-page');
                if ($page.length > 0) {
                    addRepeatSectionToPage($page);
                } else {
                    console.warn('Could not find parent .checklist-page for repeat section button');
                }
            });

            // Page actions
            $(document).on('click', '.page-duplicate-btn', function (e) {
                e.preventDefault();
                duplicatePage($(this).closest('.checklist-page'));
            });

            $(document).on('click', '.page-move-up-btn', function (e) {
                e.preventDefault();
                var $page = $(this).closest('.checklist-page');
                var $prev = $page.prev('.checklist-page');
                if ($prev.length) {
                    saveState();
                    $page.insertBefore($prev);
                    updateDataFromDOM();
                    updatePreview();
                }
            });

            $(document).on('click', '.page-move-down-btn', function (e) {
                e.preventDefault();
                var $page = $(this).closest('.checklist-page');
                var $next = $page.next('.checklist-page');
                if ($next.length) {
                    saveState();
                    $page.insertAfter($next);
                    updateDataFromDOM();
                    updatePreview();
                }
            });

            $(document).on('click', '.page-delete-btn', function (e) {
                e.preventDefault();
                var $page = $(this).closest('.checklist-page');
                abp.message.confirm(
                    app.localize('DeletePageConfirmation') || 'Are you sure you want to delete this page?',
                    app.localize('AreYouSure') || 'Are you sure?',
                    function (confirmed) {
                        if (confirmed) {
                            saveState();
                            $page.remove();
                            updateDataFromDOM();
                            updatePreview();
                        }
                    }
                );
            });

            // Section actions
            $(document).on('click', '.section-duplicate-btn', function (e) {
                e.preventDefault();
                duplicateSection($(this).closest('.checklist-section'));
            });

            $(document).on('click', '.section-toggle-repeat-btn', function (e) {
                e.preventDefault();
                toggleSectionRepeat($(this).closest('.checklist-section'));
            });

            $(document).on('click', '.section-delete-btn', function (e) {
                e.preventDefault();
                saveState();
                $(this).closest('.checklist-section').remove();
                updatePreview();
                updateDataFromDOM();
            });

            // Delete question
            $(document).on('click', '.question-delete-btn', function () {
                saveState();
                $(this).closest('.checklist-question').remove();
                updatePreview();
                updateDataFromDOM();
            });

            // Delete option
            $(document).on('click', '.option-delete-btn', function () {
                saveState();
                var $question = $(this).closest('.checklist-question');
                $(this).closest('.choice-option').remove();
                // Update count badge
                updateOptionsCount($question);
                updatePreview();
                updateDataFromDOM();
            });

            // Add option
            $(document).on('click', '.add-option-btn', function () {
                saveState();
                var $optionsList = $(this).closest('.response-options-body').find('.options-list');
                addOptionToList($optionsList, '', '#28a745', null, false);
                $optionsList.find('.option-text-input').last().focus();
                // Update count badge
                updateOptionsCount($(this).closest('.checklist-question'));
                updatePreview();
                updateDataFromDOM();
            });

            // Collapsible response options toggle
            $(document).on('click', '.response-options-header', function () {
                var $header = $(this);
                var $body = $header.siblings('.response-options-body');

                if ($header.hasClass('collapsed')) {
                    $header.removeClass('collapsed');
                    $body.slideDown(200);
                } else {
                    $header.addClass('collapsed');
                    $body.slideUp(200);
                }
            });

            // Insert line - Insert question
            $(document).on('click', '.insert-question-btn', function (e) {
                e.preventDefault();
                e.stopPropagation();
                var $insertLine = $(this).closest('.insert-line');
                var position = $insertLine.attr('data-insert-position');
                var $container = $insertLine.closest('.page-items-container, .section-questions');

                if (position === 'top') {
                    position = 0;
                } else {
                    position = parseInt(position) + 1;
                }

                insertQuestionAtPosition($container, position);
            });

            // Insert line - Insert section
            $(document).on('click', '.insert-section-btn', function (e) {
                e.preventDefault();
                e.stopPropagation();
                var $insertLine = $(this).closest('.insert-line');
                var position = $insertLine.attr('data-insert-position');
                var $container = $insertLine.closest('.page-items-container');

                // Only allow sections at page level, not inside sections
                if ($container.length === 0) {
                    abp.notify.warn(app.localize('SectionsOnlyAtPageLevel') || 'Sections can only be added at page level');
                    return;
                }

                if (position === 'top') {
                    position = 0;
                } else {
                    position = parseInt(position) + 1;
                }

                insertSectionAtPosition($container, position);
            });

            // Show insert lines on hover
            $(document).on('mouseenter', '.page-items-container, .section-questions', function () {
                $(this).find('> .insert-line').addClass('visible');
            });

            $(document).on('mouseleave', '.page-items-container, .section-questions', function () {
                $(this).find('> .insert-line').removeClass('visible');
            });

            // Response type change
            $(document).on('change', '.response-type-select', function () {
                saveState();
                var $question = $(this).closest('.checklist-question');
                var type = $(this).val();
                updateQuestionTypeUI($question, type, null, null);
                updatePreview();
                updateDataFromDOM();
            });

            // Option color change
            $(document).on('change', '.option-color', function () {
                var color = $(this).val();
                $(this).closest('.choice-option').css('border-left-color', color);
                updatePreview();
                updateDataFromDOM();
            });

            // Page collapse toggle
            $(document).on('click', '.page-collapse-btn', function () {
                $(this).closest('.checklist-page').toggleClass('collapsed');
                $(this).find('i').toggleClass('fa-chevron-down fa-chevron-right');
            });

            // Logic button
            $(document).on('click', '.logic-btn', function () {
                var $question = $(this).closest('.checklist-question');
                var $panel = $question.find('.logic-settings-panel');
                $question.find('.scoring-settings-panel').hide();
                $panel.toggle();
                if ($panel.is(':visible') && $panel.find('.logic-condition').length === 0) {
                    addLogicCondition($question);
                }
            });

            // Close logic panel
            $(document).on('click', '.close-logic-btn', function () {
                $(this).closest('.logic-settings-panel').hide();
            });

            // Add logic condition
            $(document).on('click', '.add-logic-condition-btn', function () {
                addLogicCondition($(this).closest('.checklist-question'));
            });

            // Delete logic condition
            $(document).on('click', '.condition-delete-btn', function () {
                $(this).closest('.logic-condition').remove();
                updateDataFromDOM();
            });

            // Scoring button
            $(document).on('click', '.scoring-btn', function () {
                var $question = $(this).closest('.checklist-question');
                var $panel = $question.find('.scoring-settings-panel');
                $question.find('.logic-settings-panel').hide();
                updateScoringPanel($question);
                $panel.toggle();
            });

            // Close scoring panel
            $(document).on('click', '.close-scoring-btn', function () {
                $(this).closest('.scoring-settings-panel').hide();
            });

            // Settings button (number/slider settings)
            $(document).on('click', '.settings-btn', function () {
                var $question = $(this).closest('.checklist-question');
                var type = $question.find('.response-type-select').val();

                // Toggle appropriate settings container
                if (type === 'number') {
                    $question.find('.number-settings-container').toggle();
                } else if (type === 'slider') {
                    $question.find('.slider-settings-container').toggle();
                } else if (type === 'annotation') {
                    $question.find('.annotation-settings-container').toggle();
                } else if (type === 'instruction') {
                    $question.find('.instruction-settings-container').toggle();
                }
            });

            // Annotation upload
            $(document).on('click', '.upload-annotation-btn', function () {
                $(this).closest('.annotation-settings-container').find('.annotation-file-input').click();
            });

            $(document).on('change', '.annotation-file-input', function () {
                var file = this.files[0];
                if (file) {
                    var $placeholder = $(this).siblings('.annotation-placeholder');
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        $placeholder.html('<img src="' + e.target.result + '" class="annotation-preview-img" />');
                    };
                    reader.readAsDataURL(file);
                }
            });

            // Template image upload
            $('#templateImagePlaceholder').on('click', function () {
                $('#templateImage').click();
            });

            $('#templateImage').on('change', function () {
                var file = this.files[0];
                if (file) {
                    // Validate file size (max 10MB raw - will be compressed before upload)
                    if (file.size > 10 * 1024 * 1024) {
                        abp.notify.warn(app.localize('FileSizeTooLarge') || 'File size must be less than 10MB');
                        return;
                    }
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        var rawBase64 = e.target.result;
                        // Show preview immediately with original
                        $('#templateImagePlaceholder')
                            .addClass('has-image')
                            .html('<img src="' + rawBase64 + '" class="template-image" /><span class="uploading-indicator"><i class="fas fa-spinner fa-spin"></i></span>');

                        // Compress image before uploading (max 1200px, JPEG quality 0.7)
                        compressImage(rawBase64, 1200, 1200, 0.7, function (compressedBase64) {
                            // Upload compressed image to Azure Blob
                            var checklistId = $('#ChecklistId').val() ? parseInt($('#ChecklistId').val()) : null;
                            _checklistDetailsService.uploadTemplateImage(compressedBase64, checklistId, 'template-image')
                                .done(function (blobUrl) {
                                    // Store blob URL in checklistData (not base64)
                                    checklistData.templateImage = blobUrl;
                                    $('#templateImagePlaceholder').find('.uploading-indicator').remove();
                                    // Update preview with blob URL
                                    $('#templateImagePlaceholder').html('<img src="' + blobUrl + '" class="template-image" />');
                                    markUnsavedChanges();
                                    abp.notify.success(app.localize('ImageUploaded') || 'Template image uploaded');
                                })
                                .fail(function () {
                                    // Fallback: keep compressed base64 in memory
                                    checklistData.templateImage = compressedBase64;
                                    $('#templateImagePlaceholder').find('.uploading-indicator').remove();
                                    abp.notify.warn(app.localize('UploadFailed') || 'Blob upload failed, image stored locally');
                                });
                        });
                    };
                    reader.readAsDataURL(file);
                }
            });

            // Input changes - update preview
            $(document).on('input', '.page-title-input, .page-description-input, .section-title-input, .question-text-input, .option-text-input, .instruction-text', function () {
                updatePreview();
            });

            // Auto-resize page description textarea
            $(document).on('input', '.page-description-input', function () {
                this.style.height = 'auto';
                this.style.height = (this.scrollHeight) + 'px';
            });

            // Settings changes - update preview
            $(document).on('input', '.number-unit, .number-min, .number-max, .slider-min, .slider-max, .slider-step, .slider-unit', function () {
                updatePreview();
                updateDataFromDOM();
            });

            // Required checkbox change
            $(document).on('change', '.question-required', function () {
                updatePreview();
                updateDataFromDOM();
            });

            // Flag checkbox change
            $(document).on('change', '.option-flagged', function () {
                updatePreview();
                updateDataFromDOM();
            });

            // Score input change
            $(document).on('input', '.option-score', function () {
                updateDataFromDOM();
            });

            // Toggle preview (hide button inside panel)
            $('#togglePreviewBtn').on('click', function () {
                var $preview = $('.builder-preview');
                $preview.toggleClass('hidden');
                var isHidden = $preview.hasClass('hidden');
                $(this).html(isHidden
                    ? app.localize('ShowPreview') + ' <i class="fas fa-chevron-left"></i>'
                    : app.localize('HidePreview') + ' <i class="fas fa-chevron-right"></i>');
                // Show/hide floating button
                $('#showPreviewBtn').toggle(isHidden);
            });

            // Show preview (floating button)
            $('#showPreviewBtn').on('click', function () {
                var $preview = $('.builder-preview');
                $preview.removeClass('hidden');
                $('#togglePreviewBtn').html(app.localize('HidePreview') + ' <i class="fas fa-chevron-right"></i>');
                $(this).hide();
            });

            // Question footer buttons (Note, Media, Action)
            $(document).on('click', '.add-note-btn', function () {
                var $question = $(this).closest('.checklist-question');
                // Toggle note attachment indicator
                $(this).toggleClass('active');
                if ($(this).hasClass('active')) {
                    abp.notify.info(app.localize('NoteEnabled') || 'Note will be required for this question');
                }
            });

            $(document).on('click', '.add-media-btn', function () {
                var $question = $(this).closest('.checklist-question');
                $(this).toggleClass('active');
                if ($(this).hasClass('active')) {
                    abp.notify.info(app.localize('MediaEnabled') || 'Media capture will be required for this question');
                }
            });

            $(document).on('click', '.add-action-btn', function () {
                var $question = $(this).closest('.checklist-question');
                $(this).toggleClass('active');
                if ($(this).hasClass('active')) {
                    abp.notify.info(app.localize('ActionEnabled') || 'Action will be required for flagged responses');
                }
            });

            // Undo/Redo
            $('#undoBtn').on('click', undo);
            $('#redoBtn').on('click', redo);

            // Save
            $('#saveBtn').on('click', save);

            // Keyboard shortcuts
            $(document).on('keydown', function (e) {
                if (e.ctrlKey || e.metaKey) {
                    if (e.key === 'z' && !e.shiftKey) {
                        e.preventDefault();
                        undo();
                    } else if ((e.key === 'y') || (e.key === 'z' && e.shiftKey)) {
                        e.preventDefault();
                        redo();
                    } else if (e.key === 's') {
                        e.preventDefault();
                        save();
                    }
                }
            });

            // Step navigation
            $('.step').on('click', function () {
                var step = $(this).data('step');

                // Handle step navigation (Build/Report/Access)
                if (step === 1) {
                    // Build step - show build content, hide report content
                    switchToStep(1);
                } else if (step === 2) {
                    // Report step - show report configuration, hide build content
                    switchToStep(2);
                } else if (step === 3) {
                    // Access step - Access control settings
                    abp.notify.info(app.localize('AccessSettingsComingSoon') || 'Access settings coming soon');
                    // Keep current step active
                    return;
                }
            });

            // Bulk edit button
            $('#bulkEditBtn').on('click', function () {
                abp.notify.info(app.localize('BulkEditComingSoon') || 'Bulk edit feature coming soon');
            });

            // Preview button - Opens fullscreen preview modal
            $('#previewBtn').on('click', function () {
                openFullscreenPreview();
            });

            // Preview device toggle buttons
            $('.device-toggle .btn').on('click', function () {
                var device = $(this).data('device');
                $('.device-toggle .btn').removeClass('active');
                $(this).addClass('active');

                var $frame = $('.preview-device-frame');
                $frame.removeClass('mobile-frame tablet-frame desktop-frame');
                $frame.addClass(device + '-frame');
            });

            // Preview navigation buttons
            $('#previewNextPage').on('click', function () {
                navigatePreviewPage(1);
            });

            $('#previewPrevPage').on('click', function () {
                navigatePreviewPage(-1);
            });
        }

        // Fullscreen Preview functionality
        var currentPreviewPage = 0;
        var previewPages = [];

        function openFullscreenPreview() {
            updateDataFromDOM();
            previewPages = checklistData.titles || [];
            currentPreviewPage = 0;
            renderFullscreenPreviewPage();
            updatePreviewNavigation();
            $('#fullscreenPreviewModal').modal('show');
        }

        function renderFullscreenPreviewPage() {
            if (previewPages.length === 0) {
                $('#fullscreenPreviewContent').html('<div class="text-center text-muted p-5"><i class="fas fa-file-alt fa-3x mb-3 d-block"></i>' + app.localize('NoContentToPreview') + '</div>');
                return;
            }

            var totalPages = previewPages.length;
            var totalQuestions = countTotalQuestions();
            var checklistTitle = getChecklistTitle();

            var html = '';

            // App Header (same as side panel preview)
            html += '<div class="preview-app-header">';
            html += '<div class="app-title"><i class="fas fa-clipboard-check mr-1"></i> ' + app.localize('Inspection') + '</div>';
            html += '<div class="checklist-title">' + escapeHtml(checklistTitle || app.localize('UntitledChecklist')) + '</div>';
            html += '<div class="header-meta">';
            html += '<span><i class="fas fa-list-ol mr-1"></i>' + totalQuestions + ' ' + app.localize('Questions') + '</span>';
            html += '<span><i class="fas fa-file-alt mr-1"></i>' + totalPages + ' ' + app.localize('Pages') + '</span>';
            html += '</div>';
            html += '</div>';

            // Progress Bar
            var progress = totalPages > 0 ? Math.round(((currentPreviewPage + 1) / totalPages) * 100) : 0;
            html += '<div class="preview-progress-container">';
            html += '<div class="preview-progress-bar"><div class="preview-progress-fill" style="width: ' + progress + '%"></div></div>';
            html += '<div class="preview-progress-text">' + (currentPreviewPage + 1) + ' / ' + totalPages + ' ' + app.localize('Pages') + '</div>';
            html += '</div>';

            // Scrollable Content Area
            html += '<div class="preview-scroll-area">';

            // Render current page
            var page = previewPages[currentPreviewPage];
            html += renderPreviewPage(page, currentPreviewPage, totalPages);

            html += '</div>'; // End scroll area

            // Page Navigation Dots
            if (totalPages > 1) {
                html += '<div class="preview-page-dots">';
                for (var i = 0; i < totalPages; i++) {
                    var isActive = i === currentPreviewPage;
                    html += '<div class="preview-dot' + (isActive ? ' active' : '') + '" data-page="' + i + '"></div>';
                }
                html += '</div>';
            }

            $('#fullscreenPreviewContent').html(html);

            // Bind dot click events
            $('#fullscreenPreviewContent').find('.preview-dot').on('click', function () {
                currentPreviewPage = parseInt($(this).data('page'));
                renderFullscreenPreviewPage();
                updatePreviewNavigation();
            });
        }

        function navigatePreviewPage(direction) {
            var newPage = currentPreviewPage + direction;
            if (newPage >= 0 && newPage < previewPages.length) {
                currentPreviewPage = newPage;
                renderFullscreenPreviewPage();
                updatePreviewNavigation();
            }
        }

        function updatePreviewNavigation() {
            var total = previewPages.length;
            $('#currentPreviewPage').text(currentPreviewPage + 1);
            $('#totalPreviewPages').text(total);
            $('#previewPrevPage').prop('disabled', currentPreviewPage === 0);
            $('#previewNextPage').prop('disabled', currentPreviewPage >= total - 1);
        }

        // =====================================================
        // AI INTEGRATION FUNCTIONS
        // =====================================================

        // Handle AI generated checklist
        function handleAIGeneratedChecklist(checklistData, name, description) {
            console.log('ChecklistVisualBuilder: AI checklist received', checklistData);

            // Clear existing content
            $pagesContainer.empty();

            // Set name and description
            $('#ChecklistName').val(name || '');
            $('#Description').val(description || '');

            // Load the generated data
            if (checklistData && checklistData.titles) {
                checklistData.titles.forEach(function (page, pageIndex) {
                    var isTitlePage = page.isTitlePage || false;
                    var $page = createPageElement(page.title || (isTitlePage ? app.localize('TitlePage') : app.localize('UntitledPage')), pageIndex, isTitlePage);
                    $pagesContainer.append($page);

                    if (page.description) {
                        $page.find('.page-description-input').val(page.description);
                    }

                    var $itemsContainer = $page.find('.page-items-container');
                    if ($itemsContainer.length === 0) {
                        $itemsContainer = $page.find('.sections-container');
                    }

                    if (page.items && page.items.length > 0) {
                        page.items.forEach(function (item, itemIndex) {
                            if (item.type === 'section' || item.subtitle !== undefined) {
                                renderSection($itemsContainer, item, itemIndex);
                            } else {
                                var $question = renderQuestion(item, itemIndex);
                                $itemsContainer.append($question);
                                var $optionsList = $question.find('.options-list');
                                if ($optionsList.length > 0) {
                                    initSortable($optionsList[0], 'option');
                                }
                            }
                        });
                    }

                    initSortable($itemsContainer[0], 'section');
                });

                initSortable($pagesContainer[0], 'page');
            }

            updatePreview();
            updateDataFromDOM();

            abp.notify.success(app.localize('AIChecklistApplied') || 'AI-generated checklist applied successfully!');
        }

        // Suggest questions for a section using AI
        function suggestQuestionsForSection($section) {
            var sectionTitle = $section.find('.section-title-input').val();
            var checklistContext = $('#ChecklistName').val();

            // Get existing questions
            var existingQuestions = [];
            $section.find('.question-text-input').each(function () {
                var q = $(this).val();
                if (q) existingQuestions.push(q);
            });

            var input = {
                sectionTitle: sectionTitle || 'Untitled Section',
                checklistContext: checklistContext,
                existingQuestions: existingQuestions,
                suggestionCount: 5
            };

            abp.ui.setBusy($section);

            abp.ajax({
                url: abp.appPath + 'App/Inspections/SuggestQuestionsWithAI',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(input)
            }).done(function (response) {
                if (response.success && response.result && response.result.suggestions) {
                    showSuggestionPopup($section, response.result.suggestions);
                } else {
                    abp.message.error(response.message || app.localize('AISuggestionFailed') || 'Failed to get suggestions');
                }
            }).fail(function () {
                abp.message.error(app.localize('AISuggestionFailed') || 'Failed to get AI suggestions. Please try again.');
            }).always(function () {
                abp.ui.clearBusy($section);
            });
        }

        // Show suggestion popup for a section - Centered Draggable Modal
        function showSuggestionPopup($section, suggestions) {
            // Remove any existing popup and overlay
            $('.ai-suggestions-popup, .ai-suggestions-overlay').remove();

            // Create overlay
            var $overlay = $('<div class="ai-suggestions-overlay"></div>');
            $('body').append($overlay);

            var html = '<div class="ai-suggestions-popup">';
            html += '<div class="suggestions-header"><h6><i class="fas fa-lightbulb text-warning"></i>' + (app.localize('AISuggestions') || 'AI Suggestions') + ' <small>(' + suggestions.length + ')</small></h6>';
            html += '<button type="button" class="btn btn-sm btn-link close-suggestions"><i class="fas fa-times"></i></button></div>';
            html += '<div class="suggestions-list">';

            suggestions.forEach(function (s, i) {
                html += '<div class="suggestion-item" data-index="' + i + '">';
                html += '<div class="custom-control custom-checkbox">';
                html += '<input type="checkbox" class="custom-control-input" id="suggestion_' + i + '" checked>';
                html += '<label class="custom-control-label" for="suggestion_' + i + '">' + escapeHtml(s.question) + '</label>';
                html += '</div>';
                html += '<div class="suggestion-meta">';
                html += '<span class="badge1 badge-secondary">' + (s.responseType || 'yesnona') + '</span>';
                if (s.rationale) {
                    html += '<small class="text-muted d-block mt-1"><i class="fas fa-info-circle mr-1"></i>' + escapeHtml(s.rationale) + '</small>';
                }
                html += '</div>';
                html += '</div>';
            });

            html += '</div>';
            html += '<div class="suggestions-actions">';
            html += '<button class="btn btn-secondary cancel-suggestions">' + (app.localize('Cancel') || 'Cancel') + '</button>';
            html += '<button class="btn btn-primary add-selected-suggestions"><i class="fas fa-plus mr-1"></i>' + (app.localize('AddSelected') || 'Add Selected') + '</button>';
            html += '</div>';
            html += '</div>';

            // Create popup and store data
            var $popup = $(html);
            $popup.data('suggestions', suggestions);
            $popup.data('section', $section);

            // Append to body for proper centering
            $('body').append($popup);

            // Make header draggable
            initDraggablePopup($popup);

            // Close function
            function closePopup() {
                $popup.remove();
                $overlay.remove();
            }

            // Bind events
            $popup.find('.close-suggestions, .cancel-suggestions').on('click', closePopup);
            $overlay.on('click', closePopup);

            // ESC key to close
            $(document).on('keydown.aiSuggestions', function (e) {
                if (e.keyCode === 27) {
                    closePopup();
                    $(document).off('keydown.aiSuggestions');
                }
            });

            $popup.find('.add-selected-suggestions').on('click', function () {
                var suggestionsData = $popup.data('suggestions');
                var $targetSection = $popup.data('section');
                var $questionsContainer = $targetSection.find('.section-questions');

                saveState();

                var addedCount = 0;
                $popup.find('.suggestion-item').each(function () {
                    var $item = $(this);
                    var index = $item.data('index');
                    var isChecked = $item.find('input[type="checkbox"]').is(':checked');

                    if (isChecked && suggestionsData[index]) {
                        var suggestion = suggestionsData[index];
                        var $question = createQuestionElement(
                            suggestion.question,
                            suggestion.responseType || 'yesnona',
                            suggestion.required || false,
                            suggestion.options || null,
                            suggestion.settings || null,
                            null
                        );
                        $questionsContainer.append($question);

                        // Initialize sortable for options
                        var $optionsList = $question.find('.options-list');
                        if ($optionsList.length > 0) {
                            initSortable($optionsList[0], 'option');
                        }
                        addedCount++;
                    }
                });

                closePopup();
                $(document).off('keydown.aiSuggestions');
                updatePreview();
                updateDataFromDOM();
                abp.notify.success((app.localize('QuestionsAddedCount') || '{0} questions added successfully!').replace('{0}', addedCount));
            });
        }

        // Make popup draggable by header
        function initDraggablePopup($popup) {
            var $header = $popup.find('.suggestions-header');
            var isDragging = false;
            var dragOffsetX = 0;
            var dragOffsetY = 0;

            $header.on('mousedown', function (e) {
                if ($(e.target).closest('.close-suggestions').length) return;

                isDragging = true;
                $popup.addClass('dragging');

                var rect = $popup[0].getBoundingClientRect();
                dragOffsetX = e.clientX - rect.left;
                dragOffsetY = e.clientY - rect.top;

                // Set initial position when starting drag
                $popup.css({
                    left: rect.left + 'px',
                    top: rect.top + 'px',
                    transform: 'none'
                });

                e.preventDefault();
            });

            $(document).on('mousemove.dragPopup', function (e) {
                if (!isDragging) return;

                var newX = e.clientX - dragOffsetX;
                var newY = e.clientY - dragOffsetY;

                // Keep within viewport bounds
                var maxX = window.innerWidth - $popup.outerWidth();
                var maxY = window.innerHeight - $popup.outerHeight();
                newX = Math.max(0, Math.min(newX, maxX));
                newY = Math.max(0, Math.min(newY, maxY));

                $popup.css({
                    left: newX + 'px',
                    top: newY + 'px'
                });
            });

            $(document).on('mouseup.dragPopup', function () {
                if (isDragging) {
                    isDragging = false;
                    $popup.removeClass('dragging');
                }
            });
        }

        // =====================================================
        // SETTINGS PANEL
        // =====================================================
        var templateSettings = {
            addNote: true,
            attachMedia: true,
            createAction: true,
            defaultRequired: false,
            completionScreen: true,
            scoringEnabled: false,
            hasUnsavedChanges: false
        };

        function initSettingsPanel() {
            var $settingsPanel = $('#settingsPanel');
            var $settingsOverlay = $('#settingsOverlay');
            var $settingsBtn = $('#settingsBtn');
            var $closeSettingsBtn = $('#closeSettingsBtn');

            // Open settings panel
            $settingsBtn.on('click', function () {
                openSettingsPanel();
            });

            // Close settings panel
            $closeSettingsBtn.on('click', function () {
                closeSettingsPanel();
            });

            // Close on overlay click
            $settingsOverlay.on('click', function () {
                closeSettingsPanel();
            });

            // Close on Escape key
            $(document).on('keydown', function (e) {
                if (e.key === 'Escape' && $settingsPanel.hasClass('open')) {
                    closeSettingsPanel();
                }
            });

            // Setting toggles
            $('#settingAddNote').on('change', function () {
                templateSettings.addNote = $(this).is(':checked');
                markUnsavedChanges();
            });

            $('#settingAttachMedia').on('change', function () {
                templateSettings.attachMedia = $(this).is(':checked');
                markUnsavedChanges();
            });

            $('#settingCreateAction').on('change', function () {
                templateSettings.createAction = $(this).is(':checked');
                markUnsavedChanges();
            });

            $('#settingCompletionScreen').on('change', function () {
                templateSettings.completionScreen = $(this).is(':checked');
                markUnsavedChanges();
            });

            // Required/Optional radio
            $('input[name="questionRequirement"]').on('change', function () {
                templateSettings.defaultRequired = $(this).val() === 'required';
                markUnsavedChanges();
            });

            // Apply to all questions
            $('#applyToAllQuestionsBtn').on('click', function () {
                applyRequirementToAllQuestions();
            });

            // Toggle scoring
            $('#toggleScoringBtn').on('click', function () {
                templateSettings.scoringEnabled = !templateSettings.scoringEnabled;
                var $scoringBox = $('.settings-scoring-box');

                if (templateSettings.scoringEnabled) {
                    $scoringBox.addClass('scoring-enabled');
                    $(this).find('.scoring-off').hide();
                    $(this).find('.scoring-on').show();
                } else {
                    $scoringBox.removeClass('scoring-enabled');
                    $(this).find('.scoring-off').show();
                    $(this).find('.scoring-on').hide();
                }
                markUnsavedChanges();
            });

            // Revert template
            $('#revertTemplateBtn').on('click', function () {
                abp.message.confirm(
                    app.localize('RevertTemplateConfirmation') || 'Are you sure you want to revert to the last published version? All unsaved changes will be lost.',
                    app.localize('RevertTemplate') || 'Revert Template',
                    function (isConfirmed) {
                        if (isConfirmed) {
                            revertToLastPublished();
                        }
                    }
                );
            });
        }

        function openSettingsPanel() {
            $('#settingsPanel').addClass('open');
            $('#settingsOverlay').addClass('visible');
            $('body').css('overflow', 'hidden');
        }

        function closeSettingsPanel() {
            $('#settingsPanel').removeClass('open');
            $('#settingsOverlay').removeClass('visible');
            $('body').css('overflow', '');
        }

        function markUnsavedChanges() {
            templateSettings.hasUnsavedChanges = true;
            $('#unpublishedIndicator').show();
        }

        function clearUnsavedChanges() {
            templateSettings.hasUnsavedChanges = false;
            $('#unpublishedIndicator').hide();
        }

        function applyRequirementToAllQuestions() {
            var isRequired = templateSettings.defaultRequired;
            var $questions = $('.checklist-question');
            var count = 0;

            saveState();

            $questions.each(function () {
                var $question = $(this);
                var $requiredToggle = $question.find('.required-toggle');

                if ($requiredToggle.length) {
                    if (isRequired) {
                        $requiredToggle.addClass('active');
                        $question.attr('data-required', 'true');
                    } else {
                        $requiredToggle.removeClass('active');
                        $question.attr('data-required', 'false');
                    }
                    count++;
                }
            });

            updateDataFromDOM();
            markUnsavedChanges();

            var message = isRequired
                ? (app.localize('AllQuestionsMarkedRequired') || '{0} questions marked as required').replace('{0}', count)
                : (app.localize('AllQuestionsMarkedOptional') || '{0} questions marked as optional').replace('{0}', count);

            abp.notify.success(message);
        }

        function revertToLastPublished() {
            var checklistId = $('#ChecklistId').val();

            if (!checklistId) {
                abp.notify.warn(app.localize('NoPublishedVersion') || 'No published version available to revert to.');
                return;
            }

            abp.ui.setBusy();

            abp.ajax({
                url: abp.appPath + 'App/Inspections/GetChecklistJsonData?id=' + checklistId,
                type: 'GET'
            }).done(function (response) {
                if (response && response.jsonData) {
                    // Reset to last saved data
                    try {
                        var savedData = JSON.parse(response.jsonData);
                        checklistData = savedData;
                        renderChecklistFromData();
                        clearUnsavedChanges();
                        abp.notify.success(app.localize('TemplateReverted') || 'Template reverted to last published version.');
                    } catch (e) {
                        abp.notify.error(app.localize('RevertFailed') || 'Failed to revert template.');
                    }
                } else {
                    abp.notify.warn(app.localize('NoPublishedVersion') || 'No published version available.');
                }
            }).fail(function () {
                abp.notify.error(app.localize('RevertFailed') || 'Failed to revert template.');
            }).always(function () {
                abp.ui.clearBusy();
            });
        }

        function getTemplateSettings() {
            return templateSettings;
        }

        // Load settings from checklistData into UI
        function loadSettingsToUI() {
            if (!checklistData.settings) return;

            var settings = checklistData.settings;

            // Update templateSettings object
            templateSettings.addNote = settings.addNote !== false;
            templateSettings.attachMedia = settings.attachMedia !== false;
            templateSettings.createAction = settings.createAction !== false;
            templateSettings.defaultRequired = settings.defaultRequired === true;
            templateSettings.completionScreen = settings.completionScreen !== false;
            templateSettings.scoringEnabled = settings.scoringEnabled === true;

            // Update UI toggles
            $('#settingAddNote').prop('checked', templateSettings.addNote);
            $('#settingAttachMedia').prop('checked', templateSettings.attachMedia);
            $('#settingCreateAction').prop('checked', templateSettings.createAction);
            $('#settingCompletionScreen').prop('checked', templateSettings.completionScreen);

            // Update radio buttons
            if (templateSettings.defaultRequired) {
                $('input[name="questionRequirement"][value="required"]').prop('checked', true);
            } else {
                $('input[name="questionRequirement"][value="optional"]').prop('checked', true);
            }

            // Update scoring UI
            var $scoringBox = $('.settings-scoring-box');
            var $toggleBtn = $('#toggleScoringBtn');
            if (templateSettings.scoringEnabled) {
                $scoringBox.addClass('scoring-enabled');
                $toggleBtn.find('.scoring-off').hide();
                $toggleBtn.find('.scoring-on').show();
            } else {
                $scoringBox.removeClass('scoring-enabled');
                $toggleBtn.find('.scoring-off').show();
                $toggleBtn.find('.scoring-on').hide();
            }
        }

        // =====================================================
        // STEP SWITCHING & REPORT BUILDER
        // =====================================================

        function switchToStep(step) {
            currentStep = step;

            // Update step indicator
            $('.step').removeClass('active');
            $('.step[data-step="' + step + '"]').addClass('active');

            // Toggle visibility based on step
            if (step === 1) {
                // Show Build content
                $('.builder-sidebar').show();
                $('.builder-main').show();
                $('.builder-preview').show();
                $('#showPreviewBtn').hide();
                $('#reportBuilderContent').hide();

                // Update topbar buttons visibility
                $('#aiGenerateBtn, #bulkEditBtn, #undoBtn, #redoBtn, #settingsBtn, #previewBtn').show();
            } else if (step === 2) {
                // Show Report Builder content
                $('.builder-sidebar').hide();
                $('.builder-main').hide();
                $('.builder-preview').hide();
                $('#showPreviewBtn').hide();
                $('#reportBuilderContent').show();

                // Hide some topbar buttons
                $('#aiGenerateBtn, #bulkEditBtn, #undoBtn, #redoBtn, #settingsBtn, #previewBtn').hide();

                // Initialize report builder if not already done
                initReportBuilder();
            }
        }

        function initReportBuilder() {
            // Load existing report settings into UI
            loadReportSettingsToUI();

            // Initialize sortable for report sections (drag to reorder)
            var $sectionList = $('.report-section-list');
            if ($sectionList.length > 0 && !$sectionList.data('sortable-initialized')) {
                new Sortable($sectionList[0], {
                    handle: '.section-drag-handle',
                    animation: 150,
                    ghostClass: 'sortable-ghost',
                    onEnd: function () {
                        updateReportSectionOrder();
                        markUnsavedChanges();
                    }
                });
                $sectionList.data('sortable-initialized', true);
            }

            // Bind report section toggles with live preview update
            $('.report-section-item input[type="checkbox"]').off('change.reportSection').on('change.reportSection', function () {
                var $checkbox = $(this);
                var checkboxId = $checkbox.attr('id');
                var isChecked = $checkbox.is(':checked');

                // Update preview section visibility in real-time
                updateReportPreviewSection(checkboxId, isChecked);

                // Update the section item visual state
                var $sectionItem = $checkbox.closest('.report-section-item');
                if (isChecked) {
                    $sectionItem.removeClass('section-disabled');
                } else {
                    $sectionItem.addClass('section-disabled');
                }

                updateReportSettingsFromUI();
                markUnsavedChanges();
            });

            // Initialize preview state from current checkbox states
            initReportPreviewState();

            // Logo upload - Fixed: Use event delegation and proper click triggering
            $('#reportLogoUpload').off('click.logo').on('click.logo', function (e) {
                // Prevent triggering if clicking on the input itself
                if ($(e.target).is('#reportLogoInput')) return;

                e.preventDefault();
                e.stopPropagation();

                // Use native click to avoid jQuery issues
                var fileInput = document.getElementById('reportLogoInput');
                if (fileInput) {
                    fileInput.value = ''; // Reset to allow re-selecting same file
                    fileInput.click();
                }
            });

            $('#reportLogoInput').off('change.logo').on('change.logo', function () {
                var file = this.files[0];
                if (file) {
                    // Validate file type
                    if (!file.type.startsWith('image/')) {
                        abp.notify.warn(app.localize('InvalidFileType') || 'Please select an image file');
                        return;
                    }
                    // Validate file size (10MB raw - will be compressed)
                    if (file.size > 10 * 1024 * 1024) {
                        abp.notify.warn(app.localize('FileSizeTooLarge') || 'File size must be less than 10MB');
                        return;
                    }
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        var rawBase64 = e.target.result;
                        // Show preview immediately
                        $('#reportLogoPlaceholder')
                            .addClass('has-logo')
                            .html('<img src="' + rawBase64 + '" class="report-logo-preview" alt="Logo" /><span class="uploading-indicator"><i class="fas fa-spinner fa-spin"></i></span>');

                        // Compress image before uploading (max 800px for logo, JPEG quality 0.7)
                        compressImage(rawBase64, 800, 800, 0.7, function (compressedBase64) {
                            // Upload to Azure Blob
                            var checklistId = $('#ChecklistId').val() ? parseInt($('#ChecklistId').val()) : null;
                            _checklistDetailsService.uploadTemplateImage(compressedBase64, checklistId, 'report-logo')
                                .done(function (blobUrl) {
                                    // Store blob URL (not base64)
                                    checklistData.reportSettings.branding.logoUrl = blobUrl;
                                    $('#reportLogoPlaceholder').find('.uploading-indicator').remove();
                                    $('#reportLogoPlaceholder').html('<img src="' + blobUrl + '" class="report-logo-preview" alt="Logo" />');
                                    markUnsavedChanges();
                                    abp.notify.success(app.localize('LogoUploaded') || 'Logo uploaded successfully');
                                })
                                .fail(function () {
                                    // Fallback: keep compressed base64
                                    checklistData.reportSettings.branding.logoUrl = compressedBase64;
                                    $('#reportLogoPlaceholder').find('.uploading-indicator').remove();
                                    abp.notify.warn(app.localize('UploadFailed') || 'Blob upload failed, logo stored locally');
                                });
                        });
                    };
                    reader.onerror = function () {
                        abp.notify.error(app.localize('UploadFailed') || 'Failed to upload logo');
                    };
                    reader.readAsDataURL(file);
                }
            });

            // Color pickers
            $('#reportPrimaryColor').off('change.color').on('change.color', function () {
                var color = $(this).val();
                $('#reportPrimaryColorText').val(color);
                checklistData.reportSettings.branding.primaryColor = color;
                markUnsavedChanges();
            });

            $('#reportPrimaryColorText').off('change.color').on('change.color', function () {
                var color = $(this).val();
                if (/^#[0-9A-Fa-f]{6}$/.test(color)) {
                    $('#reportPrimaryColor').val(color);
                    checklistData.reportSettings.branding.primaryColor = color;
                    markUnsavedChanges();
                }
            });

            $('#reportSecondaryColor').off('change.color').on('change.color', function () {
                var color = $(this).val();
                $('#reportSecondaryColorText').val(color);
                checklistData.reportSettings.branding.secondaryColor = color;
                markUnsavedChanges();
            });

            $('#reportSecondaryColorText').off('change.color').on('change.color', function () {
                var color = $(this).val();
                if (/^#[0-9A-Fa-f]{6}$/.test(color)) {
                    $('#reportSecondaryColor').val(color);
                    checklistData.reportSettings.branding.secondaryColor = color;
                    markUnsavedChanges();
                }
            });

            // Page size
            $('#reportPageSize').off('change.format').on('change.format', function () {
                checklistData.reportSettings.format.pageSize = $(this).val();
                markUnsavedChanges();
            });

            // Orientation toggle
            $('.orientation-toggle .btn').off('click.orientation').on('click.orientation', function () {
                $('.orientation-toggle .btn').removeClass('active');
                $(this).addClass('active');
                checklistData.reportSettings.format.orientation = $(this).data('orientation');
                markUnsavedChanges();
            });

            // Page numbers and footer toggles
            $('#reportPageNumbers').off('change.format').on('change.format', function () {
                checklistData.reportSettings.format.includePageNumbers = $(this).is(':checked');
                markUnsavedChanges();
            });

            $('#reportFooter').off('change.format').on('change.format', function () {
                checklistData.reportSettings.format.includeFooter = $(this).is(':checked');
                // Also update footer preview visibility
                updateReportPreviewSection('reportFooter', $(this).is(':checked'));
                markUnsavedChanges();
            });
        }

        // Mapping between checkbox IDs and preview section IDs
        var reportSectionMapping = {
            'reportSectionHeader': 'previewSectionHeader',
            'reportSectionTitlePage': 'previewSectionTitlePage',
            'reportSectionSummary': 'previewSectionSummary',
            'reportSectionQA': 'previewSectionQA',
            'reportSectionFlagged': 'previewSectionFlagged',
            'reportSectionActions': 'previewSectionActions',
            'reportSectionMedia': 'previewSectionMedia',
            'reportSectionSignatures': 'previewSectionSignatures',
            'reportSectionScore': 'previewSectionScore',
            'reportFooter': 'previewSectionFooter'
        };

        // Update a single preview section's visibility with animation
        function updateReportPreviewSection(checkboxId, isVisible) {
            var previewSectionId = reportSectionMapping[checkboxId];
            if (previewSectionId) {
                var $previewSection = $('#' + previewSectionId);
                if (isVisible) {
                    $previewSection.removeClass('hidden');
                } else {
                    $previewSection.addClass('hidden');
                }
            }
        }

        // Initialize all preview sections based on current checkbox states
        function initReportPreviewState() {
            for (var checkboxId in reportSectionMapping) {
                var isChecked = $('#' + checkboxId).is(':checked');
                updateReportPreviewSection(checkboxId, isChecked);

                // Also update the section item visual state
                var $checkbox = $('#' + checkboxId);
                var $sectionItem = $checkbox.closest('.report-section-item');
                if (isChecked) {
                    $sectionItem.removeClass('section-disabled');
                } else {
                    $sectionItem.addClass('section-disabled');
                }
            }
        }

        function loadReportSettingsToUI() {
            var rs = checklistData.reportSettings;
            if (!rs) {
                // Initialize default report settings if not present
                checklistData.reportSettings = {
                    sections: {
                        header: true,
                        titlePageInfo: true,
                        summary: true,
                        questionsAnswers: true,
                        flaggedItems: true,
                        actions: true,
                        mediaGallery: true,
                        signatures: true,
                        score: true
                    },
                    sectionOrder: ['header', 'titlePageInfo', 'summary', 'questionsAnswers', 'flaggedItems', 'actions', 'mediaGallery', 'signatures', 'score'],
                    branding: {
                        logoUrl: '',
                        primaryColor: '#6366f1',
                        secondaryColor: '#1e293b'
                    },
                    format: {
                        pageSize: 'A4',
                        orientation: 'portrait',
                        includePageNumbers: true,
                        includeFooter: true
                    }
                };
                rs = checklistData.reportSettings;
            }

            // Load section toggles
            if (rs.sections) {
                $('#reportSectionHeader').prop('checked', rs.sections.header !== false);
                $('#reportSectionTitlePage').prop('checked', rs.sections.titlePageInfo !== false);
                $('#reportSectionSummary').prop('checked', rs.sections.summary !== false);
                $('#reportSectionQA').prop('checked', rs.sections.questionsAnswers !== false);
                $('#reportSectionFlagged').prop('checked', rs.sections.flaggedItems !== false);
                $('#reportSectionActions').prop('checked', rs.sections.actions !== false);
                $('#reportSectionMedia').prop('checked', rs.sections.mediaGallery !== false);
                $('#reportSectionSignatures').prop('checked', rs.sections.signatures !== false);
                $('#reportSectionScore').prop('checked', rs.sections.score !== false);
            }

            // Reorder sections based on sectionOrder
            if (rs.sectionOrder && rs.sectionOrder.length > 0) {
                var $sectionList = $('.report-section-list');
                rs.sectionOrder.forEach(function (sectionKey) {
                    var $item = $sectionList.find('[data-section="' + sectionKey + '"]');
                    if ($item.length) {
                        $sectionList.append($item);
                    }
                });
            }

            // Load branding
            if (rs.branding) {
                if (rs.branding.logoUrl) {
                    $('#reportLogoPlaceholder')
                        .addClass('has-logo')
                        .html('<img src="' + rs.branding.logoUrl + '" class="report-logo-preview" />');
                }
                $('#reportPrimaryColor').val(rs.branding.primaryColor || '#6366f1');
                $('#reportPrimaryColorText').val(rs.branding.primaryColor || '#6366f1');
                $('#reportSecondaryColor').val(rs.branding.secondaryColor || '#1e293b');
                $('#reportSecondaryColorText').val(rs.branding.secondaryColor || '#1e293b');
            }

            // Load format
            if (rs.format) {
                $('#reportPageSize').val(rs.format.pageSize || 'A4');
                $('.orientation-toggle .btn').removeClass('active');
                $('.orientation-toggle .btn[data-orientation="' + (rs.format.orientation || 'portrait') + '"]').addClass('active');
                $('#reportPageNumbers').prop('checked', rs.format.includePageNumbers !== false);
                $('#reportFooter').prop('checked', rs.format.includeFooter !== false);
            }
        }

        function updateReportSettingsFromUI() {
            // Update sections from checkboxes
            checklistData.reportSettings.sections = {
                header: $('#reportSectionHeader').is(':checked'),
                titlePageInfo: $('#reportSectionTitlePage').is(':checked'),
                summary: $('#reportSectionSummary').is(':checked'),
                questionsAnswers: $('#reportSectionQA').is(':checked'),
                flaggedItems: $('#reportSectionFlagged').is(':checked'),
                actions: $('#reportSectionActions').is(':checked'),
                mediaGallery: $('#reportSectionMedia').is(':checked'),
                signatures: $('#reportSectionSignatures').is(':checked'),
                score: $('#reportSectionScore').is(':checked')
            };
        }

        function updateReportSectionOrder() {
            var order = [];
            $('.report-section-list .report-section-item').each(function () {
                order.push($(this).data('section'));
            });
            checklistData.reportSettings.sectionOrder = order;
        }

        // Utility: Generate GUID
        function generateGuid() {
            return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
                var r = Math.random() * 16 | 0;
                var v = c === 'x' ? r : (r & 0x3 | 0x8);
                return v.toString(16);
            });
        }

        // Utility: Escape HTML
        function escapeHtml(text) {
            if (!text) return '';
            var div = document.createElement('div');
            div.textContent = text;
            return div.innerHTML;
        }

        // Initialize on page load
        init();
    });
})();
