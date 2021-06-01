(function ($) {
    app.modals.CreateOrEditObjectiveModal = function () {

        var _objectivesService = abp.services.app.objectives;

        var _modalManager;
        var _$objectiveInformationForm = null;



        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$objectiveInformationForm = _modalManager.getModal().find('form[name=ObjectiveInformationsForm]');
            _$objectiveInformationForm.validate();
        };



        this.save = function () {
            if (!_$objectiveInformationForm.valid()) {
                return;
            }

            var objectiveHint = _$objectiveInformationForm.serializeFormToObject();

            _modalManager.setBusy(true);
            _objectivesService.createOrEdit(
                objectiveHint
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditObjectiveHintModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);