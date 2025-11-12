ï»¿(function ($) {
    app.modals.CreateOrEditGoalModal = function () {

        var _goalsService = abp.services.app.goals;

        var _modalManager;
        var _$goalInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$goalInformationForm = _modalManager.getModal().find('form[name=GoalInformationsForm]');
            _$goalInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$goalInformationForm.valid()) {
                return;
            }

            var goal = _$goalInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _goalsService.createOrEdit(
				goal
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditGoalModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);