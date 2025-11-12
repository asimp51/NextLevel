ï»¿(function ($) {
    app.modals.CreateOrEditExternalIssueNegativeImpactModal = function () {

        var _externalIssueNegativeImpactsService = abp.services.app.externalIssueNegativeImpacts;

        var _modalManager;
        var _$externalIssueNegativeImpactInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$externalIssueNegativeImpactInformationForm = _modalManager.getModal().find('form[name=ExternalIssueNegativeImpactInformationsForm]');
            _$externalIssueNegativeImpactInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$externalIssueNegativeImpactInformationForm.valid()) {
                return;
            }

            var externalIssueNegativeImpact = _$externalIssueNegativeImpactInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _externalIssueNegativeImpactsService.createOrEdit(
				externalIssueNegativeImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditExternalIssueNegativeImpactModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);