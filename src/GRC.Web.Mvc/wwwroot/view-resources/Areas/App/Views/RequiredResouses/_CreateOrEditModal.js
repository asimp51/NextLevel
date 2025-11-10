ï»¿(function ($) {
    app.modals.CreateOrEditRequiredResouseModal = function () {

        var _requiredResousesService = abp.services.app.requiredResouses;

        var _modalManager;
        var _$requiredResouseInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$requiredResouseInformationForm = _modalManager.getModal().find('form[name=RequiredResouseInformationsForm]');
            _$requiredResouseInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$requiredResouseInformationForm.valid()) {
                return;
            }

            var requiredResouse = _$requiredResouseInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _requiredResousesService.createOrEdit(
				requiredResouse
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRequiredResouseModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);