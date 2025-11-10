ï»¿(function ($) {
    app.modals.CreateOrEditPossibleCauseModal = function () {

        var _possibleCausesService = abp.services.app.possibleCauses;

        var _modalManager;
        var _$possibleCauseInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$possibleCauseInformationForm = _modalManager.getModal().find('form[name=PossibleCauseInformationsForm]');
            _$possibleCauseInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$possibleCauseInformationForm.valid()) {
                return;
            }

            var possibleCause = _$possibleCauseInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _possibleCausesService.createOrEdit(
				possibleCause
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditPossibleCauseModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);