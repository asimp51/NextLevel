(function ($) {
    app.modals.CreateOrEditAgendaTaskModal = function () {

        var _agendaTasksService = abp.services.app.agendaTasks;

        var _modalManager;
        var _$agendaTaskInformationForm = null;

		        var _AgendaTaskuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaTasks/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_AgendaTaskUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
        debugger;
        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
           
            modal.find(".Prog").ionRangeSlider({
                min: 0,
                max: 100,
                // from: 550
                grid: true,
                prefix: "%"
            });
          
            modal.find(".selectpicker").selectpicker();
            _$agendaTaskInformationForm = _modalManager.getModal().find('form[name=AgendaTaskInformationsForm]');
            _$agendaTaskInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var agendaTask = _$agendaTaskInformationForm.serializeFormToObject();

            _AgendaTaskuserLookupTableModal.open({ id: agendaTask.assignedTo, displayName: agendaTask.userName }, function (data) {
                _$agendaTaskInformationForm.find('input[name=userName]').val(data.displayName); 
                _$agendaTaskInformationForm.find('input[name=assignedTo]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$agendaTaskInformationForm.find('input[name=userName]').val(''); 
                _$agendaTaskInformationForm.find('input[name=assignedTo]').val(''); 
        });
		
        

        this.save = function () {
            if (!_$agendaTaskInformationForm.valid()) {
                return;
            }
            if ($('#AgendaTask_AssignedTo').prop('required') && $('#AgendaTask_AssignedTo').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var agendaTask = _$agendaTaskInformationForm.serializeFormToObject();
            debugger;
			 _modalManager.setBusy(true);
			 _agendaTasksService.createOrEdit(
				agendaTask
			 ).done(function () {
                 abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
                 abp.event.trigger('app.createOrEditAgendaTaskModalSaved');
                 //_createOrEditKR.close();
                 //_createOrEditKR.open({ id: $("#MasterRecordId").val()});
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);