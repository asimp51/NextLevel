(function ($) {
    app.modals.AIGenerateChecklistModal = function () {
        var _modalManager;
        var _generatedChecklist = null;
        var _loadingInterval = null;
        var _currentStep = 1;
        var _progressValue = 0;

        // Loading tips that cycle through
        var _loadingTips = [
            app.localize('AITipAnalyzing') || 'AI is analyzing your requirements...',
            app.localize('AITipCreating') || 'Creating questions tailored to your industry...',
            app.localize('AITipStructuring') || 'Structuring checklist sections...',
            app.localize('AITipCompliance') || 'Adding compliance references...',
            app.localize('AITipOptimizing') || 'Optimizing question flow...',
            app.localize('AITipFinalizing') || 'Finalizing checklist structure...',
            app.localize('AITipAlmostThere') || 'Almost there...'
        ];

        // Status messages for each step
        var _stepMessages = {
            1: app.localize('AIAnalyzingRequirements') || 'Analyzing your requirements...',
            2: app.localize('AIProcessingIndustry') || 'Processing industry standards...',
            3: app.localize('AIGeneratingQuestions') || 'Generating questions and sections...',
            4: app.localize('AIFinalizingChecklist') || 'Finalizing your checklist...'
        };

        this.init = function (modalManager) {
            _modalManager = modalManager;

            // Question count slider
            $('#TargetQuestionCount').on('input', function () {
                $('#QuestionCountDisplay').text($(this).val());
            });

            // Generate button
            $('#GenerateWithAIBtn').on('click', function () {
                generateChecklist();
            });

            // Apply button
            $('#ApplyGeneratedBtn').on('click', function () {
                applyGeneratedChecklist();
            });

            // Allow Ctrl+Enter to generate
            $('#AIDescription').on('keydown', function (e) {
                if (e.ctrlKey && e.keyCode === 13) {
                    generateChecklist();
                }
            });
        };

        function showLoadingOverlay() {
            // Reset state
            _currentStep = 1;
            _progressValue = 0;

            // Reset UI
            $('#AIProgressFill').css('width', '0%');
            $('.ai-step').removeClass('active completed');
            $('.ai-step[data-step="1"]').addClass('active');
            $('#AILoadingStatus').text(_stepMessages[1]);
            $('#AITipText').text(_loadingTips[0]);

            // Show overlay with fade
            $('#AILoadingOverlay').fadeIn(300);
            $('#GenerateWithAIBtn').prop('disabled', true);

            // Start progress simulation
            startProgressSimulation();
        }

        function hideLoadingOverlay() {
            // Stop simulation
            if (_loadingInterval) {
                clearInterval(_loadingInterval);
                _loadingInterval = null;
            }

            // Complete the progress bar
            $('#AIProgressFill').css('width', '100%');

            // Mark all steps as completed
            $('.ai-step').removeClass('active').addClass('completed');

            // Short delay then hide
            setTimeout(function() {
                $('#AILoadingOverlay').fadeOut(300);
                $('#GenerateWithAIBtn').prop('disabled', false);
            }, 500);
        }

        function startProgressSimulation() {
            var tipIndex = 0;
            var tickCount = 0;

            _loadingInterval = setInterval(function() {
                tickCount++;

                // Update progress bar (simulate progress up to 90%)
                if (_progressValue < 90) {
                    _progressValue += Math.random() * 3 + 1;
                    if (_progressValue > 90) _progressValue = 90;
                    $('#AIProgressFill').css('width', _progressValue + '%');
                }

                // Update steps based on progress
                var newStep = Math.min(4, Math.floor(_progressValue / 25) + 1);
                if (newStep !== _currentStep) {
                    // Mark previous step as completed
                    $('.ai-step[data-step="' + _currentStep + '"]').removeClass('active').addClass('completed');
                    // Activate new step
                    _currentStep = newStep;
                    $('.ai-step[data-step="' + _currentStep + '"]').addClass('active');
                    // Update status message
                    $('#AILoadingStatus').text(_stepMessages[_currentStep]);
                }

                // Cycle through tips every 3 seconds
                if (tickCount % 6 === 0) {
                    tipIndex = (tipIndex + 1) % _loadingTips.length;
                    $('#AITipText').fadeOut(200, function() {
                        $(this).text(_loadingTips[tipIndex]).fadeIn(200);
                    });
                }
            }, 500);
        }

        function generateChecklist() {
            var description = $('#AIDescription').val();
            if (!description || description.trim().length < 10) {
                abp.message.warn(app.localize('PleaseProvideDescription') || 'Please provide a description of at least 10 characters.');
                return;
            }

            var input = {
                description: description,
                industry: $('#AIIndustry').val(),
                language: $('#AILanguage').val(),
                includeComplianceStandards: $('#IncludeComplianceStandards').is(':checked'),
                includeScoring: $('#IncludeScoring').is(':checked'),
                includeMediaCapture: $('#IncludeMediaCapture').is(':checked'),
                targetQuestionCount: parseInt($('#TargetQuestionCount').val())
            };

            // Show modern loading overlay
            showLoadingOverlay();
            $('#ApplyGeneratedBtn').hide();

            console.log('AI Generation Input:', input);

            abp.ajax({
                url: abp.appPath + 'App/Inspections/GenerateChecklistWithAI',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(input)
            }).done(function (response) {
                console.log('AI Generation Response:', response);
                if (response.success) {
                    debugger
                    _generatedChecklist = response.result.result;
                    showPreview(_generatedChecklist);
                    $('#GenerateWithAIBtn').html('<i class="fas fa-redo mr-1"></i>' + (app.localize('Regenerate') || 'Regenerate'));
                    $('#ApplyGeneratedBtn').show();
                    abp.notify.success(app.localize('ChecklistGenerated') || 'Checklist generated successfully!');
                } else {
                    console.error('AI Generation Failed:', response.message);
                    abp.message.error(response.message || app.localize('AIGenerationFailed') || 'Failed to generate checklist');
                }
            }).fail(function (error) {
                console.error('AI Generation AJAX Error:', error);
                abp.message.error(app.localize('AIGenerationFailed') || 'Failed to generate checklist. Please try again.');
            }).always(function () {
                hideLoadingOverlay();
            });
        }

        function showPreview(checklist) {
            var html = '<div class="generated-checklist-preview">';
            html += '<h5>' + escapeHtml(checklist.checklistName || 'Generated Checklist') + '</h5>';
            html += '<p class="text-muted mb-2">' + escapeHtml(checklist.description || '') + '</p>';

            if (checklist.metadata) {
                html += '<div class="preview-stats">';
                html += '<span class="badge badge-primary"><i class="fas fa-file-alt mr-1"></i>' + (checklist.metadata.totalPages || 0) + ' ' + (app.localize('Pages') || 'Pages') + '</span> ';
                html += '<span class="badge badge-info"><i class="fas fa-layer-group mr-1"></i>' + (checklist.metadata.totalSections || 0) + ' ' + (app.localize('Sections') || 'Sections') + '</span> ';
                html += '<span class="badge badge-success"><i class="fas fa-question-circle mr-1"></i>' + (checklist.metadata.totalQuestions || 0) + ' ' + (app.localize('Questions') || 'Questions') + '</span>';
                html += '</div>';
            }

            // Show pages summary
            if (checklist.pages && checklist.pages.length > 0) {
                html += '<div class="pages-summary mt-3">';
                checklist.pages.forEach(function (page, i) {
                    html += '<div class="page-summary-item">';
                    html += '<strong>';
                    if (page.isTitlePage) {
                        html += '<i class="fas fa-bookmark text-primary mr-1"></i>' + (app.localize('TitlePage') || 'Title Page');
                    } else {
                        html += '<i class="fas fa-file mr-1"></i>' + (app.localize('Page') || 'Page') + ' ' + (i + 1);
                    }
                    html += ':</strong> ' + escapeHtml(page.title || 'Untitled');

                    var questionCount = 0;
                    if (page.items) {
                        page.items.forEach(function (item) {
                            if (item.questions) questionCount += item.questions.length;
                        });
                    }
                    html += ' <small class="text-muted">(' + questionCount + ' ' + (app.localize('questions') || 'questions') + ')</small>';
                    html += '</div>';
                });
                html += '</div>';
            }

            html += '</div>';

            $('#AIGenerationPreview').show().find('.preview-content').html(html);
        }

        function applyGeneratedChecklist() {
            if (!_generatedChecklist) return;

            // Convert to Visual Builder format
            var checklistData = convertToVisualBuilderFormat(_generatedChecklist);

            // Close modal
            _modalManager.close();

            // Trigger custom event with the generated data
            $(document).trigger('ai:checklist:generated', [
                checklistData,
                _generatedChecklist.checklistName || 'Generated Checklist',
                _generatedChecklist.description || ''
            ]);
        }

        function convertToVisualBuilderFormat(aiOutput) {
            // Convert AI output to the format expected by ChecklistVisualBuilder
            return {
                titles: (aiOutput.pages || []).map(function (page) {
                    return {
                        title: page.title || '',
                        description: page.description || '',
                        isTitlePage: page.isTitlePage || false,
                        items: (page.items || []).map(function (item) {
                            if (item.type === 'section') {
                                return {
                                    type: 'section',
                                    subtitle: item.subtitle || '',
                                    isRepeat: item.isRepeat || false,
                                    questions: (item.questions || []).map(convertQuestion)
                                };
                            } else {
                                return convertQuestion(item);
                            }
                        })
                    };
                })
            };
        }

        function convertQuestion(q) {
            return {
                question: q.question || '',
                responseType: q.responseType || 'yesnona',
                required: q.required || false,
                isTitleField: q.isTitleField || false,
                options: q.options || getDefaultOptions(q.responseType),
                settings: q.settings || {},
                rationale: q.rationale || '',
                complianceReference: q.complianceReference || ''
            };
        }

        function getDefaultOptions(responseType) {
            var yesNoNA = [
                { text: app.localize('Yes') || 'Yes', color: '#28a745', score: 1, flagged: false },
                { text: app.localize('No') || 'No', color: '#dc3545', score: 0, flagged: true },
                { text: app.localize('NA') || 'N/A', color: '#6c757d', score: null, flagged: false }
            ];

            switch (responseType) {
                case 'yesno':
                    return yesNoNA.slice(0, 2);
                case 'yesnona':
                case 'safeunsafe':
                case 'passfail':
                case 'compliant':
                    return yesNoNA;
                default:
                    return [];
            }
        }

        function escapeHtml(text) {
            if (!text) return '';
            var div = document.createElement('div');
            div.textContent = text;
            return div.innerHTML;
        }
    };
})(jQuery);
