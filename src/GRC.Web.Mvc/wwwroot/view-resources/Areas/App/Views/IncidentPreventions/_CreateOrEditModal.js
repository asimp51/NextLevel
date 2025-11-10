ï»¿(function ($) {
    app.modals.CreateOrEditIncidentPreventionModal = function () {

        var _incidentPreventionsService = abp.services.app.incidentPreventions;

        var _modalManager;
        var _$incidentPreventionInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentPreventionInformationForm = _modalManager.getModal().find('form[name=IncidentPreventionInformationsForm]');
            _$incidentPreventionInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$incidentPreventionInformationForm.valid()) {
                return;
            }

            var incidentPrevention = _$incidentPreventionInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentPreventionsService.createOrEdit(
				incidentPrevention
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentPreventionModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);