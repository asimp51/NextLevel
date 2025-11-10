ï»¿(function ($) {
    app.modals.CreateOrEditInjuryNatureModal = function () {

        var _injuryNaturesService = abp.services.app.injuryNatures;

        var _modalManager;
        var _$injuryNatureInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$injuryNatureInformationForm = _modalManager.getModal().find('form[name=InjuryNatureInformationsForm]');
            _$injuryNatureInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$injuryNatureInformationForm.valid()) {
                return;
            }

            var injuryNature = _$injuryNatureInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _injuryNaturesService.createOrEdit(
				injuryNature
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInjuryNatureModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);