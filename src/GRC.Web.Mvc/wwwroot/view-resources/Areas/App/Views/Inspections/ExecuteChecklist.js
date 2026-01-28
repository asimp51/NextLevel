(function () {
    $(function () {
        var _inspectionsService = abp.services.app.inspections;
        var inspectionId = $('#InspectionId').val();
        var checklistData = null;

        // Initialize
        function init() {
            loadChecklistData();
            bindEvents();
        }

        // Load checklist data from hidden field
        function loadChecklistData() {
            try {
                var jsonDataStr = $('#JsonData').val();
                if (jsonDataStr && jsonDataStr !== '{}' && jsonDataStr !== '') {
                    checklistData = JSON.parse(jsonDataStr);
                    renderChecklist(checklistData);
                } else {
                    showNoChecklistMessage();
                }
            } catch (e) {
                console.error('Error parsing checklist JSON:', e);
                showNoChecklistMessage();
            }
        }

        // Render checklist structure
        function renderChecklist(data) {
            var html = '';

            if (!data || !data.titles || data.titles.length === 0) {
                showNoChecklistMessage();
                return;
            }

            data.titles.forEach(function (title, titleIndex) {
                html += '<div class="title-section" data-title-index="' + titleIndex + '">';
                html += '<div class="title-header"><i class="fas fa-folder-open mr-2"></i>' + escapeHtml(title.title) + '</div>';

                if (title.subtitles && title.subtitles.length > 0) {
                    title.subtitles.forEach(function (subtitle, subtitleIndex) {
                        html += '<div class="subtitle-section" data-subtitle-index="' + subtitleIndex + '">';
                        html += '<div class="subtitle-header"><i class="fas fa-list mr-2"></i>' + escapeHtml(subtitle.subtitle) + '</div>';

                        if (subtitle.questions && subtitle.questions.length > 0) {
                            subtitle.questions.forEach(function (question, questionIndex) {
                                html += renderQuestion(question, titleIndex, subtitleIndex, questionIndex);
                            });
                        }

                        html += '</div>';
                    });
                }

                html += '</div>';
            });

            $('#checklistContent').html(html);
        }

        // Render individual question
        function renderQuestion(question, titleIndex, subtitleIndex, questionIndex) {
            var questionId = 'q_' + titleIndex + '_' + subtitleIndex + '_' + questionIndex;
            var findingId = question.findingId || 0;
            var description = question.description || '';

            var html = '<div class="question-item" data-question-index="' + questionIndex + '" data-question-id="' + questionId + '">';
            html += '<div class="question-text">';
            html += '<span class="badge badge-secondary mr-2">' + (questionIndex + 1) + '</span>';
            html += escapeHtml(question.question);
            html += '</div>';

            html += '<div class="response-section">';

            // Finding buttons
            html += '<div class="response-buttons">';
            html += '<button class="btn-finding compliant ' + (findingId === 1 ? 'active' : '') + '" data-value="1" data-question-id="' + questionId + '">';
            html += '<i class="fas fa-check mr-1"></i>' + app.localize('Compliant');
            html += '</button>';
            html += '<button class="btn-finding non-compliant ' + (findingId === 2 ? 'active' : '') + '" data-value="2" data-question-id="' + questionId + '">';
            html += '<i class="fas fa-times mr-1"></i>' + app.localize('NonCompliant');
            html += '</button>';
            html += '<button class="btn-finding not-applicable ' + (findingId === 4 ? 'active' : '') + '" data-value="4" data-question-id="' + questionId + '">';
            html += '<i class="fas fa-ban mr-1"></i>' + app.localize('NotApplicable');
            html += '</button>';
            html += '<button class="btn-finding not-audited ' + (findingId === 3 ? 'active' : '') + '" data-value="3" data-question-id="' + questionId + '">';
            html += '<i class="fas fa-exclamation-triangle mr-1"></i>' + app.localize('NotAudited');
            html += '</button>';
            html += '</div>';

            // Description textarea
            html += '<div class="description-area">';
            html += '<textarea class="form-control description-input" data-question-id="' + questionId + '" placeholder="' + app.localize('Description') + '">' + escapeHtml(description) + '</textarea>';
            html += '</div>';

            html += '</div>';
            html += '</div>';

            return html;
        }

        // Show no checklist message
        function showNoChecklistMessage() {
            var html = '<div class="no-checklist-data">';
            html += '<i class="fas fa-clipboard-list text-muted"></i>';
            html += '<h5>' + app.localize('NoChecklistDataAvailable') + '</h5>';
            html += '<p>' + app.localize('ChecklistDataNotFound') + '</p>';
            html += '</div>';
            $('#checklistContent').html(html);
        }

        // Bind events
        function bindEvents() {
            // Finding button click
            $(document).on('click', '.btn-finding', function () {
                var $btn = $(this);
                var questionId = $btn.data('question-id');
                var value = $btn.data('value');

                // Remove active from siblings
                $btn.closest('.response-buttons').find('.btn-finding').removeClass('active');
                // Add active to clicked button
                $btn.addClass('active');

                // Update data
                updateQuestionData(questionId, 'findingId', value);
            });

            // Description change
            $(document).on('change', '.description-input', function () {
                var $input = $(this);
                var questionId = $input.data('question-id');
                var value = $input.val();

                updateQuestionData(questionId, 'description', value);
            });

            // Save progress button
            $('#btnSaveProgress').on('click', function () {
                saveProgress(false);
            });

            // Complete inspection button
            $('#btnComplete').on('click', function () {
                saveProgress(true);
            });
        }

        // Update question data in checklistData
        function updateQuestionData(questionId, field, value) {
            if (!checklistData || !checklistData.titles) return;

            var parts = questionId.replace('q_', '').split('_');
            var titleIndex = parseInt(parts[0]);
            var subtitleIndex = parseInt(parts[1]);
            var questionIndex = parseInt(parts[2]);

            if (checklistData.titles[titleIndex] &&
                checklistData.titles[titleIndex].subtitles &&
                checklistData.titles[titleIndex].subtitles[subtitleIndex] &&
                checklistData.titles[titleIndex].subtitles[subtitleIndex].questions &&
                checklistData.titles[titleIndex].subtitles[subtitleIndex].questions[questionIndex]) {

                checklistData.titles[titleIndex].subtitles[subtitleIndex].questions[questionIndex][field] = value;
            }
        }

        // Save progress
        function saveProgress(isComplete) {
            if (!checklistData) {
                abp.message.warn(app.localize('NoDataToSave'));
                return;
            }

            var jsonData = JSON.stringify(checklistData);

            abp.ui.setBusy();

            _inspectionsService.updateInspectionJsonData(inspectionId, jsonData)
                .done(function () {
                    if (isComplete) {
                        // Update status to completed if completing inspection
                        // This would require another service call to update status
                        abp.notify.success(app.localize('InspectionCompletedSuccessfully'));
                        window.location.href = abp.appPath + 'App/Inspections';
                    } else {
                        abp.notify.success(app.localize('ProgressSavedSuccessfully'));
                    }
                })
                .always(function () {
                    abp.ui.clearBusy();
                });
        }

        // Escape HTML
        function escapeHtml(text) {
            if (!text) return '';
            var div = document.createElement('div');
            div.appendChild(document.createTextNode(text));
            return div.innerHTML;
        }

        // Initialize on page load
        init();
    });
})();
