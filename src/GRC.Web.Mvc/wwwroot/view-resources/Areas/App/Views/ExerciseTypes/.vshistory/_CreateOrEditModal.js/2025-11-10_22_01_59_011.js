ï»¿(function ($) {
    app.modals.CreateOrEditExerciseTypeModal = function () {

        var _exerciseTypesService = abp.services.app.exerciseTypes;

        var _modalManager;
        var _$exerciseTypeInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$exerciseTypeInformationForm = _modalManager.getModal().find('form[name=ExerciseTypeInformationsForm]');
            _$exerciseTypeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$exerciseTypeInformationForm.valid()) {
                return;
            }

            

            var exerciseType = _$exerciseTypeInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _exerciseTypesService.createOrEdit(
				exerciseType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditExerciseTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);