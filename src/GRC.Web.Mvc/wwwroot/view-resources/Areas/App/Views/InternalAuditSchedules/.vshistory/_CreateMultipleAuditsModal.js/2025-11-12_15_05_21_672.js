(function ($) {
    app.modals.CreateMultipleAuditsModal = function () {
        // Services
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;

        // Modal management
        var _modalManager;
        var _modalForm;

        // State
        var _currentCulture = abp.localization.currentCulture.name;
        var _dateRangeCounter = 0;
        var _sourceAuditId = 0;

        // Constants
        var DATE_FORMAT = 'DD/MM/YYYY';
        var LOCALES = {
            en: {
                format: DATE_FORMAT,
                separator: ' - ',
                applyLabel: 'Apply',
                cancelLabel: 'Cancel',
                fromLabel: 'From',
                toLabel: 'To',
                customRangeLabel: 'Custom',
                weekLabel: 'W',
                daysOfWeek: moment.weekdaysMin(),
                monthNames: moment.monthsShort(),
                firstDay: moment.localeData().firstDayOfWeek()
            },
            ar: {
                format: DATE_FORMAT,
                separator: ' - ',
                applyLabel: 'تطبيق',
                cancelLabel: 'إلغاء',
                fromLabel: 'من',
                toLabel: 'إلى',
                customRangeLabel: 'مخصص',
                weekLabel: 'أسبوع',
                daysOfWeek: ['أحد', 'اثنين', 'ثلاثاء', 'أربعاء', 'خميس', 'جمعة', 'سبت'],
                monthNames: ['يناير', 'فبراير', 'مارس', 'أبريل', 'مايو', 'يونيو', 'يوليو', 'أغسطس', 'سبتمبر', 'أكتوبر', 'نوفمبر', 'ديسمبر'],
                firstDay: 6
            }
        };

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
            debugger
            _modalManager = modalManager;
            _modalForm = _modalManager.getModal().find(SELECTORS.FORM);
            _sourceAuditId = sourceAuditId;

            _initializeCulture();
            _initializeFormValidation();
            _initializeEventHandlers();
            _resetForm();
            _loadSourceAuditData();
        };

        this.save = function () {
            if (!_modalForm.valid()) {
                return;
            }

            var input = _prepareSaveData();
            if (!input) {
                return;
            }

            _saveMultipleAudits(input);
        };

        // Private methods
        function _initializeCulture() {
            if (_currentCulture === 'ar') {
                moment.locale('ar');
            }
        }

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
            debugger
            var input = {
                sourceAuditId: _sourceAuditId
                // Or try: id: _sourceAuditId
                // Or try: auditId: _sourceAuditId
            };
            _internalAuditSchedulesService.getAuditTemplateData(input)
                .done(function (result) {
                    debugger
                    _populateSourceAuditFields(result);
                })
                .fail(function (error) {
                    abp.notify.error(app.localize('FailedToLoadAuditData'));
                });
        }

        function _populateSourceAuditFields(auditData) {
            $(SOURCE_FIELDS.AUTO_CODE).text(auditData.autoCode);
            $(SOURCE_FIELDS.AUDIT_TYPE).text(auditData.auditTypeName);
            $(SOURCE_FIELDS.DEPARTMENT_COUNT).text(auditData.departmentCount);
            $(SOURCE_FIELDS.CRITERIA_COUNT).text(auditData.criteriaCount);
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
            var $datePicker = $('#' + dateRangeId);
            var options = {
                locale: LOCALES[_currentCulture] || LOCALES.en,
                autoUpdateInput: false
            };

            if (_currentCulture === 'ar') {
                options.isRTL = true;
            }

            $datePicker.daterangepicker(options);

            // Event handlers for date range picker
            $datePicker.on('apply.daterangepicker', _onDateRangeApplied);
            $datePicker.on('cancel.daterangepicker', _onDateRangeCancelled);
        }

        function _onDateRangeApplied(ev, picker) {
            var dateRange = picker.startDate.format(DATE_FORMAT) + ' - ' + picker.endDate.format(DATE_FORMAT);
            $(this).val(dateRange);
            _updateSummary();
        }

        function _onDateRangeCancelled(ev, picker) {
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

            return {
                sourceAuditId: _sourceAuditId,
                tentativeDates: tentativeDates
            };
        }

        function _collectTentativeDates() {
            var dates = [];
            $(SELECTORS.DATE_RANGE_PICKER).each(function () {
                var dateValue = $(this).val().trim();
                if (dateValue) {
                    dates.push(dateValue);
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