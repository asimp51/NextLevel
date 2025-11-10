ï»¿(function ($) {
    app.modals.CreateOrEditIncidentAnalysisModal = function () {

        var _incidentAnalysisesService = abp.services.app.incidentAnalysises;

        var _modalManager;
        var _$incidentAnalysisInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentAnalysisInformationForm = _modalManager.getModal().find('form[name=IncidentAnalysisInformationsForm]');
            _$incidentAnalysisInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$incidentAnalysisInformationForm.valid()) {
                return;
            }

            var incidentAnalysis = _$incidentAnalysisInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentAnalysisesService.createOrEdit(
				incidentAnalysis
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentAnalysisModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);