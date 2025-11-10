ï»¿(function ($) {
    app.modals.CreateOrEditObjectiveHintModal = function () {

        var _objectiveHintsService = abp.services.app.objectiveHints;

        var _modalManager;
        var _$objectiveHintInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$objectiveHintInformationForm = _modalManager.getModal().find('form[name=ObjectiveHintInformationsForm]');
            _$objectiveHintInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$objectiveHintInformationForm.valid()) {
                return;
            }

            var objectiveHint = _$objectiveHintInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _objectiveHintsService.createOrEdit(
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