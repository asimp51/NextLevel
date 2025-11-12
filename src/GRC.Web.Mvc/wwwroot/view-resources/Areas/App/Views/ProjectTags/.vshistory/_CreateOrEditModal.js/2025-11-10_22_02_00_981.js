ï»¿(function ($) {
    app.modals.CreateOrEditProjectTagModal = function () {

        var _projectTagsService = abp.services.app.projectTags;

        var _modalManager;
        var _$projectTagInformationForm = null;

		        var _ProjectTagprojectLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectTags/ProjectLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectTags/_ProjectTagProjectLookupTableModal.js',
            modalClass: 'ProjectLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$projectTagInformationForm = _modalManager.getModal().find('form[name=ProjectTagInformationsForm]');
            _$projectTagInformationForm.validate();
        };

		          $('#OpenProjectLookupTableButton').click(function () {

            var projectTag = _$projectTagInformationForm.serializeFormToObject();

            _ProjectTagprojectLookupTableModal.open({ id: projectTag.projectId, displayName: projectTag.projectName }, function (data) {
                _$projectTagInformationForm.find('input[name=projectName]').val(data.displayName); 
                _$projectTagInformationForm.find('input[name=projectId]').val(data.id); 
            });
        });
		
		$('#ClearProjectNameButton').click(function () {
                _$projectTagInformationForm.find('input[name=projectName]').val(''); 
                _$projectTagInformationForm.find('input[name=projectId]').val(''); 
        });
		


        this.save = function () {
            if (!_$projectTagInformationForm.valid()) {
                return;
            }
            if ($('#ProjectTag_ProjectId').prop('required') && $('#ProjectTag_ProjectId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Project')));
                return;
            }

            var projectTag = _$projectTagInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _projectTagsService.createOrEdit(
				projectTag
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditProjectTagModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);