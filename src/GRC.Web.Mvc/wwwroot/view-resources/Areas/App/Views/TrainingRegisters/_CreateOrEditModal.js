(function ($) {
    app.modals.CreateOrEditTrainingRegisterModal = function () {

        var _trainingRegistersService = abp.services.app.trainingRegisters;

        var _modalManager;
        var _$trainingRegisterInformationForm = null;

		        var _TrainingRegistertrainingLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TrainingRegisters/TrainingLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TrainingRegisters/_TrainingRegisterTrainingLookupTableModal.js',
            modalClass: 'TrainingLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$trainingRegisterInformationForm = _modalManager.getModal().find('form[name=TrainingRegisterInformationsForm]');
            _$trainingRegisterInformationForm.validate();
        };

		          $('#OpenTrainingLookupTableButton').click(function () {

            var trainingRegister = _$trainingRegisterInformationForm.serializeFormToObject();

            _TrainingRegistertrainingLookupTableModal.open({ id: trainingRegister.trainingId, displayName: trainingRegister.trainingTitle }, function (data) {
                _$trainingRegisterInformationForm.find('input[name=trainingTitle]').val(data.displayName); 
                _$trainingRegisterInformationForm.find('input[name=trainingId]').val(data.id); 
            });
        });
		
		$('#ClearTrainingTitleButton').click(function () {
                _$trainingRegisterInformationForm.find('input[name=trainingTitle]').val(''); 
                _$trainingRegisterInformationForm.find('input[name=trainingId]').val(''); 
        });
		


        this.save = function () {
            if (!_$trainingRegisterInformationForm.valid()) {
                return;
            }
            if ($('#TrainingRegister_TrainingId').prop('required') && $('#TrainingRegister_TrainingId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Training')));
                return;
            }

            

            var trainingRegister = _$trainingRegisterInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _trainingRegistersService.createOrEdit(
				trainingRegister
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTrainingRegisterModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);