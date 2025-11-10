ï»¿(function ($) {
    app.modals.CreateOrEditEnvironmentConditionModal = function () {

        var _environmentConditionsService = abp.services.app.environmentConditions;

        var _modalManager;
        var _$environmentConditionInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$environmentConditionInformationForm = _modalManager.getModal().find('form[name=EnvironmentConditionInformationsForm]');
            _$environmentConditionInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$environmentConditionInformationForm.valid()) {
                return;
            }

            var environmentCondition = _$environmentConditionInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _environmentConditionsService.createOrEdit(
				environmentCondition
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditEnvironmentConditionModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);