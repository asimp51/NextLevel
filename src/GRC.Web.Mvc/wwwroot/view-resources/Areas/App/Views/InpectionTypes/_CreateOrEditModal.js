(function ($) {
    app.modals.CreateOrEditInpectionTypeModal = function () {

        var _inpectionTypesService = abp.services.app.inpectionTypes;

        var _modalManager;
        var _$inpectionTypeInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$inpectionTypeInformationForm = _modalManager.getModal().find('form[name=InpectionTypeInformationsForm]');
            _$inpectionTypeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$inpectionTypeInformationForm.valid()) {
                return;
            }

            

            var inpectionType = _$inpectionTypeInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _inpectionTypesService.createOrEdit(
				inpectionType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInpectionTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);