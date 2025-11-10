ï»¿(function ($) {
    app.modals.CreateOrEditIncidentUnsafeConditionModal = function () {

        var _incidentUnsafeConditionsService = abp.services.app.incidentUnsafeConditions;

        var _modalManager;
        var _$incidentUnsafeConditionInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentUnsafeConditionInformationForm = _modalManager.getModal().find('form[name=IncidentUnsafeConditionInformationsForm]');
            _$incidentUnsafeConditionInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$incidentUnsafeConditionInformationForm.valid()) {
                return;
            }

            var incidentUnsafeCondition = _$incidentUnsafeConditionInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentUnsafeConditionsService.createOrEdit(
				incidentUnsafeCondition
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentUnsafeConditionModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);