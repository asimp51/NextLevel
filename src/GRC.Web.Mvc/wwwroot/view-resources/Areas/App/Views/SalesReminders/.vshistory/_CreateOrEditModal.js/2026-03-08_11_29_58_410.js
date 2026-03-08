(function ($) {
    app.modals.CreateOrEditSalesReminderModal = function () {

        var _salesRemindersService = abp.services.app.salesReminders;

        var _modalManager;
        var _$salesReminderInformationForm = null;

        function toggleRecurrence() {
            var val = $('#SalesReminder_RecurrenceType').val();
            if (val && val !== '') {
                $('#recurrenceEndRow').show();
            } else {
                $('#recurrenceEndRow').hide();
            }
        }

        function formatPriority(option) {
            if (!option.id) return option.text;
            var $el = $(option.element);
            var color = $el.data('color');
            var icon = $el.data('icon');
            return $('<span><i class="' + icon + ' mr-1" style="color:' + color + ';"></i> ' + option.text + '</span>');
        }

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').each(function () {
                flatpickr(this, {
                    dateFormat: 'Y-m-d',
                    locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
                });
            });

            _$salesReminderInformationForm = modal.find('form[name=SalesReminderInformationsForm]');
            _$salesReminderInformationForm.validate();

            // Set data attributes for priority color coding
            var priorityColors = { '1': '#d8d8d8', '2': '#6fddff', '3': '#ffcc00', '4': '#f50000' };
            modal.find('#SalesReminder_Priority option').each(function () {
                var val = $(this).val();
                if (priorityColors[val]) {
                    $(this).attr('data-color', priorityColors[val]);
                    $(this).attr('data-icon', 'fas fa-flag');
                }
            });

            // Priority Select2 with color-coded icons
            modal.find('#SalesReminder_Priority').select2({
                dropdownParent: modal,
                minimumResultsForSearch: -1,
                templateResult: formatPriority,
                templateSelection: formatPriority
            });

            // Toggle recurrence end date visibility
            toggleRecurrence();
            modal.find('#SalesReminder_RecurrenceType').on('change', function () {
                toggleRecurrence();
            });
        };

        this.save = function () {
            debugger;
            if (!_$salesReminderInformationForm.valid()) {
                _$salesReminderInformationForm.validate().showErrors();
                return;
            }

            var salesReminder = _$salesReminderInformationForm.serializeFormToObject();

            // Clear recurrence end date if one-time
            if (!salesReminder.recurrenceType || salesReminder.recurrenceType === '') {
                salesReminder.recurrenceType = null;
                salesReminder.recurrenceEndDate = null;
            }

            // Ensure salesVisitId is a valid number
            if (!salesReminder.salesVisitId || salesReminder.salesVisitId === '0') {
                salesReminder.salesVisitId = 0;
            }

            _modalManager.setBusy(true);
            _salesRemindersService.createOrEdit(
                salesReminder
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditSalesReminderModalSaved');
            }).fail(function (error) {
                console.error('SalesReminder save error:', error);
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);
