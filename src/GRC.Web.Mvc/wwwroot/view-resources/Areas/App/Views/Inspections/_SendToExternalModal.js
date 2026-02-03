(function ($) {
    app.modals.SendToExternalModal = function () {

        var _inspectionsService = abp.services.app.inspections;
        var _modalManager;
        var _$form = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            _$form = _modalManager.getModal().find('form[id=SendToExternalForm]');
            _$form.validate();

            // Initialize date picker
            $('#DueDate').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            // Handle vendor dropdown change
            $('#VendorSelect').on('change', function () {
                var selectedOption = $(this).find('option:selected');
                var vendorId = $(this).val();

                if (vendorId) {
                    // Show vendor info panel
                    $('#VendorInfoPanel').slideDown();

                    // Fill read-only fields
                    $('#SendExternal_VendorId').val(vendorId);
                    $('#VendorName').val(selectedOption.data('name') || '');
                    $('#VendorEmail').val(selectedOption.data('email') || '');

                    // Fill info panel
                    $('#VendorContactPerson').text(selectedOption.data('contact') || '-');
                    $('#VendorPhone').text(selectedOption.data('phone') || '-');
                    $('#VendorLocation').text(selectedOption.data('location') || '-');
                    $('#VendorServices').text(selectedOption.data('services') || '-');
                } else {
                    // Hide vendor info panel and clear fields
                    $('#VendorInfoPanel').slideUp();
                    $('#SendExternal_VendorId').val('');
                    $('#VendorName').val('');
                    $('#VendorEmail').val('');
                    $('#VendorContactPerson').text('-');
                    $('#VendorPhone').text('-');
                    $('#VendorLocation').text('-');
                    $('#VendorServices').text('-');
                }
            });
        };

        this.save = function () {
            if (!_$form.valid()) {
                return;
            }

            var vendorId = $('#SendExternal_VendorId').val();
            if (!vendorId) {
                abp.message.warn(app.localize('PleaseSelectVendor'));
                return;
            }

            var additionalEmailsStr = $('#AdditionalEmails').val();
            var additionalEmails = [];
            if (additionalEmailsStr) {
                additionalEmails = additionalEmailsStr.split(',').map(function (email) {
                    return email.trim();
                }).filter(function (email) {
                    return email.length > 0;
                });
            }

            var dueDateVal = $('#DueDate').val();
            var dueDate = dueDateVal ? moment(dueDateVal, 'L').toISOString() : null;

            var input = {
                inspectionId: parseInt($('#SendExternal_InspectionId').val()) || window._inspectionId || 0,
                ncId: $('#SendExternal_NcId').val(),
                vendorId: parseInt(vendorId),
                vendorName: $('#VendorName').val(),
                vendorEmail: $('#VendorEmail').val(),
                additionalEmails: additionalEmails,
                message: $('#Message').val(),
                dueDate: dueDate,
                expiryDays: parseInt($('#ExpiryDays').val()),
                requiresRootCause: $('#RequiresRootCause').is(':checked')
            };

            _modalManager.setBusy(true);

            _inspectionsService.sendToExternal(input).done(function () {
                abp.notify.success(app.localize('SuccessfullySent'));
                _modalManager.close();
                abp.event.trigger('app.sendToExternalSaved', {
                    inspectionId: input.inspectionId
                });
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);
