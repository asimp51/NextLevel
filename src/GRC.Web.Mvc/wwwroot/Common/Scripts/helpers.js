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
 * Optimized Flatpickr initializer for range, single, and time pickers
 * @param {string|jQuery} selector - CSS selector or jQuery object
 * @param {Object} options - Flatpickr configuration options
 * @param {Function} onChangeCallback - Optional onChange callback
 */
    app.initFlatpickr = function (selector, options, onChangeCallback) {
        var $element = typeof selector === 'string' ? $(selector) : selector;
        var extraOptions = options || {};

        // Detect RTL and set locale automatically
        var isRTL = $('html').attr('dir') === 'rtl';
        var currentCulture = abp.localization.currentCulture.name;
        var isArabic = currentCulture && currentCulture.indexOf('ar') === 0;

        // Use Arabic locale if RTL or Arabic culture detected
        var locale = isRTL || isArabic ? 'ar' : 'default';

        // Base configuration
        var flatpickrConfig = {
            mode: extraOptions.mode || 'range',
            dateFormat: extraOptions.dateFormat || 'd/m/Y',
            allowInput: true,
            clickOpens: true,
            animate: true,

            // FIX: Set locale based on RTL/Arabic detection
            locale: locale,

            // RTL support
            rtl: isRTL,
            position: isRTL ? 'auto right' : 'auto left',

            // Time options
            enableTime: extraOptions.enableTime || false,
            noCalendar: extraOptions.noCalendar || false,
            time_24hr: extraOptions.time_24hr || false,
            minuteIncrement: extraOptions.minuteIncrement || 1,

            // Date restrictions
            minDate: extraOptions.minDate || null,
            maxDate: extraOptions.maxDate || null,

            // Placeholder
            placeholder: extraOptions.placeholder || (isRTL ? 'حدد نطاق التاريخ' : 'Select Date Range'),

            // Use provided callbacks or defaults
            onClose: extraOptions.onClose || function (selectedDates, dateStr, instance) {
                // Only handle time pickers if no custom onClose provided
                if (!extraOptions.onClose && extraOptions.noCalendar && selectedDates.length === 1) {
                    instance.input.value = dateStr;
                }
            },

            onChange: function (selectedDates, dateStr, instance) {
                // Call the provided onChange callback (parameter)
                if (onChangeCallback && typeof onChangeCallback === 'function') {
                    onChangeCallback(selectedDates, dateStr, instance);
                }

                // Call the provided onChange from options
                if (extraOptions.onChange && typeof extraOptions.onChange === 'function') {
                    extraOptions.onChange(selectedDates, dateStr, instance);
                }
            }
        };

        // Override mode for single date picker
        if (extraOptions.singleDatePicker) {
            flatpickrConfig.mode = 'single';
            flatpickrConfig.placeholder = isRTL ? 'حدد تاريخ' : 'Select Date';
        }

        // Parse date from model (fixes 03/11/2025 parsing issue)
        // Use this for DATE-ONLY pickers
        var parseDateFromModel = function (dateStr) {
            if (!dateStr || dateStr.trim() === '') return null;

            var datePart = dateStr.split('T')[0].split(' ')[0].trim();

            // Handle dd/MM/yyyy format - ALWAYS day/month/year
            if (datePart.includes('/')) {
                var parts = datePart.split('/');
                if (parts.length === 3) {
                    var day = parseInt(parts[0], 10);
                    var month = parseInt(parts[1], 10) - 1;
                    var year = parseInt(parts[2], 10);

                    if (day >= 1 && day <= 31 && month >= 0 && month <= 11 && year >= 1000) {
                        return new Date(year, month, day);
                    }
                }
            }

            // Fallback for other formats
            var date = new Date(dateStr);
            return isNaN(date.getTime()) ? null : date;
        };

        // Parse date+time from model (for enableTime: true pickers)
        // Handles formats: "dd/MM/yyyy HH:mm", "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy hh:mm AM/PM"
        var parseDateTimeFromModel = function (dateStr) {
            if (!dateStr || dateStr.trim() === '') return null;

            // Split by 'T' or space to separate date and time (with possible AM/PM)
            var parts = dateStr.includes('T') ? dateStr.split('T') : dateStr.split(' ');
            var datePart = parts[0].trim();
            var timeAndAmPm = parts.slice(1).join(' ').trim(); // "13:00 PM" or "13:00"

            // Parse date part (dd/MM/yyyy)
            if (!datePart.includes('/')) {
                // Fallback if not in expected format
                var date = new Date(dateStr);
                return isNaN(date.getTime()) ? null : date;
            }

            var dateParts = datePart.split('/');
            if (dateParts.length !== 3) return null;

            var day = parseInt(dateParts[0], 10);
            var month = parseInt(dateParts[1], 10) - 1; // JavaScript months are 0-based
            var year = parseInt(dateParts[2], 10);

            // Validate date
            if (day < 1 || day > 31 || month < 0 || month > 11 || year < 1000) {
                return null;
            }

            // Parse time part if present (HH:mm, HH:mm:ss, or hh:mm AM/PM)
            var hours = 0, minutes = 0, seconds = 0;
            if (timeAndAmPm) {
                // Check for AM/PM
                var isAM = /AM/i.test(timeAndAmPm);
                var isPM = /PM/i.test(timeAndAmPm);

                // Remove AM/PM from time string
                var timePart = timeAndAmPm.replace(/\s*(AM|PM|am|pm)\s*/g, '').trim();

                var timeParts = timePart.split(':');
                hours = timeParts.length > 0 ? parseInt(timeParts[0], 10) : 0;
                minutes = timeParts.length > 1 ? parseInt(timeParts[1], 10) : 0;
                seconds = timeParts.length > 2 ? parseInt(timeParts[2], 10) : 0;

                // Convert 12-hour format to 24-hour format
                if (isAM || isPM) {
                    if (isPM && hours !== 12) {
                        hours += 12; // 1 PM → 13, 2 PM → 14, etc.
                    } else if (isAM && hours === 12) {
                        hours = 0; // 12 AM → 0 (midnight)
                    }
                }

                // Validate time
                if (hours < 0 || hours > 23 || minutes < 0 || minutes > 59 || seconds < 0 || seconds > 59) {
                    hours = 0;
                    minutes = 0;
                    seconds = 0;
                }
            }

            // Create Date object with both date and time
            return new Date(year, month, day, hours, minutes, seconds);
        };

        // Initialize each element
        $element.each(function () {
            var $this = $(this);
            var elementConfig = Object.assign({}, flatpickrConfig);
            var initialValue = $this.val();

            // Set initial date from model
            if (initialValue) {
                // Choose appropriate parser based on enableTime setting
                var parseFunc = elementConfig.enableTime && !elementConfig.noCalendar
                    ? parseDateTimeFromModel
                    : parseDateFromModel;

                if (elementConfig.mode === 'range' && initialValue.includes(' - ')) {
                    // Range picker (with or without time)
                    var parts = initialValue.split(' - ');
                    var startDate = parseFunc(parts[0]);
                    var endDate = parseFunc(parts[1]);

                    if (startDate && endDate) {
                        elementConfig.defaultDate = [startDate, endDate];
                    }
                } else if (elementConfig.mode === 'single' && !elementConfig.noCalendar) {
                    // Single date picker (with or without time)
                    var date = parseFunc(initialValue);
                    if (date) {
                        elementConfig.defaultDate = date;
                    }
                } else if (elementConfig.noCalendar && initialValue) {
                    // Time-only picker
                    var timeValue = initialValue.includes('T') || initialValue.includes(' ')
                        ? initialValue.match(/(\d{1,2}:\d{2}(:\d{2})?)/)?.[1]
                        : initialValue;

                    if (timeValue) {
                        var today = new Date();
                        var timeParts = timeValue.split(':');
                        if (timeParts.length >= 2) {
                            today.setHours(parseInt(timeParts[0], 10), parseInt(timeParts[1], 10), 0, 0);
                            elementConfig.defaultDate = today;
                        }
                    }
                }
            }

            // Initialize Flatpickr
            var instance = flatpickr(this, elementConfig);
            $this.data('flatpickr', instance);
        });

        return $element;
    };

    /**
     * Single date picker shortcut
     */
    app.initFlatpickrSingle = function (selector, options, onChangeCallback) {
        var opts = Object.assign({}, options, {
            mode: 'single',
            singleDatePicker: true
        });
        return app.initFlatpickr(selector, opts, onChangeCallback);
    };

    /**
     * DateTime picker shortcut  
     */
    app.initFlatpickrWithTime = function (selector, options, onChangeCallback) {
        var opts = Object.assign({}, options, {
            enableTime: true,
            dateFormat: "d/m/Y H:i K",

        });
        return app.initFlatpickr(selector, opts, onChangeCallback);
    };

    /**
     * Time-only picker shortcut
     */
    app.initFlatpickrTimeOnly = function (selector, options, onChangeCallback) {
        var opts = Object.assign({}, options, {
            enableTime: true,
            noCalendar: true,
            dateFormat: "H:i",
            time_24hr: false
        });
        return app.initFlatpickr(selector, opts, onChangeCallback);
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