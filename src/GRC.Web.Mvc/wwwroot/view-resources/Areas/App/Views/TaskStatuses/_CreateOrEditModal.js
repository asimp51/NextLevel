(function ($) {
    app.modals.CreateOrEditTaskStatusModal = function () {

        var _taskStatusesService = abp.services.app.taskStatuses;

        var _modalManager;
        var _$taskStatusInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$taskStatusInformationForm = _modalManager.getModal().find('form[name=TaskStatusInformationsForm]');
            _$taskStatusInformationForm.validate();

            modal.find('.dropdown-multilevel a').on('click', function () {
                debugger
                var theadColor = $(this).css("background-color");

                console.log(theadColor);

                $('#CIcon').css('background-color', theadColor);
                $('#Project_Color').val(theadColor);


            });
        };

		  

        this.save = function () {
            if (!_$taskStatusInformationForm.valid()) {
                return;
            }

            var taskStatus = _$taskStatusInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _taskStatusesService.createOrEdit(
				taskStatus
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
                 _modalManager.close();
                 abp.event.trigger('app.UpdateBoard');
               //abp.event.trigger('app.createOrEditTaskStatusModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);