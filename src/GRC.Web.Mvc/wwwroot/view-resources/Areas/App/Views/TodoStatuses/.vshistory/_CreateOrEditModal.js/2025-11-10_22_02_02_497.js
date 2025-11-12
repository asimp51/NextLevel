ï»¿(function ($) {
    app.modals.CreateOrEditTodoStatusModal = function () {

        var _todoStatusesService = abp.services.app.todoStatuses;

        var _modalManager;
        var _$todoStatusInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$todoStatusInformationForm = _modalManager.getModal().find('form[name=TodoStatusInformationsForm]');
            _$todoStatusInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$todoStatusInformationForm.valid()) {
                return;
            }

            var todoStatus = _$todoStatusInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _todoStatusesService.createOrEdit(
				todoStatus
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
                 _modalManager.close();
                 abp.event.trigger('app.UpdateKanbanBoard');

             //  abp.event.trigger('app.createOrEditTodoStatusModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);