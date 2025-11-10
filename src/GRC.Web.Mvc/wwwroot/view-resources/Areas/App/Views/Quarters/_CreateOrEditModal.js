ï»¿(function ($) {
    app.modals.CreateOrEditQuarterModal = function () {

        var _quartersService = abp.services.app.quarters;

        var _modalManager;
        var _$quarterInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$quarterInformationForm = _modalManager.getModal().find('form[name=QuarterInformationsForm]');
            _$quarterInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$quarterInformationForm.valid()) {
                return;
            }

            var quarter = _$quarterInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _quartersService.createOrEdit(
				quarter
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditQuarterModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);