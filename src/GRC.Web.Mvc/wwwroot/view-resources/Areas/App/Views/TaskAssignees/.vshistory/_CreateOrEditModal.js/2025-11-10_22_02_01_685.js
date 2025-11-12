ï»¿(function ($) {
    app.modals.CreateOrEditTaskAssigneeModal = function () {

        var _taskAssigneesService = abp.services.app.taskAssignees;

        var _modalManager;
        var _$taskAssigneeInformationForm = null;

		        var _TaskAssigneeuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskAssignees/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TaskAssignees/_TaskAssigneeUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _TaskAssigneeagendaTaskLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskAssignees/AgendaTaskLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TaskAssignees/_TaskAssigneeAgendaTaskLookupTableModal.js',
            modalClass: 'AgendaTaskLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$taskAssigneeInformationForm = _modalManager.getModal().find('form[name=TaskAssigneeInformationsForm]');
            _$taskAssigneeInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var taskAssignee = _$taskAssigneeInformationForm.serializeFormToObject();

            _TaskAssigneeuserLookupTableModal.open({ id: taskAssignee.assignedTo, displayName: taskAssignee.userName }, function (data) {
                _$taskAssigneeInformationForm.find('input[name=userName]').val(data.displayName); 
                _$taskAssigneeInformationForm.find('input[name=assignedTo]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$taskAssigneeInformationForm.find('input[name=userName]').val(''); 
                _$taskAssigneeInformationForm.find('input[name=assignedTo]').val(''); 
        });
		
        $('#OpenAgendaTaskLookupTableButton').click(function () {

            var taskAssignee = _$taskAssigneeInformationForm.serializeFormToObject();

            _TaskAssigneeagendaTaskLookupTableModal.open({ id: taskAssignee.agendaTaskId, displayName: taskAssignee.agendaTaskTaskTitle }, function (data) {
                _$taskAssigneeInformationForm.find('input[name=agendaTaskTaskTitle]').val(data.displayName); 
                _$taskAssigneeInformationForm.find('input[name=agendaTaskId]').val(data.id); 
            });
        });
		
		$('#ClearAgendaTaskTaskTitleButton').click(function () {
                _$taskAssigneeInformationForm.find('input[name=agendaTaskTaskTitle]').val(''); 
                _$taskAssigneeInformationForm.find('input[name=agendaTaskId]').val(''); 
        });
		


        this.save = function () {
            if (!_$taskAssigneeInformationForm.valid()) {
                return;
            }
            if ($('#TaskAssignee_AssignedTo').prop('required') && $('#TaskAssignee_AssignedTo').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#TaskAssignee_AgendaTaskId').prop('required') && $('#TaskAssignee_AgendaTaskId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('AgendaTask')));
                return;
            }

            var taskAssignee = _$taskAssigneeInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _taskAssigneesService.createOrEdit(
				taskAssignee
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTaskAssigneeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);