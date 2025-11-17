var app = app || {};
(function () {

    var appLocalizationSource = abp.localization.getSource('GRC');
    app.localize = function () {
        return appLocalizationSource.apply(this, arguments);
    };

    app.downloadTempFile = function (file) {
        location.href = abp.appPath + 'File/DownloadTempFile?fileType=' + file.fileType + '&fileToken=' + file.fileToken + '&fileName=' + file.fileName;
    };

    app.createDateRangePickerOptions = function (extraOptions) {
        extraOptions = extraOptions ||
        {
            allowFutureDate: false
        };

        var options = {
            locale: {
                format: 'L',
                applyLabel: app.localize('Apply'),
                cancelLabel: app.localize('Cancel'),
                customRangeLabel: app.localize('CustomRange')
            },
            min: moment('2015-05-01'),
            minDate: moment('2015-05-01'),
            opens: 'left',
            ranges: {}
        };

        if (!extraOptions.allowFutureDate) {
            options.max = moment();
            options.maxDate = moment();
        }

        options.ranges[app.localize('Today')] = [moment().startOf('day'), moment().endOf('day')];
        options.ranges[app.localize('Yesterday')] = [moment().subtract(1, 'days').startOf('day'), moment().subtract(1, 'days').endOf('day')];
        options.ranges[app.localize('Last7Days')] = [moment().subtract(6, 'days').startOf('day'), moment().endOf('day')];
        options.ranges[app.localize('Last30Days')] = [moment().subtract(29, 'days').startOf('day'), moment().endOf('day')];
        options.ranges[app.localize('ThisMonth')] = [moment().startOf('month'), moment().endOf('month')];
        options.ranges[app.localize('LastMonth')] = [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')];

        return options;
    };

    /**
     * Creates enhanced daterangepicker options with time picker and full localization support
     * @param {Object} extraOptions - Additional options to customize the picker
     * @param {boolean} extraOptions.timePicker - Enable time picker (default: false)
     * @param {boolean} extraOptions.timePicker24Hour - Use 24-hour format (default: false)
     * @param {number} extraOptions.timePickerIncrement - Time increment in minutes (default: 15)
     * @param {boolean} extraOptions.singleDatePicker - Single date mode (default: false)
     * @param {boolean} extraOptions.autoApply - Auto apply without confirm (default: false)
     * @param {boolean} extraOptions.showDropdowns - Show year/month dropdowns (default: true)
     * @param {boolean} extraOptions.showWeekNumbers - Show week numbers (default: false)
     * @param {boolean} extraOptions.allowFutureDate - Allow future dates (default: true)
     * @param {string} extraOptions.dateFormat - Date format override (default: based on timePicker)
     * @returns {Object} Configured daterangepicker options
     */
    app.createDateRangePickerOptionsWithTime = function (extraOptions) {
        extraOptions = extraOptions || {};

        // Get current culture for RTL support
        var currentCulture = abp.localization.currentCulture.name;
        var isRTL = currentCulture === 'ar';

        // Set moment.js locale BEFORE getting locale data
        moment.locale(currentCulture);

        // Fix for Arabic: Use Western numerals for year dropdown
        if (isRTL) {
            moment.updateLocale('ar', {
                preparse: function (string) {
                    return string;
                },
                postformat: function (string) {
                    return string;
                }
            });
        }

        // Determine format based on time picker
        var defaultFormat = extraOptions.timePicker ?
            (extraOptions.timePicker24Hour ? 'DD/MM/YYYY HH:mm' : 'DD/MM/YYYY hh:mm A') :
            'DD/MM/YYYY';

        var options = {
            locale: {
                format: extraOptions.dateFormat || defaultFormat,
                separator: ' - ',
                applyLabel: app.localize('Apply'),
                cancelLabel: app.localize('Cancel'),
                fromLabel: app.localize('From'),
                toLabel: app.localize('To'),
                customRangeLabel: app.localize('Custom'),
                weekLabel: app.localize('W'),
                daysOfWeek: isRTL ? moment.weekdays() : moment.weekdaysShort(),
                monthNames: moment.months(),
                firstDay: moment.localeData().firstDayOfWeek()
            },
            timePicker: extraOptions.timePicker || false,
            timePicker24Hour: extraOptions.timePicker24Hour || false,
            timePickerIncrement: extraOptions.timePickerIncrement || 15,
            singleDatePicker: extraOptions.singleDatePicker || false,
            autoApply: extraOptions.autoApply || false,
            autoUpdateInput: false,
            showDropdowns: extraOptions.showDropdowns !== false, // default true
            showWeekNumbers: extraOptions.showWeekNumbers || false,
            alwaysShowCalendars: true,
            isRTL: isRTL,
            opens: isRTL ? 'right' : 'left',
            drops: 'auto'
        };

        // Date range restrictions
        if (!extraOptions.allowFutureDate) {
            options.maxDate = moment();
        }

        if (extraOptions.minDate) {
            options.minDate = extraOptions.minDate;
        }

        // Predefined ranges (only if not single date picker)
        if (!extraOptions.singleDatePicker && !extraOptions.timePicker) {
            options.ranges = {};
            options.ranges[app.localize('Today')] = [moment().startOf('day'), moment().endOf('day')];
            options.ranges[app.localize('Yesterday')] = [moment().subtract(1, 'days').startOf('day'), moment().subtract(1, 'days').endOf('day')];
            options.ranges[app.localize('Last7Days')] = [moment().subtract(6, 'days').startOf('day'), moment().endOf('day')];
            options.ranges[app.localize('Last30Days')] = [moment().subtract(29, 'days').startOf('day'), moment().endOf('day')];
            options.ranges[app.localize('ThisMonth')] = [moment().startOf('month'), moment().endOf('month')];
            options.ranges[app.localize('LastMonth')] = [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')];
        }

        return options;
    };

    /**
     * Initializes daterangepicker with enhanced features and automatic event binding
     * @param {string|jQuery} selector - CSS selector or jQuery object
     * @param {Object} options - Options to pass to createDateRangePickerOptionsWithTime
     * @param {Function} callback - Optional callback(start, end, label)
     */
    app.initDateRangePicker = function (selector, options, callback) {
        var $element = typeof selector === 'string' ? $(selector) : selector;
        var pickerOptions = app.createDateRangePickerOptionsWithTime(options || {});

        // Initialize picker
        $element.daterangepicker(pickerOptions, callback);

        // Auto-bind apply event if no callback provided
        if (!callback) {
            $element.on('apply.daterangepicker', function (ev, picker) {
                var format = pickerOptions.locale.format;
                var dateRange = picker.startDate.format(format) + ' - ' + picker.endDate.format(format);
                $(this).val(dateRange);
            });

            $element.on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });
        }

        return $element;
    };

    /**
     * Initializes Flatpickr date range picker with RTL/Arabic support
     * @param {string|jQuery} selector - CSS selector or jQuery object
     * @param {Object} options - Configuration options
     * @param {Function} callback - Optional callback(selectedDates, dateStr, instance)
     */
    app.initFlatpickr = function (selector, options, callback) {
        var $element = typeof selector === 'string' ? $(selector) : selector;
        var extraOptions = options || {};

        // Determine RTL and Arabic settings
        var isRTL = $('html').attr('dir') === 'rtl';
        var currentCulture = abp.localization.currentCulture.name;
        var isArabic = currentCulture && currentCulture.indexOf('ar') === 0;

        // Base Flatpickr configuration
        var flatpickrConfig = {
            mode: extraOptions.mode || 'range', // range mode by default
            dateFormat: extraOptions.dateFormat || 'd/m/Y',
            allowInput: extraOptions.allowInput !== false,
            clickOpens: true,
            animate: true,

            // RTL and Locale support
            locale: isArabic ? flatpickr.l10ns.ar : 'default',

            // Time picker support
            enableTime: extraOptions.timePicker || false,
            time_24hr: extraOptions.timePicker24Hour || false,
            minuteIncrement: extraOptions.timePickerIncrement || 15,

            // Date restrictions
            maxDate: extraOptions.allowFutureDate ? null : 'today',
            minDate: extraOptions.minDate || null,

            // Week numbers
            weekNumbers: extraOptions.showWeekNumbers || false,

            // Custom placeholder
            placeholder: extraOptions.placeholder || app.localize('SelectDateRange'),

            // FIXED: Proper onChange handler
            onChange: function (selectedDates, dateStr, instance) {
                // Only format when we have both dates in range mode
                if (selectedDates.length === 2 && flatpickrConfig.mode === 'range') {
                    var format = extraOptions.dateFormat || 'd/m/Y';
                    var startDate = instance.formatDate(selectedDates[0], format);
                    var endDate = instance.formatDate(selectedDates[1], format);
                    instance.input.value = startDate + ' - ' + endDate;
                }
                // For single date mode, let Flatpickr handle the formatting
                else if (flatpickrConfig.mode === 'single' && selectedDates.length === 1) {
                    // Flatpickr will auto-format this, so we don't need to do anything
                }

                // Call user callback
                if (callback) {
                    callback(selectedDates, dateStr, instance);
                }
            },

            // FIXED: Proper onClose handler - ensure both dates are preserved
            onClose: function (selectedDates, dateStr, instance) {
                // Only update formatting if we have a complete range
                if (selectedDates.length === 2 && flatpickrConfig.mode === 'range') {
                    var format = extraOptions.dateFormat || 'd/m/Y';
                    var startDate = instance.formatDate(selectedDates[0], format);
                    var endDate = instance.formatDate(selectedDates[1], format);
                    instance.input.value = startDate + ' - ' + endDate;
                }
                // If only one date is selected in range mode and picker closes, clear the input
                else if (selectedDates.length === 1 && flatpickrConfig.mode === 'range') {
                    instance.clear();
                }
                // For single date mode, the default behavior is fine
            },

            // FIXED: Add onValueUpdate to handle external changes
            onValueUpdate: function (selectedDates, dateStr, instance) {
                // This ensures the display stays consistent
                if (selectedDates.length === 2 && flatpickrConfig.mode === 'range') {
                    var format = extraOptions.dateFormat || 'd/m/Y';
                    var startDate = instance.formatDate(selectedDates[0], format);
                    var endDate = instance.formatDate(selectedDates[1], format);
                    instance.input.value = startDate + ' - ' + endDate;
                }
            },

            // Positioning for RTL
            position: isRTL ? 'auto right' : 'auto left'
        };

        // Override mode if single date picker requested
        if (extraOptions.singleDatePicker) {
            flatpickrConfig.mode = 'single';
        }

        // Initialize Flatpickr on each matched element
        $element.each(function () {
            var instance = flatpickr(this, flatpickrConfig);

            // Store instance on element for later access
            $(this).data('flatpickr', instance);

            // FIXED: Add blur event handler to ensure dates are preserved
            $(this).on('blur', function () {
                var fp = $(this).data('flatpickr');
                if (fp && fp.selectedDates.length === 2 && flatpickrConfig.mode === 'range') {
                    // Ensure the display format is correct on blur
                    var format = extraOptions.dateFormat || 'd/m/Y';
                    var startDate = fp.formatDate(fp.selectedDates[0], format);
                    var endDate = fp.formatDate(fp.selectedDates[1], format);
                    $(this).val(startDate + ' - ' + endDate);
                }
            });

            // FIXED: Add focus event handler to prevent partial display
            $(this).on('focus', function () {
                var fp = $(this).data('flatpickr');
                if (fp && fp.selectedDates.length === 1 && flatpickrConfig.mode === 'range') {
                    // If we have only one date selected on focus, open the picker to complete selection
                    fp.open();
                }
            });
        });

        return $element;
    };

    /**
     * Initializes Flatpickr for single date selection
     * @param {string|jQuery} selector - CSS selector or jQuery object
     * @param {Object} options - Configuration options
     * @param {Function} callback - Optional callback
     */
    app.initFlatpickrSingle = function (selector, options, callback) {
        var opts = $.extend({}, options || {}, { singleDatePicker: true, mode: 'single' });
        return app.initFlatpickr(selector, opts, callback);
    };

    /**
     * Initializes Flatpickr with time picker
     * @param {string|jQuery} selector - CSS selector or jQuery object
     * @param {Object} options - Configuration options
     * @param {Function} callback - Optional callback
     */
    app.initFlatpickrWithTime = function (selector, options, callback) {
        var opts = $.extend({}, options || {}, { timePicker: true });
        return app.initFlatpickr(selector, opts, callback);
    };

    app.getUserProfilePicturePath = function (profilePictureId) {
        return profilePictureId ?
            (abp.appPath + 'Profile/GetProfilePictureById?id=' + profilePictureId) :
            (abp.appPath + 'Common/Images/default-profile-picture.png');
    }

    app.getUserProfilePicturePath = function () {
        return abp.appPath + 'Profile/GetProfilePicture?v=' + new Date().valueOf();
    }

    app.getShownLinkedUserName = function (linkedUser) {
        if (!abp.multiTenancy.isEnabled) {
            return linkedUser.username;
        } else {
            if (linkedUser.tenancyName) {
                return linkedUser.tenancyName + '\\' + linkedUser.username;
            } else {
                return '.\\' + linkedUser.username;
            }
        }
    }

    app.notification = app.notification || {};

    app.notification.getUiIconBySeverity = function (severity) {
        switch (severity) {
            case abp.notifications.severity.SUCCESS:
                return 'fas fa-check-circle';
            case abp.notifications.severity.WARN:
                return 'fas fa-exclamation-triangle';
            case abp.notifications.severity.ERROR:
                return 'fas fa-exclamation-circle';
            case abp.notifications.severity.FATAL:
                return 'fas fa-bomb';
            case abp.notifications.severity.INFO:
            default:
                return 'fas fa-info-circle';
        }
    };

    app.notification.getIconFontClassBySeverity = function (severity) {
        switch (severity) {
            case abp.notifications.severity.SUCCESS:
                return 'kt-font-success';
            case abp.notifications.severity.WARN:
                return 'kt-font-warning';
            case abp.notifications.severity.ERROR:
                return ' kt-font-danger';
            case abp.notifications.severity.FATAL:
                return ' kt-font-danger';
            case abp.notifications.severity.INFO:
            default:
                return ' kt-font-info';
        }
    }

    app.changeNotifyPosition = function (positionClass) {
        if (!toastr) {
            return;
        }

        toastr.clear();
        toastr.options.positionClass = positionClass;
    };

    app.waitUntilElementIsReady = function (selector, callback, checkPeriod) {
        if (!$) {
            return;
        }

        var elementCount = selector.split(',').length;

        if (!checkPeriod) {
            checkPeriod = 100;
        }

        var checkExist = setInterval(function () {
            if ($(selector).length >= elementCount) {
                clearInterval(checkExist);
                callback();
            }
        }, checkPeriod);
    };

    app.calculateTimeDifference = function (fromTime, toTime, period) {
        if (!moment) {
            return null;
        }

        var from = moment(fromTime);
        var to = moment(toTime);
        return to.diff(from, period);
    };

    app.htmlUtils = {
        htmlEncodeText: function (value) {
            return $("<div/>").text(value).html();
        },

        htmlDecodeText: function (value) {
            return $("<div/>").html(value).text();
        },

        htmlEncodeJson: function (jsonObject) {
            return JSON.parse(app.htmlUtils.htmlEncodeText(JSON.stringify(jsonObject)));
        },

        htmlDecodeJson: function (jsonObject) {
            return JSON.parse(app.htmlUtils.htmlDecodeText(JSON.stringify(jsonObject)));
        }
    };

    app.guid = function () {
        function s4() {
            return Math.floor((1 + Math.random()) * 0x10000)
                .toString(16)
                .substring(1);
        }

        return s4() + s4() + '-' + s4() + '-' + s4() + '-' + s4() + '-' + s4() + s4() + s4();
    };

    app.isRTL = function () {
        return document.documentElement.getAttribute('dir') === 'rtl' || document.documentElement.getAttribute('direction') === 'rtl';
    };

    /**
     * NEW: Enhanced method to safely initialize date range pickers with focusout protection
     * @param {string} containerSelector - Container selector to find date inputs
     */
    app.initProtectedDateRangePickers = function (containerSelector) {
        app.waitUntilElementIsReady(containerSelector + ' [data-date-range-picker]', function () {
            $(containerSelector).find('[data-date-range-picker]').each(function () {
                var $input = $(this);
                var options = $input.data('options') || {};

                app.initFlatpickr($input, options, function (selectedDates, dateStr, instance) {
                    // Enhanced callback with focus protection
                    if (selectedDates.length === 2) {
                        var format = options.dateFormat || 'd/m/Y';
                        var startDate = instance.formatDate(selectedDates[0], format);
                        var endDate = instance.formatDate(selectedDates[1], format);
                        instance.input.value = startDate + ' - ' + endDate;

                        // Store the complete value in data attribute for recovery
                        $input.data('last-valid-value', instance.input.value);
                    }
                });

                // Additional protection: restore value if it gets corrupted
                $input.on('blur', function () {
                    var fp = $(this).data('flatpickr');
                    if (fp) {
                        setTimeout(function () {
                            var currentValue = $input.val();
                            var lastValidValue = $input.data('last-valid-value');

                            // If value is corrupted (missing second date), restore it
                            if (lastValidValue && currentValue && currentValue.indexOf(' - ') === -1) {
                                $input.val(lastValidValue);
                            }
                        }, 100);
                    }
                });
            });
        });
    };
})();