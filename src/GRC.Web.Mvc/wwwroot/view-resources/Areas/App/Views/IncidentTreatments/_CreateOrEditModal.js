ï»¿(function ($) {
    app.modals.CreateOrEditIncidentTreatmentModal = function () {

        var _incidentTreatmentsService = abp.services.app.incidentTreatments;

        var _modalManager;
        var _$incidentTreatmentInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentTreatmentInformationForm = _modalManager.getModal().find('form[name=IncidentTreatmentInformationsForm]');
            _$incidentTreatmentInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$incidentTreatmentInformationForm.valid()) {
                return;
            }

            var incidentTreatment = _$incidentTreatmentInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentTreatmentsService.createOrEdit(
				incidentTreatment
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentTreatmentModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);