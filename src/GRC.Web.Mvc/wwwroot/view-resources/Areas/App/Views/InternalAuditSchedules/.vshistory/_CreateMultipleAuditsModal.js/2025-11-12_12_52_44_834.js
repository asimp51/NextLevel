(function ($) {
    app.modals.CreateMultipleAuditsModal = function () {
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;
        var _modalManager;
        var _$form = null;
        var currentCulture = abp.localization.currentCulture.name;
        var dateRangeCounter = 0;

        // Arabic and English date range picker locales
        var dateRangeLocales = {
            en: {
                format: 'DD/MM/YYYY',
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
                format: 'DD/MM/YYYY',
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

        this.init = function (modalManager) {
            debugger;
            _modalManager = modalManager;
            _$form = _modalManager.getModal().find('form');

            // Set Arabic locale if needed
            if (currentCulture === 'ar') {
                moment.locale('ar');
            }

            // Initialize form validation
            _$form.validate({
                rules: {
                    // Custom validation will be added dynamically for each date range
                },
                messages: {
                    // Custom messages
                }
            });

            // Add first date range on modal show
            addDateRange();
        };

        this.shown = function (sourceAuditId) {
            // Reset form
            dateRangeCounter = 0;
            $('#date-ranges-container').empty();
            $('#SourceAuditId').val(sourceAuditId);

            // Load source audit data
            _internalAuditSchedulesService.getAuditTemplateData(sourceAuditId).done(function (result) {
                $('#SourceAutoCode').text(result.autoCode);
                $('#SourceAuditType').text(result.auditTypeName);
                $('#SourceDepartmentCount').text(result.departmentCount);
                $('#SourceCriteriaCount').text(result.criteriaCount);
                $('#SourceAuditLocation').text(result.auditLocation || '-');
                $('#SourceAuditPurpose').text(result.auditPurpose || '-');

                // Add first date range
                addDateRange();
            });
        };

        // Add new date range input
        $('#AddDateRangeButton').off('click').on('click', function () {
            addDateRange();
        });

        function addDateRange() {
            dateRangeCounter++;
            var dateRangeId = 'dateRange_' + dateRangeCounter;

            var dateRangeHtml = `
                <div class="date-range-item" data-index="${dateRangeCounter}">
                    <input type="text" id="${dateRangeId}" name="dateRange[]" class="form-control date-range-picker-multiple" placeholder="${app.localize('SelectDateRange')}" required />
                    <button type="button" class="btn btn-sm btn-danger btn-remove" data-index="${dateRangeCounter}">
                        <i class="fal fa-trash"></i>
                    </button>
                </div>
            `;

            $('#date-ranges-container').append(dateRangeHtml);

            // Initialize date range picker for the new input
            var $newDatePicker = $('#' + dateRangeId);
            var datePickerOptions = {
                locale: dateRangeLocales[currentCulture] || dateRangeLocales['en'],
                autoUpdateInput: false
            };

            if (currentCulture === 'ar') {
                datePickerOptions.isRTL = true;
            }

            $newDatePicker.daterangepicker(datePickerOptions);

            // Handle date selection
            $newDatePicker.on('apply.daterangepicker', function (ev, picker) {
                var dateRange = picker.startDate.format('DD/MM/YYYY') + ' - ' + picker.endDate.format('DD/MM/YYYY');
                $(this).val(dateRange);
                updateSummary();
            });

            $newDatePicker.on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
                updateSummary();
            });

            // Handle remove button (only show if more than one date range)
            if (dateRangeCounter === 1) {
                $('.btn-remove[data-index="' + dateRangeCounter + '"]').hide();
            } else {
                $('.btn-remove').show();
            }

            updateSummary();
        }

        // Remove date range
        $(document).off('click', '.btn-remove').on('click', '.btn-remove', function () {
            var index = $(this).data('index');
            $('.date-range-item[data-index="' + index + '"]').remove();
            dateRangeCounter--;

            // Hide remove button if only one date range left
            if ($('.date-range-item').length === 1) {
                $('.btn-remove').hide();
            }

            updateSummary();
        });

        function updateSummary() {
            var filledDateRanges = $('.date-range-picker-multiple').filter(function () {
                return $(this).val().trim() !== '';
            }).length;

            $('#TotalAuditsCount').text(filledDateRanges);
        }

        this.save = function () {
            if (!_$form.valid()) {
                return;
            }

            var sourceAuditId = parseInt($('#SourceAuditId').val());

            // Collect all filled date ranges
            var tentativeDates = [];
            $('.date-range-picker-multiple').each(function () {
                var dateValue = $(this).val().trim();
                if (dateValue) {
                    tentativeDates.push(dateValue);
                }
            });

            if (tentativeDates.length === 0) {
                abp.message.error(app.localize('PleaseAddAtLeastOneDateRange'));
                return;
            }

            var input = {
                sourceAuditId: sourceAuditId,
                tentativeDates: tentativeDates
            };

            abp.ui.setBusy();

            _internalAuditSchedulesService.createMultipleFromTemplate(input)
                .done(function (result) {
                    abp.notify.success(app.localize('SavedSuccessfully'));
                    abp.notify.info(app.localize('MultipleAuditsCreatedSuccess', tentativeDates.length));
                    _modalManager.close();
                    abp.event.trigger('app.createOrEditInternalAuditScheduleModalSaved');
                })
                .always(function () {
                    abp.ui.clearBusy();
                });
        };
    };
})(jQuery);
