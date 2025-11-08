(function ($) {
    app.modals.CreateOrEditActionPlanResposibilityModal = function () {

        var _actionPlanResposibilitiesService = abp.services.app.actionPlanResposibilities;

        var _modalManager;
        var _$actionPlanResposibilityInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$actionPlanResposibilityInformationForm = _modalManager.getModal().find('form[name=ActionPlanResposibilityInformationsForm]');
            _$actionPlanResposibilityInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$actionPlanResposibilityInformationForm.valid()) {
                return;
            }

            var actionPlanResposibility = _$actionPlanResposibilityInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _actionPlanResposibilitiesService.createOrEdit(
				actionPlanResposibility
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditActionPlanResposibilityModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);