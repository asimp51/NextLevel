(function ($) {
    app.modals.CreateOrEditProjectFileModal = function () {

        var _projectFilesService = abp.services.app.projectFiles;

        var _modalManager;
        var _$projectFileInformationForm = null;

		        var _ProjectFileprojectLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/ProjectLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_ProjectFileProjectLookupTableModal.js',
            modalClass: 'ProjectLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$projectFileInformationForm = _modalManager.getModal().find('form[name=ProjectFileInformationsForm]');
            _$projectFileInformationForm.validate();
        };

		          $('#OpenProjectLookupTableButton').click(function () {
                      debugger;
            var projectFile = _$projectFileInformationForm.serializeFormToObject();

            _ProjectFileprojectLookupTableModal.open({ id: projectFile.projectId, displayName: projectFile.projectName }, function (data) {
                _$projectFileInformationForm.find('input[name=projectName]').val(data.displayName); 
                _$projectFileInformationForm.find('input[name=projectId]').val(data.id); 
            });
        });
		
		$('#ClearProjectNameButton').click(function () {
                _$projectFileInformationForm.find('input[name=projectName]').val(''); 
                _$projectFileInformationForm.find('input[name=projectId]').val(''); 
        });
		


        this.save = function () {
            if (!_$projectFileInformationForm.valid()) {
                return;
            }
            if ($('#ProjectFile_ProjectId').prop('required') && $('#ProjectFile_ProjectId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Project')));
                return;
            }

            var projectFile = _$projectFileInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _projectFilesService.createOrEdit(
				projectFile
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditProjectFileModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);