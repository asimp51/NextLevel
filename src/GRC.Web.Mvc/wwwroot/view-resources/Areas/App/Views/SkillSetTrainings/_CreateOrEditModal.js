ï»¿(function ($) {
    app.modals.CreateOrEditSkillSetTrainingModal = function () {

        var _skillSetTrainingsService = abp.services.app.skillSetTrainings;

        var _modalManager;
        var _$skillSetTrainingInformationForm = null;

		        var _SkillSetTrainingskillSetLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSetTrainings/SkillSetLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetTrainings/_SkillSetTrainingSkillSetLookupTableModal.js',
            modalClass: 'SkillSetLookupTableModal'
        });        var _SkillSetTrainingtrainingLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSetTrainings/TrainingLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetTrainings/_SkillSetTrainingTrainingLookupTableModal.js',
            modalClass: 'TrainingLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$skillSetTrainingInformationForm = _modalManager.getModal().find('form[name=SkillSetTrainingInformationsForm]');
            _$skillSetTrainingInformationForm.validate();
        };

		          $('#OpenSkillSetLookupTableButton').click(function () {

            var skillSetTraining = _$skillSetTrainingInformationForm.serializeFormToObject();

            _SkillSetTrainingskillSetLookupTableModal.open({ id: skillSetTraining.skillSetId, displayName: skillSetTraining.skillSetTitle }, function (data) {
                _$skillSetTrainingInformationForm.find('input[name=skillSetTitle]').val(data.displayName); 
                _$skillSetTrainingInformationForm.find('input[name=skillSetId]').val(data.id); 
            });
        });
		
		$('#ClearSkillSetTitleButton').click(function () {
                _$skillSetTrainingInformationForm.find('input[name=skillSetTitle]').val(''); 
                _$skillSetTrainingInformationForm.find('input[name=skillSetId]').val(''); 
        });
		
        $('#OpenTrainingLookupTableButton').click(function () {

            var skillSetTraining = _$skillSetTrainingInformationForm.serializeFormToObject();

            _SkillSetTrainingtrainingLookupTableModal.open({ id: skillSetTraining.trainingId, displayName: skillSetTraining.trainingTitle }, function (data) {
                _$skillSetTrainingInformationForm.find('input[name=trainingTitle]').val(data.displayName); 
                _$skillSetTrainingInformationForm.find('input[name=trainingId]').val(data.id); 
            });
        });
		
		$('#ClearTrainingTitleButton').click(function () {
                _$skillSetTrainingInformationForm.find('input[name=trainingTitle]').val(''); 
                _$skillSetTrainingInformationForm.find('input[name=trainingId]').val(''); 
        });
		


        this.save = function () {
            if (!_$skillSetTrainingInformationForm.valid()) {
                return;
            }
            if ($('#SkillSetTraining_SkillSetId').prop('required') && $('#SkillSetTraining_SkillSetId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SkillSet')));
                return;
            }
            if ($('#SkillSetTraining_TrainingId').prop('required') && $('#SkillSetTraining_TrainingId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Training')));
                return;
            }

            

            var skillSetTraining = _$skillSetTrainingInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _skillSetTrainingsService.createOrEdit(
				skillSetTraining
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSkillSetTrainingModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);