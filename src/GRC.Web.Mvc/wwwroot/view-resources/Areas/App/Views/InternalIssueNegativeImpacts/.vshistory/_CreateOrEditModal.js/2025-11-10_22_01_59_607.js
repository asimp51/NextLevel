ï»¿(function ($) {
    app.modals.CreateOrEditInternalIssueNegativeImpactModal = function () {

        var _internalIssueNegativeImpactsService = abp.services.app.internalIssueNegativeImpacts;

        var _modalManager;
        var _$internalIssueNegativeImpactInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$internalIssueNegativeImpactInformationForm = _modalManager.getModal().find('form[name=InternalIssueNegativeImpactInformationsForm]');
            _$internalIssueNegativeImpactInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$internalIssueNegativeImpactInformationForm.valid()) {
                return;
            }

            var internalIssueNegativeImpact = _$internalIssueNegativeImpactInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _internalIssueNegativeImpactsService.createOrEdit(
				internalIssueNegativeImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInternalIssueNegativeImpactModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);