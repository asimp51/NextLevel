ï»¿(function ($) {
    app.modals.CreateOrEditDifficultyTypeModal = function () {

        var _difficultyTypesService = abp.services.app.difficultyTypes;

        var _modalManager;
        var _$difficultyTypeInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$difficultyTypeInformationForm = _modalManager.getModal().find('form[name=DifficultyTypeInformationsForm]');
            _$difficultyTypeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$difficultyTypeInformationForm.valid()) {
                return;
            }

            

            var difficultyType = _$difficultyTypeInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _difficultyTypesService.createOrEdit(
				difficultyType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditDifficultyTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);