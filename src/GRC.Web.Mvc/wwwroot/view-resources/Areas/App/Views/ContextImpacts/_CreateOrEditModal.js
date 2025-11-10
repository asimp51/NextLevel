ï»¿(function ($) {
    app.modals.CreateOrEditContextImpactModal = function () {

        var _contextImpactsService = abp.services.app.contextImpacts;

        var _modalManager;
        var _$contextImpactInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$contextImpactInformationForm = _modalManager.getModal().find('form[name=ContextImpactInformationsForm]');
            _$contextImpactInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$contextImpactInformationForm.valid()) {
                return;
            }

            var contextImpact = _$contextImpactInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _contextImpactsService.createOrEdit(
				contextImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditContextImpactModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);