ï»¿(function ($) {
    app.modals.CreateOrEditProjectSubTypeModal = function () {

        var _projectSubTypesService = abp.services.app.projectSubTypes;

        var _modalManager;
        var _$projectSubTypeInformationForm = null;

		        var _ProjectSubTypeprojectTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectSubTypes/ProjectTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectSubTypes/_ProjectSubTypeProjectTypeLookupTableModal.js',
            modalClass: 'ProjectTypeLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$projectSubTypeInformationForm = _modalManager.getModal().find('form[name=ProjectSubTypeInformationsForm]');
            _$projectSubTypeInformationForm.validate();
        };

		          $('#OpenProjectTypeLookupTableButton').click(function () {

            var projectSubType = _$projectSubTypeInformationForm.serializeFormToObject();

            _ProjectSubTypeprojectTypeLookupTableModal.open({ id: projectSubType.projectTypeId, displayName: projectSubType.projectTypeName }, function (data) {
                _$projectSubTypeInformationForm.find('input[name=projectTypeName]').val(data.displayName); 
                _$projectSubTypeInformationForm.find('input[name=projectTypeId]').val(data.id); 
            });
        });
		
		$('#ClearProjectTypeNameButton').click(function () {
                _$projectSubTypeInformationForm.find('input[name=projectTypeName]').val(''); 
                _$projectSubTypeInformationForm.find('input[name=projectTypeId]').val(''); 
        });
		


        this.save = function () {
            if (!_$projectSubTypeInformationForm.valid()) {
                return;
            }
            if ($('#ProjectSubType_ProjectTypeId').prop('required') && $('#ProjectSubType_ProjectTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ProjectType')));
                return;
            }

            var projectSubType = _$projectSubTypeInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _projectSubTypesService.createOrEdit(
				projectSubType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditProjectSubTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);