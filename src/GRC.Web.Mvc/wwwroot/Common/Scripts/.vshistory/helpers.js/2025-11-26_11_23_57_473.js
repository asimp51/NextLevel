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
            noCalendar: extraOptions.noCalendar || false,  // Hide calendar when time-only picker

            // Date restrictions
            maxDate: extraOptions.allowFutureDate ? null : 'today',
            minDate: extraOptions.minDate || null,

            // Week numbers
            weekNumbers: extraOptions.showWeekNumbers || false,

            // Custom placeholder
            placeholder: extraOptions.placeholder || app.localize('SelectDateRange'),

            // FIXED: Use auto-formatting and handle external clicks properly
            onChange: function (selectedDates, dateStr, instance) {
                // Call user callback
                if (callback) {
                    callback(selectedDates, dateStr, instance);
                }
            },

            // FIXED: Completely rewritten onClose handler to handle external clicks
            onClose: function (selectedDates, dateStr, instance) {
                // For time-only picker (noCalendar: true), the dateStr is already correct
                // Just ensure it's set - no need for recursion guard as we're not modifying programmatically
                if (flatpickrConfig.mode === 'single' && extraOptions.noCalendar) {
                    // Time picker - dateStr is already in correct format (e.g., "14:30")
                    if (selectedDates.length === 1 && dateStr) {
                        // Don't modify if already correct
                        if (instance.input.value !== dateStr) {
                            instance.input.value = dateStr;
                        }
                    }
                    return; // Exit early for time pickers
                }

                // Prevent infinite recursion for other modes
                if (instance.element._processingClose) {
                    return;
                }
                instance.element._processingClose = true;

                try {
                    // Handle single mode (date picker)
                    if (flatpickrConfig.mode === 'single') {
                        if (selectedDates.length === 1) {
                            var format = extraOptions.dateFormat || 'd/m/Y';
                            var formattedValue = instance.formatDate(selectedDates[0], format);
                            instance.input.value = formattedValue;
                        }
                    }
                    // Handle range mode
                    else if (flatpickrConfig.mode === 'range') {
                    if (selectedDates.length === 2) {
                        // Both dates selected - format properly
                        var format = extraOptions.dateFormat || 'd/m/Y';
                        var startDate = instance.formatDate(selectedDates[0], format);
                        var endDate = instance.formatDate(selectedDates[1], format);
                        instance.input.value = startDate + ' - ' + endDate;

                        // Store the complete selection
                        instance.element._lastValidRange = {
                            start: selectedDates[0],
                            end: selectedDates[1],
                            display: instance.input.value
                        };
                    }
                    else if (selectedDates.length === 1 && instance.element._lastValidRange) {
                        // User clicked outside with only one date - revert to last valid range
                        instance.setDate([
                            instance.element._lastValidRange.start,
                            instance.element._lastValidRange.end
                        ], false);
                        instance.input.value = instance.element._lastValidRange.display;
                    }
                    else if (selectedDates.length === 1 && !instance.element._lastValidRange) {
                        // First time selection with only one date - clear it
                        instance.clear();
                    }
                    else if (selectedDates.length === 0 && instance.element._lastValidRange) {
                        // User cleared selection by clicking outside - revert to last valid
                        instance.setDate([
                            instance.element._lastValidRange.start,
                            instance.element._lastValidRange.end
                        ], false);
                        instance.input.value = instance.element._lastValidRange.display;
                    }
                    }
                } finally {
                    // Reset the flag after a short delay to allow any triggered events to complete
                    setTimeout(function() {
                        instance.element._processingClose = false;
                    }, 10);
                }
            },

            // FIXED: Handle month change to detect when user is actively selecting
            onMonthChange: function (selectedDates, dateStr, instance) {
                // User is actively browsing - don't interfere
                instance.element._isUserActive = true;
            },

            // FIXED: Handle day click to detect user activity
            onDayCreate: function (dObj, dStr, fp, dayElem) {
                $(dayElem).on('click', function () {
                    fp.element._isUserActive = true;
                });
            },

            // Positioning for RTL
            position: isRTL ? 'auto right' : 'auto left'
        };

        // Override mode if single date picker requested
        if (extraOptions.singleDatePicker) {
            flatpickrConfig.mode = 'single';
        }

        // Helper function to parse date from dd/MM/yyyy format
        var parseDateString = function(dateStr) {
            if (!dateStr || dateStr.trim() === '') return null;
            // Remove time component if present (e.g., "18/11/2025 00:00:00" -> "18/11/2025")
            var datePart = dateStr.trim().split(' ')[0];
            var parts = datePart.split('/');
            if (parts.length !== 3) return null;
            // parts[0] = day, parts[1] = month, parts[2] = year
            return new Date(parts[2], parts[1] - 1, parts[0]);
        };

        // Initialize Flatpickr on each matched element
        $element.each(function () {
            // Clone the config for this specific element to avoid conflicts
            var elementConfig = $.extend({}, flatpickrConfig);

            // Parse initial value before Flatpickr initialization
            var initialValue = $(this).val();

            // Handle range mode
            if (elementConfig.mode === 'range' && initialValue && initialValue.includes(' - ')) {
                var parts = initialValue.split(' - ');
                var startDate = parseDateString(parts[0]);
                var endDate = parseDateString(parts[1]);
                if (startDate && endDate) {
                    elementConfig.defaultDate = [startDate, endDate];
                }
            }
            // Handle single mode with time picker (noCalendar: true)
            else if (elementConfig.mode === 'single' && extraOptions.noCalendar && initialValue) {
                // For time-only picker, parse the time value (e.g., "14:30:00" or "14:30")
                // Create a date object with today's date but the specified time
                var timeParts = initialValue.trim().split(':');
                if (timeParts.length >= 2) {
                    var today = new Date();
                    var hours = parseInt(timeParts[0], 10);
                    var minutes = parseInt(timeParts[1], 10);
                    today.setHours(hours, minutes, 0, 0);
                    elementConfig.defaultDate = today;
                }
            }
            // Handle single mode with date picker
            else if (elementConfig.mode === 'single' && initialValue && !extraOptions.noCalendar) {
                var date = parseDateString(initialValue);
                if (date) {
                    elementConfig.defaultDate = date;
                }
            }

            var instance = flatpickr(this, elementConfig);

            // Store instance on element for later access
            $(this).data('flatpickr', instance);

            // Initialize tracking variables
            this._lastValidRange = null;
            this._isUserActive = false;

            // FIXED: Enhanced blur handler with click detection
            $(this).on('blur', function () {
                var fp = $(this).data('flatpickr');
                if (!fp) return;

                // Small delay to allow for click events to process
                setTimeout(function () {
                    // If user wasn't actively selecting and we have incomplete range
                    if (!fp.element._isUserActive && fp.selectedDates.length === 1 && flatpickrConfig.mode === 'range') {
                        // Restore last valid range or clear
                        if (fp.element._lastValidRange) {
                            fp.setDate([
                                fp.element._lastValidRange.start,
                                fp.element._lastValidRange.end
                            ], false);
                            fp.input.value = fp.element._lastValidRange.display;
                        } else {
                            fp.clear();
                        }
                    }

                    // Reset activity flag
                    fp.element._isUserActive = false;
                }, 200);
            });

            // FIXED: Track when user opens picker
            $(this).on('focus', function () {
                var fp = $(this).data('flatpickr');
                if (fp) {
                    fp.element._isUserActive = false; // Reset on focus
                }
            });

            // FIXED: Track complete selections
            $(this).on('change', function () {
                var fp = $(this).data('flatpickr');
                if (fp && fp.selectedDates.length === 2 && flatpickrConfig.mode === 'range') {
                    // Store valid complete range
                    var format = extraOptions.dateFormat || 'd/m/Y';
                    var startDate = fp.formatDate(fp.selectedDates[0], format);
                    var endDate = fp.formatDate(fp.selectedDates[1], format);

                    fp.element._lastValidRange = {
                        start: fp.selectedDates[0],
                        end: fp.selectedDates[1],
                        display: startDate + ' - ' + endDate
                    };
                    fp.element._isUserActive = false;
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

    /**
     * NEW: Enhanced Flatpickr initialization that prevents external click issues
     * @param {string|jQuery} selector - CSS selector or jQuery object
     * @param {Object} options - Configuration options
     */

    app.initStableFlatpickr = function (selector, options) {
        var $element = typeof selector === 'string' ? $(selector) : selector;
        var extraOptions = options || {};

        return app.initFlatpickr($element, extraOptions, function (selectedDates, dateStr, instance) {
            // Only store complete ranges
            if (selectedDates.length === 2) {
                var format = extraOptions.dateFormat || 'd/m/Y';
                var startDate = instance.formatDate(selectedDates[0], format);
                var endDate = instance.formatDate(selectedDates[1], format);

                // This ensures the value is properly set
                instance.input.value = startDate + ' - ' + endDate;

                // Store for recovery
                instance.element._lastValidRange = {
                    start: selectedDates[0],
                    end: selectedDates[1],
                    display: instance.input.value
                };
            }
        });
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
})();