ï»¿(function ($) {
    app.modals.CreateOrEditIncidentClassificationModal = function () {

        var _incidentClassificationsService = abp.services.app.incidentClassifications;

        var _modalManager;
        var _$incidentClassificationInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentClassificationInformationForm = _modalManager.getModal().find('form[name=IncidentClassificationInformationsForm]');
            _$incidentClassificationInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$incidentClassificationInformationForm.valid()) {
                return;
            }

            var incidentClassification = _$incidentClassificationInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentClassificationsService.createOrEdit(
				incidentClassification
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentClassificationModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);