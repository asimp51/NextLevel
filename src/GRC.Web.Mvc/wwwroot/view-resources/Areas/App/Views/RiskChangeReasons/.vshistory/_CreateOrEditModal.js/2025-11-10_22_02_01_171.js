ï»¿(function ($) {
    app.modals.CreateOrEditRiskChangeReasonModal = function () {

        var _riskChangeReasonsService = abp.services.app.riskChangeReasons;

        var _modalManager;
        var _$riskChangeReasonInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskChangeReasonInformationForm = _modalManager.getModal().find('form[name=RiskChangeReasonInformationsForm]');
            _$riskChangeReasonInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$riskChangeReasonInformationForm.valid()) {
                return;
            }

            var riskChangeReason = _$riskChangeReasonInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _riskChangeReasonsService.createOrEdit(
				riskChangeReason
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRiskChangeReasonModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);