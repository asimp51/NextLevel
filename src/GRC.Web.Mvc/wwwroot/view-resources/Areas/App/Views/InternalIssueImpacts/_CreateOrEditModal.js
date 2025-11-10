ï»¿(function ($) {
    app.modals.CreateOrEditInternalIssueImpactModal = function () {

        var _internalIssueImpactsService = abp.services.app.internalIssueImpacts;

        var _modalManager;
        var _$internalIssueImpactInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$internalIssueImpactInformationForm = _modalManager.getModal().find('form[name=InternalIssueImpactInformationsForm]');
            _$internalIssueImpactInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$internalIssueImpactInformationForm.valid()) {
                return;
            }

            var internalIssueImpact = _$internalIssueImpactInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _internalIssueImpactsService.createOrEdit(
				internalIssueImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInternalIssueImpactModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);