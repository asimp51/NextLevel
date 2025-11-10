ï»¿(function ($) {
    app.modals.CreateOrEditTrainingModal = function () {

        var _trainingsService = abp.services.app.trainings;

        var _modalManager;
        var _$trainingInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;
           
			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

           
            _$trainingInformationForm = _modalManager.getModal().find('form[name=TrainingInformationsForm]');
            _$trainingInformationForm.validate();
              modal.find('#organization_UnitIds').select2({
                placeholder: "Select Company",
                allowClear: false,
                width: 'resolve'
            });
        };

		  

        this.save = function () {
            if (!_$trainingInformationForm.valid()) {
                return;
            }

            

            var training = _$trainingInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _trainingsService.createOrEdit(
				training
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTrainingModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);