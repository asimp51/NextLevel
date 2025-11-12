ï»¿(function ($) {
    app.modals.CreateOrEditTodoPriorityModal = function () {

        var _todoPrioritiesService = abp.services.app.todoPriorities;

        var _modalManager;
        var _$todoPriorityInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$todoPriorityInformationForm = _modalManager.getModal().find('form[name=TodoPriorityInformationsForm]');
            _$todoPriorityInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$todoPriorityInformationForm.valid()) {
                return;
            }

            var todoPriority = _$todoPriorityInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _todoPrioritiesService.createOrEdit(
				todoPriority
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTodoPriorityModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);