(function ($) {
    app.modals.CreateOrEditTaskPriorityModal = function () {

        var _taskPrioritiesService = abp.services.app.taskPriorities;

        var _modalManager;
        var _$taskPriorityInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$taskPriorityInformationForm = _modalManager.getModal().find('form[name=TaskPriorityInformationsForm]');
            _$taskPriorityInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$taskPriorityInformationForm.valid()) {
                return;
            }

            var taskPriority = _$taskPriorityInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _taskPrioritiesService.createOrEdit(
				taskPriority
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTaskPriorityModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);