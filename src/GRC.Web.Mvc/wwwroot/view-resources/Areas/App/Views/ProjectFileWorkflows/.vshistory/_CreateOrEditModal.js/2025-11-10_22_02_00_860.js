ï»¿(function ($) {
    app.modals.CreateOrEditProjectFileWorkflowModal = function () {

        var _projectFileWorkflowsService = abp.services.app.projectFileWorkflows;

        var _modalManager;
        var _$projectFileWorkflowInformationForm = null;

		        var _ProjectFileWorkflowuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFileWorkflows/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFileWorkflows/_ProjectFileWorkflowUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _ProjectFileWorkflowprojectFileLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFileWorkflows/ProjectFileLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFileWorkflows/_ProjectFileWorkflowProjectFileLookupTableModal.js',
            modalClass: 'ProjectFileLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$projectFileWorkflowInformationForm = _modalManager.getModal().find('form[name=ProjectFileWorkflowInformationsForm]');
            _$projectFileWorkflowInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var projectFileWorkflow = _$projectFileWorkflowInformationForm.serializeFormToObject();

            _ProjectFileWorkflowuserLookupTableModal.open({ id: projectFileWorkflow.userId, displayName: projectFileWorkflow.userName }, function (data) {
                _$projectFileWorkflowInformationForm.find('input[name=userName]').val(data.displayName); 
                _$projectFileWorkflowInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$projectFileWorkflowInformationForm.find('input[name=userName]').val(''); 
                _$projectFileWorkflowInformationForm.find('input[name=userId]').val(''); 
        });
		
        $('#OpenProjectFileLookupTableButton').click(function () {

            var projectFileWorkflow = _$projectFileWorkflowInformationForm.serializeFormToObject();

            _ProjectFileWorkflowprojectFileLookupTableModal.open({ id: projectFileWorkflow.projectFileId, displayName: projectFileWorkflow.projectFileFileName }, function (data) {
                _$projectFileWorkflowInformationForm.find('input[name=projectFileFileName]').val(data.displayName); 
                _$projectFileWorkflowInformationForm.find('input[name=projectFileId]').val(data.id); 
            });
        });
		
		$('#ClearProjectFileFileNameButton').click(function () {
                _$projectFileWorkflowInformationForm.find('input[name=projectFileFileName]').val(''); 
                _$projectFileWorkflowInformationForm.find('input[name=projectFileId]').val(''); 
        });
		


        this.save = function () {
            if (!_$projectFileWorkflowInformationForm.valid()) {
                return;
            }
            if ($('#ProjectFileWorkflow_UserId').prop('required') && $('#ProjectFileWorkflow_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#ProjectFileWorkflow_ProjectFileId').prop('required') && $('#ProjectFileWorkflow_ProjectFileId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ProjectFile')));
                return;
            }

            var projectFileWorkflow = _$projectFileWorkflowInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _projectFileWorkflowsService.createOrEdit(
				projectFileWorkflow
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditProjectFileWorkflowModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);