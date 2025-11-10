ï»¿(function ($) {
    app.modals.CreateOrEditIncidentCostHeadModal = function () {

        var _incidentCostHeadsService = abp.services.app.incidentCostHeads;

        var _modalManager;
        var _$incidentCostHeadInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentCostHeadInformationForm = _modalManager.getModal().find('form[name=IncidentCostHeadInformationsForm]');
            _$incidentCostHeadInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$incidentCostHeadInformationForm.valid()) {
                return;
            }

            var incidentCostHead = _$incidentCostHeadInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentCostHeadsService.createOrEdit(
				incidentCostHead
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentCostHeadModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);