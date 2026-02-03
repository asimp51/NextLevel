(function ($) {
    app.modals.SendPlanFileEmailModal = function () {
        var _modalManager;
        var _internalAuditPlansService = abp.services.app.internalAuditPlans;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            // Send button click handler
            $('#btnSendPlanEmail').click(function () {
                sendPlanEmail();
            });
        };

        function sendPlanEmail() {
            var planId = $('#hfPlanId').val();
            var userIds = [];

            // Get selected users from dropdown tree
            var dropdownTree = document.getElementById('PlanEmailUserIds');
            if (dropdownTree && dropdownTree.ej2_instances && dropdownTree.ej2_instances[0]) {
                var selectedValues = dropdownTree.ej2_instances[0].value;
                if (selectedValues && selectedValues.length > 0) {
                    userIds = selectedValues;
                }
            }

            if (userIds.length === 0) {
                abp.message.warn(app.localize('PleaseSelectAtLeastOneRecipient') || 'Please select at least one recipient');
                return;
            }

            // Get email body from CKEditor
            var emailBody = '';
            if (typeof planEmailEditor !== 'undefined' && planEmailEditor) {
                emailBody = planEmailEditor.getData();
            } else {
                emailBody = $('#planEmailDescription').val();
            }

            abp.ui.setBusy();

            // Call the service to send email with plan file attachment
            $.ajax({
                url: abp.appPath + 'App/InternalAuditPlans/SendPlanFileEmail',
                type: 'POST',
                data: {
                    planId: planId,
                    userIds: userIds,
                    emailBody: emailBody
                },
                traditional: true,
                success: function (result) {
                    abp.notify.success(app.localize('EmailSentSuccessfully') || 'Email sent successfully');
                    _modalManager.close();
                },
                error: function (xhr, status, error) {
                    var errorMessage = app.localize('ErrorSendingEmail') || 'Error sending email';
                    if (xhr.responseJSON && xhr.responseJSON.error && xhr.responseJSON.error.message) {
                        errorMessage = xhr.responseJSON.error.message;
                    }
                    abp.message.error(errorMessage);
                },
                complete: function () {
                    abp.ui.clearBusy();
                }
            });
        }
    };
})(jQuery);
