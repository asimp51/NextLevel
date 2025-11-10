ï»¿(function ($) {
    app.modals.CreateOrEditTypeOfChangeModal = function () {

        var _typeOfChangesService = abp.services.app.typeOfChanges;

        var _modalManager;
        var _$typeOfChangeInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$typeOfChangeInformationForm = _modalManager.getModal().find('form[name=TypeOfChangeInformationsForm]');
            _$typeOfChangeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$typeOfChangeInformationForm.valid()) {
                return;
            }

            

            var typeOfChange = _$typeOfChangeInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _typeOfChangesService.createOrEdit(
				typeOfChange
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTypeOfChangeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);