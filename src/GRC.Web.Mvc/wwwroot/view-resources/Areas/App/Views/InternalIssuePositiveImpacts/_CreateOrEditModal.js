ï»¿(function ($) {
    app.modals.CreateOrEditInternalIssuePositiveImpactModal = function () {

        var _internalIssuePositiveImpactsService = abp.services.app.internalIssuePositiveImpacts;

        var _modalManager;
        var _$internalIssuePositiveImpactInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$internalIssuePositiveImpactInformationForm = _modalManager.getModal().find('form[name=InternalIssuePositiveImpactInformationsForm]');
            _$internalIssuePositiveImpactInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$internalIssuePositiveImpactInformationForm.valid()) {
                return;
            }

            var internalIssuePositiveImpact = _$internalIssuePositiveImpactInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _internalIssuePositiveImpactsService.createOrEdit(
				internalIssuePositiveImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInternalIssuePositiveImpactModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);