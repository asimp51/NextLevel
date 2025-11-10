ï»¿(function ($) {
    app.modals.CreateOrEditProjectRiskModal = function () {

        var _projectRisksService = abp.services.app.projectRisks;

        var _modalManager;
        var _$projectRiskInformationForm = null;

		        var _ProjectRiskprojectSubTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectRisks/ProjectSubTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectRisks/_ProjectRiskProjectSubTypeLookupTableModal.js',
            modalClass: 'ProjectSubTypeLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$projectRiskInformationForm = _modalManager.getModal().find('form[name=ProjectRiskInformationsForm]');
            _$projectRiskInformationForm.validate();
        };

		          $('#OpenProjectSubTypeLookupTableButton').click(function () {

            var projectRisk = _$projectRiskInformationForm.serializeFormToObject();

            _ProjectRiskprojectSubTypeLookupTableModal.open({ id: projectRisk.projectSubTypeId, displayName: projectRisk.projectSubTypeTitle }, function (data) {
                _$projectRiskInformationForm.find('input[name=projectSubTypeTitle]').val(data.displayName); 
                _$projectRiskInformationForm.find('input[name=projectSubTypeId]').val(data.id); 
            });
        });
		
		$('#ClearProjectSubTypeTitleButton').click(function () {
                _$projectRiskInformationForm.find('input[name=projectSubTypeTitle]').val(''); 
                _$projectRiskInformationForm.find('input[name=projectSubTypeId]').val(''); 
        });
		


        this.save = function () {
            if (!_$projectRiskInformationForm.valid()) {
                return;
            }
            if ($('#ProjectRisk_ProjectSubTypeId').prop('required') && $('#ProjectRisk_ProjectSubTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ProjectSubType')));
                return;
            }

            

            var projectRisk = _$projectRiskInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _projectRisksService.createOrEdit(
				projectRisk
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditProjectRiskModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);