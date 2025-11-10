ï»¿(function ($) {
    app.modals.OpenCorrectiveActionModal = function () {

        var _correctiveActionsService = abp.services.app.correctiveActions;

        var _modalManager;
        var _$correctiveActionInformationForm = null;



        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$correctiveActionInformationForm = _modalManager.getModal().find('form[name=CorrectiveActionInformationsForm]');
            _$correctiveActionInformationForm.validate();


            $(document).on("click", "#saveBtn", function (e) {
                debugger;

                if (!_$correctiveActionInformationForm.valid()) {
                    return;
                }

                var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();
                _modalManager.setBusy(true);
                _correctiveActionsService.createOrEdit(
                    correctiveAction
                ).done(function () {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    _modalManager.close();


                }).always(function () {
                    _modalManager.setBusy(false);

                });

            });
        };



    };
})(jQuery);