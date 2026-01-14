(function ($) {
    app.modals.CreateMultipleAuditsModal = function () {
        // Services
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;

        // Modal management
        var _modalManager;
        var _modalForm;

        // State
        var _dateRangeCounter = 0;
        var _sourceAuditId = 0;

        // Constants
        var DATE_FORMAT = 'DD/MM/YYYY';

        // DOM Selectors
        var SELECTORS = {
            FORM: 'form',
            DATE_RANGES_CONTAINER: '#date-ranges-container',
            ADD_DATE_RANGE_BUTTON: '#AddDateRangeButton',
            SOURCE_AUDIT_ID: '#SourceAuditId',
            TOTAL_AUDITS_COUNT: '#TotalAuditsCount',
            DATE_RANGE_ITEM: '.date-range-item',
            DATE_RANGE_PICKER: '.date-range-picker-multiple',
            REMOVE_BUTTON: '.btn-remove'
        };

        // Source audit display elements
        var SOURCE_FIELDS = {
            AUTO_CODE: '#SourceAutoCode',
            AUDIT_TYPE: '#SourceAuditType',
            DEPARTMENT_COUNT: '#SourceDepartmentCount',
            CRITERIA_COUNT: '#SourceCriteriaCount',
            AUDIT_LOCATION: '#SourceAuditLocation',
            AUDIT_PURPOSE: '#SourceAuditPurpose'
        };

        // Public methods - ASP.NET Zero Modal Lifecycle
        this.init = function (modalManager, sourceAuditId) {
            _modalManager = modalManager;
            _modalForm = _modalManager.getModal().find(SELECTORS.FORM);
            _sourceAuditId = sourceAuditId;

            _initializeFormValidation();
            _initializeEventHandlers();
            _resetForm();
            _loadSourceAuditData();
        };

        this.save = function () {
            if (!_modalForm.valid()) {
                return;
            }
            debugger
            var input = _prepareSaveData();
            if (!input) {
                return;
            }

            _saveMultipleAudits(input);
        };

        // Private methods
        // Note: Culture initialization is now handled by the helper function

        function _initializeFormValidation() {
            _modalForm.validate({
                rules: {
                    // Custom validation rules will be added dynamically
                },
                messages: {
                    // Custom validation messages
                }
            });
        }

        function _initializeEventHandlers() {
            // Form submit event - prevent default and call save method
            _modalForm.off('submit').on('submit', function(e) {
                e.preventDefault();
                _modalManager.setBusy(true);
                _modalManager.getModal().data('modal-manager').save();
            });

            // Add date range button
            $(SELECTORS.ADD_DATE_RANGE_BUTTON).off('click').on('click', _addDateRange);

            // Remove date range button (delegated event)
            $(document).off('click', SELECTORS.REMOVE_BUTTON).on('click', SELECTORS.REMOVE_BUTTON, _removeDateRange);
        }

        function _resetForm() {
            _dateRangeCounter = 0;
            $(SELECTORS.DATE_RANGES_CONTAINER).empty();
            $(SELECTORS.SOURCE_AUDIT_ID).val(_sourceAuditId);
            _addDateRange(); // Add initial date range
        }

        function _loadSourceAuditData() {
            _internalAuditSchedulesService.getAuditTemplateData({
                id: _sourceAuditId.sourceAuditId
            }).done(function (result) {
                _populateSourceAuditFields(result);
            })
            .fail(function (error) {
                abp.notify.error(app.localize('FailedToLoadAuditData'));
            });
        }

        function _populateSourceAuditFields(auditData) {
            $(SOURCE_FIELDS.AUTO_CODE).text(auditData.autoCode);
            $(SOURCE_FIELDS.AUDIT_TYPE).text(auditData.auditTypeName);

            // Format: "Departments (5): Dept1, Dept2, Dept3"
            var departmentDisplay = auditData.departmentCount +
                (auditData.departmentNames && auditData.departmentNames.length > 0
                    ? ': ' + auditData.departmentNames.join(', ')
                    : '');
            $(SOURCE_FIELDS.DEPARTMENT_COUNT).text(departmentDisplay);

            // Format: "Audit Criteria (3): Criteria1, Criteria2, Criteria3"
            var criteriaDisplay = auditData.criteriaCount +
                (auditData.criteriaNames && auditData.criteriaNames.length > 0
                    ? ': ' + auditData.criteriaNames.join(', ')
                    : '');
            $(SOURCE_FIELDS.CRITERIA_COUNT).text(criteriaDisplay);

            $(SOURCE_FIELDS.AUDIT_LOCATION).text(auditData.auditLocation || '-');
            $(SOURCE_FIELDS.AUDIT_PURPOSE).text(auditData.auditPurpose || '-');
        }

        function _addDateRange() {
            _dateRangeCounter++;
            var dateRangeId = 'dateRange_' + _dateRangeCounter;

            var dateRangeHtml = _createDateRangeHtml(_dateRangeCounter, dateRangeId);
            $(SELECTORS.DATE_RANGES_CONTAINER).append(dateRangeHtml);

            _initializeDateRangePicker(dateRangeId);
            _updateRemoveButtonVisibility();
            _updateSummary();
        }

        function _createDateRangeHtml(index, dateRangeId) {
            return `
                <div class="date-range-item" data-index="${index}">
                    <input type="text" 
                           id="${dateRangeId}" 
                           name="dateRange[]" 
                           class="form-control date-range-picker-multiple" 
                           placeholder="${app.localize('SelectDateRange')}" 
                           required />
                    <button type="button" 
                            class="btn btn-sm btn-danger btn-remove" 
                            data-index="${index}">
                        <i class="fal fa-trash"></i>
                    </button>
                </div>
            `;
        }

        function _initializeDateRangePicker(dateRangeId) {
            // Initialize using Flatpickr with same-day selection allowed
            app.initFlatpickr('#' + dateRangeId, {
                allowFutureDate: true,
                dateFormat: 'd/m/Y',
                mode: 'range',
                // Allow selecting same date for from and to (single-day audits)
                minDate: null,
                onReady: function(selectedDates, dateStr, instance) {
                    // Ensure clicking the same date twice is allowed
                    instance.config.minRangeDate = 0;
                }
            }, function(selectedDates, dateStr, instance) {
                // Update summary when dates are selected
                _updateSummary();
            });
        }

        function _onDateRangeApplied(ev, picker) {
            // Legacy function - kept for compatibility but not used with Flatpickr
            var dateRange = picker.startDate.format(DATE_FORMAT) + ' - ' + picker.endDate.format(DATE_FORMAT);
            $(this).val(dateRange);
            _updateSummary();
        }

        function _onDateRangeCancelled(ev, picker) {
            // Legacy function - kept for compatibility but not used with Flatpickr
            $(this).val('');
            _updateSummary();
        }

        function _removeDateRange() {
            var index = $(this).data('index');
            $(SELECTORS.DATE_RANGE_ITEM + '[data-index="' + index + '"]').remove();

            _updateRemoveButtonVisibility();
            _updateSummary();
        }

        function _updateRemoveButtonVisibility() {
            var hasMultipleRanges = $(SELECTORS.DATE_RANGE_ITEM).length > 1;
            $(SELECTORS.REMOVE_BUTTON).toggle(hasMultipleRanges);
        }

        function _updateSummary() {
            var filledDateRanges = $(SELECTORS.DATE_RANGE_PICKER).filter(function () {
                return $(this).val().trim() !== '';
            }).length;

            $(SELECTORS.TOTAL_AUDITS_COUNT).text(filledDateRanges);
        }

        function _prepareSaveData() {
            var tentativeDates = _collectTentativeDates();

            if (tentativeDates.length === 0) {
                abp.message.error(app.localize('PleaseAddAtLeastOneDateRange'));
                return null;
            }

            // Extract the actual ID - _sourceAuditId is the object passed to init
            var auditId = typeof _sourceAuditId === 'object' && _sourceAuditId.sourceAuditId
                ? _sourceAuditId.sourceAuditId
                : _sourceAuditId;

            return {
                sourceAuditId: auditId,
                tentativeDates: tentativeDates
            };
        }

        function _collectTentativeDates() {
            var dates = [];
            $(SELECTORS.DATE_RANGE_PICKER).each(function () {
                var dateValue = $(this).val().trim();
                if (dateValue) {
                    debugger
                    // Check if it's a range or single date
                    // Flatpickr range mode returns "dd/mm/yyyy to dd/mm/yyyy"
                    if (dateValue.includes(' to ')) {
                        var dateParts = dateValue.split(' to ');
                        // If both dates are the same, only add once (single-day audit)
                        if (dateParts[0].trim() === dateParts[1].trim()) {
                            dates.push(dateParts[0].trim());
                        } else {
                            // Different dates, keep as range
                            dates.push(dateValue);
                        }
                    } else {
                        // Single date, add as is
                        dates.push(dateValue);
                    }
                }
            });
            return dates;
        }

        function _saveMultipleAudits(input) {
            abp.ui.setBusy();

            _internalAuditSchedulesService.createMultipleFromTemplate(input)
                .done(function (result) {
                    _onSaveSuccess(input.tentativeDates.length);
                })
                .fail(function (error) {
                    abp.notify.error(error.message || app.localize('SaveFailed'));
                })
                .always(function () {
                    abp.ui.clearBusy();
                });
        }

        function _onSaveSuccess(auditsCount) {
            abp.notify.success(app.localize('SavedSuccessfully'));
            abp.notify.info(app.localize('MultipleAuditsCreatedSuccess', auditsCount));

            _modalManager.close();
            abp.event.trigger('app.createOrEditInternalAuditScheduleModalSaved');
        }
    };
})(jQuery);