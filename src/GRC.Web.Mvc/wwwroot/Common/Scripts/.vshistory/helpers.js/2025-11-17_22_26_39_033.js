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
     * Initializes Flatpickr date range picker with RTL/Arabic support - NO FLICKER VERSION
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

            // FIXED: Simplified onChange - no formatting here to prevent flicker
            onChange: function(selectedDates, dateStr, instance) {
                // Call user callback
                if (callback) {
                    callback(selectedDates, dateStr, instance);
                }
            },

            // FIXED: Completely rewritten onClose to prevent flickering
            onClose: function(selectedDates, dateStr, instance) {
                // For range mode, only accept complete selections
                if (flatpickrConfig.mode === 'range') {
                    if (selectedDates.length === 2) {
                        // Complete selection - format properly
                        var format = extraOptions.dateFormat || 'd/m/Y';
                        var startDate = instance.formatDate(selectedDates[0], format);
                        var endDate = instance.formatDate(selectedDates[1], format);
                        var displayValue = startDate + ' - ' + endDate;
                        
                        // Set directly without intermediate states
                        instance.input.value = displayValue;
                        
                        // Store for reference
                        instance.element._lastValidRange = selectedDates;
                    } 
                    else if (selectedDates.length === 1) {
                        // Incomplete selection - keep picker open and don't change input
                        setTimeout(function() {
                            if (!instance.isOpen) {
                                instance.open();
                            }
                        }, 10);
                        
                        // Don't update the input value at all
                        return false;
                    }
                }
                
                // For single date mode, use default behavior
                return true;
            },

            // FIXED: Prevent partial selections from being displayed
            onReady: function(selectedDates, dateStr, instance) {
                // Track when picker is ready
                instance.element._pickerReady = true;
            },

            // FIXED: Handle external clicks more gracefully
            onPreCalendarPosition: function(instance) {
                // This helps with positioning without affecting selection
            },

            // Positioning for RTL
            position: isRTL ? 'auto right' : 'auto left'
        };

        // Override mode if single date picker requested
        if (extraOptions.singleDatePicker) {
            flatpickrConfig.mode = 'single';
            
            // For single date picker, use simpler onClose
            flatpickrConfig.onClose = function(selectedDates, dateStr, instance) {
                if (callback) {
                    callback(selectedDates, dateStr, instance);
                }
            };
        }

        // Initialize Flatpickr on each matched element
        $element.each(function() {
            var instance = flatpickr(this, flatpickrConfig);

            // Store instance on element for later access
            $(this).data('flatpickr', instance);

            // Initialize tracking
            this._lastValidRange = null;
            this._preventClose = false;

            // FIXED: Enhanced focus handler to handle edge cases
            $(this).on('focus', function() {
                var fp = $(this).data('flatpickr');
                if (fp && flatpickrConfig.mode === 'range' && fp.selectedDates.length === 1) {
                    // If we have an incomplete selection, open picker to complete it
                    setTimeout(function() {
                        fp.open();
                    }, 50);
                }
            });

            // FIXED: Minimal blur handler - no value manipulation to prevent flicker
            $(this).on('blur', function() {
                var fp = $(this).data('flatpickr');
                if (!fp) return;

                // Small delay to check state
                setTimeout(function() {
                    // If we have incomplete selection after blur, reopen picker
                    if (flatpickrConfig.mode === 'range' && 
                        fp.selectedDates.length === 1 && 
                        !fp.isOpen) {
                        fp.open();
                    }
                }, 150);
            });

            // FIXED: Track input changes to detect manual edits
            $(this).on('input', function() {
                var fp = $(this).data('flatpickr');
                if (fp) {
                    fp.element._wasManuallyEdited = true;
                }
            });

            // FIXED: Handle manual value setting
            $(this).on('change', function() {
                var fp = $(this).data('flatpickr');
                if (fp && flatpickrConfig.mode === 'range' && fp.selectedDates.length === 2) {
                    // Store valid complete range
                    fp.element._lastValidRange = fp.selectedDates;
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
     * NEW: Ultra-stable Flatpickr initialization with zero flicker
     * @param {string|jQuery} selector - CSS selector or jQuery object
     * @param {Object} options - Configuration options
     */
    app.initStableFlatpickr = function(selector, options) {
        var $element = typeof selector === 'string' ? $(selector) : selector;
        var extraOptions = options || {};
        
        return $element.each(function() {
            var $input = $(this);
            var isRTL = $('html').attr('dir') === 'rtl';
            
            var flatpickrConfig = {
                mode: 'range',
                dateFormat: extraOptions.dateFormat || 'd/m/Y',
                allowInput: true,
                clickOpens: true,
                locale: flatpickr.l10ns.default,
                enableTime: extraOptions.timePicker || false,
                time_24hr: extraOptions.timePicker24Hour || false,
                minuteIncrement: extraOptions.timePickerIncrement || 15,
                maxDate: extraOptions.allowFutureDate ? null : 'today',
                minDate: extraOptions.minDate || null,
                weekNumbers: extraOptions.showWeekNumbers || false,
                placeholder: extraOptions.placeholder || app.localize('SelectDateRange'),
                position: isRTL ? 'auto right' : 'auto left',
                
                // ULTRA-STABLE: No intermediate states, no flicker
                onChange: function(selectedDates, dateStr, instance) {
                    // Only update when we have complete selection
                    if (selectedDates.length === 2) {
                        var format = extraOptions.dateFormat || 'd/m/Y';
                        var startDate = instance.formatDate(selectedDates[0], format);
                        var endDate = instance.formatDate(selectedDates[1], format);
                        instance.input.value = startDate + ' - ' + endDate;
                    }
                    // Don't do anything for incomplete selections - no flicker!
                },
                
                onClose: function(selectedDates, dateStr, instance) {
                    // If user closes with incomplete selection, reopen automatically
                    if (selectedDates.length === 1) {
                        setTimeout(function() {
                            instance.open();
                        }, 20);
                    }
                }
            };
            
            var instance = flatpickr(this, flatpickrConfig);
            $input.data('flatpickr', instance);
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

    app.guid = function() {
        function s4() {
            return Math.floor((1 + Math.random()) * 0x10000)
                .toString(16)
                .substring(1);
        }

        return s4() + s4() + '-' + s4() + '-' + s4() + '-' + s4() + '-' + s4() + s4() + s4();
    };

    app.isRTL = function() {
        return document.documentElement.getAttribute('dir') === 'rtl' || document.documentElement.getAttribute('direction') === 'rtl';
    };
})();