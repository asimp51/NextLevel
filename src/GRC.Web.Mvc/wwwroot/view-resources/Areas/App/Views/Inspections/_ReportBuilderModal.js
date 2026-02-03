(function () {
    app.modals.ReportBuilderModal = function () {
        var _modalManager;
        var _$form;
        var _inspectionId;
        var _inspectionsService = abp.services.app.inspections;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            _$form = _modalManager.getModal().find('form');

            _inspectionId = _modalManager.getArgs().inspectionId;
            $('#InspectionId').val(_inspectionId);

            initToggleHandlers();
            initQuickActions();
            initPreviewButton();

            // Load existing settings
            loadReportSettings();
        };

        function loadReportSettings() {
            abp.ui.setBusy(_modalManager.getModal());

            _inspectionsService.getReportSettings(_inspectionId)
                .done(function (result) {
                    if (result && result.reportSettings) {
                        try {
                            var settings = JSON.parse(result.reportSettings);
                            // Apply settings to checkboxes
                            $('#includeHeader').prop('checked', settings.header !== false).trigger('change');
                            $('#includeDetails').prop('checked', settings.details !== false).trigger('change');
                            $('#includeSummary').prop('checked', settings.summary !== false).trigger('change');
                            $('#includeQuestions').prop('checked', settings.questions !== false).trigger('change');
                            $('#includeNotes').prop('checked', settings.notes !== false).trigger('change');
                            $('#includeMedia').prop('checked', settings.media !== false).trigger('change');
                            $('#includeActions').prop('checked', settings.actions !== false).trigger('change');
                            $('#includeSignatures').prop('checked', settings.signatures !== false).trigger('change');
                            $('#includeFooter').prop('checked', settings.footer !== false).trigger('change');

                            // Show if using defaults
                            if (result.isDefault) {
                                $('#defaultSettingsInfo').show();
                            }
                        } catch (e) {
                            console.error('Error parsing report settings:', e);
                        }
                    }
                })
                .always(function () {
                    abp.ui.clearBusy(_modalManager.getModal());
                });
        }

        function initToggleHandlers() {
            // Update preview when toggles change
            var $modal = _modalManager.getModal();

            $modal.find('.section-toggle input[type="checkbox"]').each(function() {
                var $checkbox = $(this);
                var checkboxId = $checkbox.attr('id');
                var sectionId = checkboxId.replace('include', 'preview');

                console.log('ReportBuilder: Binding toggle for:', checkboxId, '-> preview:', sectionId);

                $checkbox.on('change', function () {
                    var $section = $modal.find('#' + sectionId);
                    console.log('ReportBuilder: Toggle changed:', checkboxId, 'checked:', $(this).is(':checked'), 'preview element found:', $section.length > 0);

                    if ($(this).is(':checked')) {
                        $section.removeClass('hidden');
                        $(this).closest('.section-toggle').removeClass('disabled');
                    } else {
                        $section.addClass('hidden');
                        $(this).closest('.section-toggle').addClass('disabled');
                    }
                });
            });

            console.log('ReportBuilder: Toggle handlers initialized');
        }

        function initQuickActions() {
            var $modal = _modalManager.getModal();

            $modal.find('#selectAllSections').on('click', function () {
                $modal.find('.section-toggle input[type="checkbox"]').prop('checked', true).trigger('change');
            });

            $modal.find('#deselectAllSections').on('click', function () {
                $modal.find('.section-toggle input[type="checkbox"]').prop('checked', false).trigger('change');
            });
        }

        function initPreviewButton() {
            var $modal = _modalManager.getModal();

            $modal.find('#previewReportBtn').on('click', function () {
                var sections = getSelectedSections();
                var url = abp.appPath + 'App/Inspections/DynamicReport?inspectionId=' + _inspectionId +
                    '&sections=' + encodeURIComponent(JSON.stringify(sections));
                window.open(url, '_blank');
            });
        }

        function getSelectedSections() {
            var $modal = _modalManager.getModal();
            return {
                header: $modal.find('#includeHeader').is(':checked'),
                details: $modal.find('#includeDetails').is(':checked'),
                summary: $modal.find('#includeSummary').is(':checked'),
                questions: $modal.find('#includeQuestions').is(':checked'),
                notes: $modal.find('#includeNotes').is(':checked'),
                media: $modal.find('#includeMedia').is(':checked'),
                actions: $modal.find('#includeActions').is(':checked'),
                signatures: $modal.find('#includeSignatures').is(':checked'),
                footer: $modal.find('#includeFooter').is(':checked')
            };
        }

        this.save = function () {
            var sections = getSelectedSections();
            var reportSettings = JSON.stringify(sections);

            // Save settings to database
            abp.ui.setBusy(_modalManager.getModal());

            _inspectionsService.saveReportSettings({
                inspectionId: _inspectionId,
                reportSettings: reportSettings
            })
            .done(function () {
                abp.notify.success(app.localize('SavedSuccessfully'));

                // Navigate to dynamic report page with selected sections
                var url = abp.appPath + 'App/Inspections/DynamicReport?inspectionId=' + _inspectionId +
                    '&sections=' + encodeURIComponent(reportSettings);
                window.open(url, '_blank');

                _modalManager.close();
            })
            .fail(function (error) {
                abp.notify.error(error.message || app.localize('SaveFailed'));
            })
            .always(function () {
                abp.ui.clearBusy(_modalManager.getModal());
            });
        };
    };
})();
