ï»¿(function ($) {
    app.modals.CreateOrEditProjectDependencyModal = function () {

        var _projectDependenciesService = abp.services.app.projectDependencies;

        var _modalManager;
        var _$projectDependencyInformationForm = null;

		        var _ProjectDependencyprojectLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectDependencies/ProjectLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectDependencies/_ProjectDependencyProjectLookupTableModal.js',
            modalClass: 'ProjectLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$projectDependencyInformationForm = _modalManager.getModal().find('form[name=ProjectDependencyInformationsForm]');
            _$projectDependencyInformationForm.validate();
        };

		          $('#OpenProjectLookupTableButton').click(function () {

            var projectDependency = _$projectDependencyInformationForm.serializeFormToObject();

            _ProjectDependencyprojectLookupTableModal.open({ id: projectDependency.projectId, displayName: projectDependency.projectName }, function (data) {
                _$projectDependencyInformationForm.find('input[name=projectName]').val(data.displayName); 
                _$projectDependencyInformationForm.find('input[name=projectId]').val(data.id); 
            });
        });
		
		$('#ClearProjectNameButton').click(function () {
                _$projectDependencyInformationForm.find('input[name=projectName]').val(''); 
                _$projectDependencyInformationForm.find('input[name=projectId]').val(''); 
        });
		


        this.save = function () {
            if (!_$projectDependencyInformationForm.valid()) {
                return;
            }
            if ($('#ProjectDependency_ProjectId').prop('required') && $('#ProjectDependency_ProjectId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Project')));
                return;
            }

            var projectDependency = _$projectDependencyInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _projectDependenciesService.createOrEdit(
				projectDependency
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditProjectDependencyModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);