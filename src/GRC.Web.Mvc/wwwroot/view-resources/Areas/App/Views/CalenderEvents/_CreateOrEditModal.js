(function ($) {
    app.modals.CreateOrEditCalenderEventModal = function () {

        var _calenderEventsService = abp.services.app.calenderEvents;

        var _modalManager;
        var _$calenderEventInformationForm = null;

		        var _CalenderEventprojectLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CalenderEvents/ProjectLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/CalenderEvents/_CalenderEventProjectLookupTableModal.js',
            modalClass: 'ProjectLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$calenderEventInformationForm = _modalManager.getModal().find('form[name=CalenderEventInformationsForm]');
            _$calenderEventInformationForm.validate();
        };

		          $('#OpenProjectLookupTableButton').click(function () {

            var calenderEvent = _$calenderEventInformationForm.serializeFormToObject();

            _CalenderEventprojectLookupTableModal.open({ id: calenderEvent.projectId, displayName: calenderEvent.projectName }, function (data) {
                _$calenderEventInformationForm.find('input[name=projectName]').val(data.displayName); 
                _$calenderEventInformationForm.find('input[name=projectId]').val(data.id); 
            });
        });
		
		$('#ClearProjectNameButton').click(function () {
                _$calenderEventInformationForm.find('input[name=projectName]').val(''); 
                _$calenderEventInformationForm.find('input[name=projectId]').val(''); 
        });
		


        this.save = function () {
            if (!_$calenderEventInformationForm.valid()) {
                return;
            }
            if ($('#CalenderEvent_ProjectId').prop('required') && $('#CalenderEvent_ProjectId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Project')));
                return;
            }

            var calenderEvent = _$calenderEventInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _calenderEventsService.createOrEdit(
				calenderEvent
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditCalenderEventModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);