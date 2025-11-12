ï»¿(function ($) {
    app.modals.CreateOrEditInjuryClassificationModal = function () {

        var _injuryClassificationsService = abp.services.app.injuryClassifications;

        var _modalManager;
        var _$injuryClassificationInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$injuryClassificationInformationForm = _modalManager.getModal().find('form[name=InjuryClassificationInformationsForm]');
            _$injuryClassificationInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$injuryClassificationInformationForm.valid()) {
                return;
            }

            var injuryClassification = _$injuryClassificationInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _injuryClassificationsService.createOrEdit(
				injuryClassification
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInjuryClassificationModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);