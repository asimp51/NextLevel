ï»¿(function ($) {
    app.modals.CreateOrEditRiskImpactModal = function () {

        var _riskImpactsService = abp.services.app.riskImpacts;

        var _modalManager;
        var _$riskImpactInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskImpactInformationForm = _modalManager.getModal().find('form[name=RiskImpactInformationsForm]');
            _$riskImpactInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$riskImpactInformationForm.valid()) {
                return;
            }

            var riskImpact = _$riskImpactInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _riskImpactsService.createOrEdit(
				riskImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRiskImpactModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);