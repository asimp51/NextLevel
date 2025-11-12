ï»¿(function ($) {
    app.modals.CreateOrEditTaskDependencyModal = function () {

        var _taskDependenciesService = abp.services.app.taskDependencies;

        var _modalManager;
        var _$taskDependencyInformationForm = null;

		        var _TaskDependencytodolistLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskDependencies/TodolistLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TaskDependencies/_TaskDependencyTodolistLookupTableModal.js',
            modalClass: 'TodolistLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$taskDependencyInformationForm = _modalManager.getModal().find('form[name=TaskDependencyInformationsForm]');
            _$taskDependencyInformationForm.validate();
        };

		          $('#OpenTodolistLookupTableButton').click(function () {

            var taskDependency = _$taskDependencyInformationForm.serializeFormToObject();

            _TaskDependencytodolistLookupTableModal.open({ id: taskDependency.todolistId, displayName: taskDependency.todolistTitle }, function (data) {
                _$taskDependencyInformationForm.find('input[name=todolistTitle]').val(data.displayName); 
                _$taskDependencyInformationForm.find('input[name=todolistId]').val(data.id); 
            });
        });
		
		$('#ClearTodolistTitleButton').click(function () {
                _$taskDependencyInformationForm.find('input[name=todolistTitle]').val(''); 
                _$taskDependencyInformationForm.find('input[name=todolistId]').val(''); 
        });
		


        this.save = function () {
            if (!_$taskDependencyInformationForm.valid()) {
                return;
            }
            if ($('#TaskDependency_TodolistId').prop('required') && $('#TaskDependency_TodolistId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Todolist')));
                return;
            }

            var taskDependency = _$taskDependencyInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _taskDependenciesService.createOrEdit(
				taskDependency
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTaskDependencyModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);