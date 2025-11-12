ï»¿(function ($) {
    app.modals.CreateOrEditTodoAssigneeModal = function () {

        var _todoAssigneesService = abp.services.app.todoAssignees;

        var _modalManager;
        var _$todoAssigneeInformationForm = null;

		        var _TodoAssigneetodolistLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TodoAssignees/TodolistLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TodoAssignees/_TodoAssigneeTodolistLookupTableModal.js',
            modalClass: 'TodolistLookupTableModal'
        });        var _TodoAssigneeuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TodoAssignees/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TodoAssignees/_TodoAssigneeUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$todoAssigneeInformationForm = _modalManager.getModal().find('form[name=TodoAssigneeInformationsForm]');
            _$todoAssigneeInformationForm.validate();
        };

		          $('#OpenTodolistLookupTableButton').click(function () {

            var todoAssignee = _$todoAssigneeInformationForm.serializeFormToObject();

            _TodoAssigneetodolistLookupTableModal.open({ id: todoAssignee.todolistId, displayName: todoAssignee.todolistTitle }, function (data) {
                _$todoAssigneeInformationForm.find('input[name=todolistTitle]').val(data.displayName); 
                _$todoAssigneeInformationForm.find('input[name=todolistId]').val(data.id); 
            });
        });
		
		$('#ClearTodolistTitleButton').click(function () {
                _$todoAssigneeInformationForm.find('input[name=todolistTitle]').val(''); 
                _$todoAssigneeInformationForm.find('input[name=todolistId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var todoAssignee = _$todoAssigneeInformationForm.serializeFormToObject();

            _TodoAssigneeuserLookupTableModal.open({ id: todoAssignee.userId, displayName: todoAssignee.userName }, function (data) {
                _$todoAssigneeInformationForm.find('input[name=userName]').val(data.displayName); 
                _$todoAssigneeInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$todoAssigneeInformationForm.find('input[name=userName]').val(''); 
                _$todoAssigneeInformationForm.find('input[name=userId]').val(''); 
        });
		


        this.save = function () {
            if (!_$todoAssigneeInformationForm.valid()) {
                return;
            }
            if ($('#TodoAssignee_TodolistId').prop('required') && $('#TodoAssignee_TodolistId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Todolist')));
                return;
            }
            if ($('#TodoAssignee_UserId').prop('required') && $('#TodoAssignee_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var todoAssignee = _$todoAssigneeInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _todoAssigneesService.createOrEdit(
				todoAssignee
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTodoAssigneeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);