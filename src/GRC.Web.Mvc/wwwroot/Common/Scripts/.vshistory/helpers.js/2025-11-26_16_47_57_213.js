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
    * Initializes Flatpickr date range picker with proper RTL/Arabic support for ASP.NET Zero
    * @param {string|jQuery} selector - CSS selector or jQuery object
    * @param {Object} options - Configuration options
    * @param {Function} callback - Optional onChange callback function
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

            // FIX: Proper RTL and Arabic locale support
            locale: isArabic ? flatpickr.l10ns.ar : 'default',

            // FIX: Enable proper RTL mode
            rtl: isRTL,

            // Time picker support
            enableTime: extraOptions.timePicker || false,
            time_24hr: extraOptions.timePicker24Hour || false,
            minuteIncrement: extraOptions.timePickerIncrement || 15,
            noCalendar: extraOptions.noCalendar || false,

            // Date restrictions
            maxDate: extraOptions.allowFutureDate ? null : 'today',
            minDate: extraOptions.minDate || null,

            // Week numbers
            weekNumbers: extraOptions.showWeekNumbers || false,

            // Custom placeholder
            placeholder: extraOptions.placeholder || app.localize('SelectDateRange'),

            // FIX: Proper RTL positioning
            position: isRTL ? 'auto right' : 'auto left',

            // FIX: Handle time picker on close
            onClose: function (selectedDates, dateStr, instance) {
                // Prevent infinite recursion
                if (instance._processingClose) return;
                instance._processingClose = true;

                try {
                    // For time-only pickers, ensure the value is set when picker closes
                    if (extraOptions.noCalendar && selectedDates.length === 1 && dateStr) {
                        // Only set if different to avoid triggering events
                        if (instance.input.value !== dateStr) {
                            instance.input.value = dateStr;
                        }
                    }
                } finally {
                    // Reset flag after a short delay
                    setTimeout(function() {
                        instance._processingClose = false;
                    }, 10);
                }
            },

            // FIX: Handle date changes - let individual pages implement their own logic
            onChange: function (selectedDates, dateStr, instance) {
                // Call user callback from function parameter if provided
                if (callback && typeof callback === 'function') {
                    callback(selectedDates, dateStr, instance);
                }

                // Call user callback from options if provided
                if (extraOptions.onChange) {
                    extraOptions.onChange(selectedDates, dateStr, instance);
                }

                // Trigger custom event for individual pages to handle
                if (flatpickrConfig.mode === 'range' && selectedDates.length === 2) {
                    $(instance.element).trigger('flatpickr.rangeChanged', {
                        startDate: selectedDates[0],
                        endDate: selectedDates[1],
                        dateStr: dateStr,
                        instance: instance
                    });
                }
            }
        };

        // Override mode if single date picker requested
        if (extraOptions.singleDatePicker) {
            flatpickrConfig.mode = 'single';
        }

        // FIXED: Correct date parsing function - SIMPLIFIED AND FIXED
        var parseDateFromModel = function (dateStr) {
            if (!dateStr || dateStr.trim() === '') return null;

            // Remove time component if present
            var datePart = dateStr.split('T')[0].split(' ')[0].trim();

            // Handle dd/MM/yyyy format - ALWAYS day/month/year
            if (datePart.includes('/')) {
                var parts = datePart.split('/');
                if (parts.length === 3) {
                    var day = parseInt(parts[0], 10);
                    var month = parseInt(parts[1], 10) - 1; // JavaScript months are 0-based
                    var year = parseInt(parts[2], 10);

                    // Validate and create date - FIXED: No swapping logic
                    if (day >= 1 && day <= 31 && month >= 0 && month <= 11 && year >= 1000) {
                        return new Date(year, month, day);
                    }
                }
            }

            // Handle yyyy-MM-dd format (ISO from server)
            if (datePart.includes('-')) {
                var parts = datePart.split('-');
                if (parts.length === 3) {
                    var year = parseInt(parts[0], 10);
                    var month = parseInt(parts[1], 10) - 1;
                    var day = parseInt(parts[2], 10);

                    if (day >= 1 && day <= 31 && month >= 0 && month <= 11 && year >= 1000) {
                        return new Date(year, month, day);
                    }
                }
            }

            // Final fallback
            var date = new Date(dateStr);
            return isNaN(date.getTime()) ? null : date;
        };

        // Helper function to format date for display
        var formatDateForDisplay = function (date, includeTime = false) {
            if (!date) return '';

            var day = date.getDate().toString().padStart(2, '0');
            var month = (date.getMonth() + 1).toString().padStart(2, '0');
            var year = date.getFullYear();

            if (includeTime) {
                var hours = date.getHours().toString().padStart(2, '0');
                var minutes = date.getMinutes().toString().padStart(2, '0');
                return `${day}/${month}/${year} ${hours}:${minutes}`;
            }

            return `${day}/${month}/${year}`;
        };

        // FIX: Enhanced Arabic locale with proper RTL support
        if (isArabic && typeof flatpickr !== 'undefined') {
            flatpickr.l10ns.ar = {
                weekdays: {
                    shorthand: ["أحد", "اثنين", "ثلاثاء", "أربعاء", "خميس", "جمعة", "سبت"],
                    longhand: [
                        "الأحد",
                        "الاثنين",
                        "الثلاثاء",
                        "الأربعاء",
                        "الخميس",
                        "الجمعة",
                        "السبت"
                    ]
                },
                months: {
                    shorthand: ["يناير", "فبراير", "مارس", "أبريل", "مايو", "يونيو", "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر"],
                    longhand: [
                        "يناير",
                        "فبراير",
                        "مارس",
                        "أبريل",
                        "مايو",
                        "يونيو",
                        "يوليو",
                        "أغسطس",
                        "سبتمبر",
                        "أكتوبر",
                        "نوفمبر",
                        "ديسمبر"
                    ]
                },
                firstDayOfWeek: 6, // Saturday
                rangeSeparator: " إلى ",
                weekAbbreviation: "أسبوع",
                scrollTitle: "قم بالتمرير للزيادة",
                toggleTitle: "انقر للتبديل",
                amPM: ["ص", "م"],
                yearAriaLabel: "سنة",
                monthAriaLabel: "شهر",
                hourAriaLabel: "ساعة",
                minuteAriaLabel: "دقيقة",
                time_24hr: false
            };
        }

        // Initialize Flatpickr on each matched element
        $element.each(function () {
            // Create a fresh config object for each element (proper deep copy for non-function properties)
            var elementConfig = {
                mode: flatpickrConfig.mode,
                dateFormat: flatpickrConfig.dateFormat,
                allowInput: flatpickrConfig.allowInput,
                clickOpens: flatpickrConfig.clickOpens,
                animate: flatpickrConfig.animate,
                locale: flatpickrConfig.locale,
                rtl: flatpickrConfig.rtl,
                enableTime: flatpickrConfig.enableTime,
                time_24hr: flatpickrConfig.time_24hr,
                minuteIncrement: flatpickrConfig.minuteIncrement,
                noCalendar: flatpickrConfig.noCalendar,
                maxDate: flatpickrConfig.maxDate,
                minDate: flatpickrConfig.minDate,
                weekNumbers: flatpickrConfig.weekNumbers,
                placeholder: flatpickrConfig.placeholder,
                position: flatpickrConfig.position,
                onClose: flatpickrConfig.onClose,
                onChange: flatpickrConfig.onChange
            };

            var $this = $(this);
            var initialValue = $this.val();

            // Parse initial value from model for edit mode
            if (initialValue) {
                // Handle range mode (startDate - endDate)
                // Support both English ' - ' and Arabic ' إلى ' separators
                if (elementConfig.mode === 'range') {
                    var parts;
                    if (initialValue.includes(' - ')) {
                        parts = initialValue.split(' - ');
                    } else if (initialValue.includes(' إلى ')) {
                        parts = initialValue.split(' إلى ');
                    } else if (initialValue.includes(' to ')) {
                        parts = initialValue.split(' to ');
                    }

                    if (parts && parts.length === 2) {
                        var startDate = parseDateFromModel(parts[0]);
                        var endDate = parseDateFromModel(parts[1]);

                        if (startDate && endDate) {
                            elementConfig.defaultDate = [startDate, endDate];
                        }
                    }
                }
                // Handle single date mode
                else if (elementConfig.mode === 'single' && !elementConfig.noCalendar) {
                    var date = parseDateFromModel(initialValue);
                    if (date) {
                        elementConfig.defaultDate = date;
                    }
                }
                // Handle time-only picker
                else if (elementConfig.noCalendar && initialValue) {
                    // For time-only fields, extract just the time part
                    var timeValue = initialValue;
                    if (initialValue.includes('T') || initialValue.includes(' ')) {
                        // Extract time part from datetime string
                        var timeMatch = initialValue.match(/(\d{1,2}:\d{2}(:\d{2})?)/);
                        if (timeMatch) {
                            timeValue = timeMatch[1];
                        }
                    }

                    // Also set defaultDate for time picker
                    var today = new Date();
                    var timeParts = timeValue.split(':');
                    if (timeParts.length >= 2) {
                        today.setHours(parseInt(timeParts[0], 10), parseInt(timeParts[1], 10), 0, 0);
                        elementConfig.defaultDate = today;
                    }
                }
            }

            // FIX: Enhanced RTL configuration for proper range selection
            if (isRTL) {
                // Ensure RTL is enabled
                elementConfig.rtl = true;

                // For RTL range selection, we need to handle the selection logic differently
                if (elementConfig.mode === 'range') {
                    var originalOnDayCreate = elementConfig.onDayCreate;
                    elementConfig.onDayCreate = function (dObj, dStr, fp, dayElem) {
                        // Apply RTL styles to each day
                        dayElem.style.float = 'right';
                        dayElem.style.direction = 'rtl';

                        if (originalOnDayCreate) {
                            originalOnDayCreate(dObj, dStr, fp, dayElem);
                        }
                    };

                    // FIX: Enhanced range selection for RTL
                    var originalOnChange = elementConfig.onChange;
                    elementConfig.onChange = function (selectedDates, dateStr, instance) {
                        // In RTL mode, ensure proper range highlighting
                        if (selectedDates.length === 2) {
                            // Force re-render of the calendar to update range highlighting
                            instance.redraw();
                        }

                        // Call original onChange if it exists
                        if (originalOnChange) {
                            originalOnChange(selectedDates, dateStr, instance);
                        }
                    };
                }

                // FIX: Enhanced RTL ready handler
                var originalOnReady = elementConfig.onReady;
                elementConfig.onReady = function (selectedDates, dateStr, instance) {
                    // Apply comprehensive RTL styles to the calendar
                    var calendar = instance.calendarContainer;
                    calendar.classList.add('rtl');
                    calendar.style.direction = 'rtl';

                    if (originalOnReady) {
                        originalOnReady(selectedDates, dateStr, instance);
                    }
                };
            }

            // Initialize Flatpickr instance
            var instance = flatpickr(this, elementConfig);

            // FIX: Force correct date format after initialization to prevent swapping
            setTimeout(function () {
                if (initialValue && elementConfig.mode === 'single' && !elementConfig.noCalendar) {
                    var currentDisplay = $this.val();
                    var correctDate = parseDateFromModel(initialValue);

                    // If the display doesn't match what we expect, force the correct date
                    if (correctDate && currentDisplay !== formatDateForDisplay(correctDate)) {
                        instance.setDate(correctDate, false);
                        $this.val(formatDateForDisplay(correctDate));
                    }
                }
            }, 50);

            // Note: Time picker onClose is already handled in the main config above (lines 216-235)
            // No need for additional onClose handler here

            // Store instance on element for later access
            $this.data('flatpickr', instance);
        });

        return $element;
    };

    /**
     * Initializes Flatpickr for single date selection
     * @param {string|jQuery} selector - CSS selector or jQuery object
     * @param {Object} options - Configuration options
     */
    app.initFlatpickrSingle = function (selector, options) {
        var opts = $.extend({}, options || {}, { singleDatePicker: true, mode: 'single' });
        return app.initFlatpickr(selector, opts);
    };

    /**
     * Initializes Flatpickr with time picker
     * @param {string|jQuery} selector - CSS selector or jQuery object
     * @param {Object} options - Configuration options
     */
    app.initFlatpickrWithTime = function (selector, options) {
        var opts = $.extend({}, options || {}, {
            timePicker: true,
            enableTime: true,
            dateFormat: "d/m/Y H:i"
        });
        return app.initFlatpickr(selector, opts);
    };

    /**
     * Initializes Flatpickr for time-only selection
     * @param {string|jQuery} selector - CSS selector or jQuery object
     * @param {Object} options - Configuration options
     */
    app.initFlatpickrTimeOnly = function (selector, options) {
        var opts = $.extend({}, options || {}, {
            enableTime: true,
            noCalendar: true,
            dateFormat: "H:i",
            time_24hr: true
        });
        return app.initFlatpickr(selector, opts);
    };

    // FIX: Enhanced CSS for proper RTL support with range selection
    if ($('html').attr('dir') === 'rtl') {
        $(document).ready(function () {
            var rtlCSS = `
            /* RTL Calendar Container */
            .flatpickr-calendar.rtl {
                direction: rtl;
                font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            }
            
            /* RTL Month Navigation */
            .flatpickr-calendar.rtl .flatpickr-months {
                direction: rtl;
            }
            
            .flatpickr-calendar.rtl .flatpickr-prev-month,
            .flatpickr-calendar.rtl .flatpickr-next-month {
                transform: none !important;
            }
            
            .flatpickr-calendar.rtl .flatpickr-prev-month {
                left: auto !important;
                right: 0 !important;
            }
            
            .flatpickr-calendar.rtl .flatpickr-next-month {
                right: auto !important;
                left: 0 !important;
            }
            
            /* RTL Weekdays */
            .flatpickr-calendar.rtl .flatpickr-weekdays {
                direction: rtl;
            }
            
            /* RTL Days Container - Critical Fix for Range Selection */
            .flatpickr-calendar.rtl .flatpickr-days {
                direction: rtl;
            }
            
            /* RTL Individual Days - Proper Floating */
            .flatpickr-calendar.rtl .flatpickr-day {
                float: right !important;
                margin: 0;
                transform: none !important;
            }
            
            /* RTL Range Selection Highlighting Fix */
            .flatpickr-calendar.rtl .flatpickr-day.inRange {
                box-shadow: 
                    -5px 0 0 #e6e6e6, 
                    5px 0 0 #e6e6e6 !important;
                transform: none !important;
            }
            
            .flatpickr-calendar.rtl .flatpickr-day.startRange {
                border-radius: 0 50px 50px 0 !important;
            }
            
            .flatpickr-calendar.rtl .flatpickr-day.endRange {
                border-radius: 50px 0 0 50px !important;
            }
            
            .flatpickr-calendar.rtl .flatpickr-day.startRange.endRange {
                border-radius: 50px !important;
            }
            
            /* RTL Range Selection when selecting */
            .flatpickr-calendar.rtl .flatpickr-day.selected.startRange + .endRange:not(.endRange) {
                box-shadow: -5px 0 0 #569ff7 !important;
            }
            
            /* RTL Today highlighting */
            .flatpickr-calendar.rtl .flatpickr-day.today {
                border-color: #959ea9 !important;
            }
            
            /* RTL Input field */
            .flatpickr-input.rtl {
                direction: rtl;
                text-align: right;
            }
            
            /* RTL Time picker */
            .flatpickr-calendar.rtl .flatpickr-time {
                direction: rtl;
            }
            
            .flatpickr-calendar.rtl .flatpickr-time .flatpickr-time-separator,
            .flatpickr-calendar.rtl .flatpickr-time .flatpickr-am-pm {
                margin: 0 5px 0 0;
            }
        `;

            // Remove existing RTL CSS if any
            $('style#flatpickr-rtl-fix').remove();

            // Add new RTL CSS
            $('<style id="flatpickr-rtl-fix">').text(rtlCSS).appendTo('head');
        });
    }
  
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