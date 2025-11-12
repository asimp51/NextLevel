ï»¿(function ($) {
    app.modals.CreateOrEditTrainingRequiredModal = function () {

        var _trainingRequiredsService = abp.services.app.trainingRequireds;

        var _modalManager;
        var _$trainingRequiredInformationForm = null;

		        var _TrainingRequireduserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TrainingRequireds/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TrainingRequireds/_TrainingRequiredUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$trainingRequiredInformationForm = _modalManager.getModal().find('form[name=TrainingRequiredInformationsForm]');
            _$trainingRequiredInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var trainingRequired = _$trainingRequiredInformationForm.serializeFormToObject();

            _TrainingRequireduserLookupTableModal.open({ id: trainingRequired.userId, displayName: trainingRequired.userName }, function (data) {
                _$trainingRequiredInformationForm.find('input[name=userName]').val(data.displayName); 
                _$trainingRequiredInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$trainingRequiredInformationForm.find('input[name=userName]').val(''); 
                _$trainingRequiredInformationForm.find('input[name=userId]').val(''); 
        });
		


        this.save = function () {
            if (!_$trainingRequiredInformationForm.valid()) {
                return;
            }
            if ($('#TrainingRequired_UserId').prop('required') && $('#TrainingRequired_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            

            var trainingRequired = _$trainingRequiredInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _trainingRequiredsService.createOrEdit(
				trainingRequired
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTrainingRequiredModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);