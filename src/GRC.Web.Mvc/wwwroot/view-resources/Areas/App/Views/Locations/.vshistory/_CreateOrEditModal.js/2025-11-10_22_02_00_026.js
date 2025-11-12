ï»¿(function ($) {
    app.modals.CreateOrEditLocationModal = function () {

        var _locationsService = abp.services.app.locations;

        var _modalManager;
        var _$locationInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$locationInformationForm = _modalManager.getModal().find('form[name=LocationInformationsForm]');
            _$locationInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$locationInformationForm.valid()) {
                return;
            }

            

            var location = _$locationInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _locationsService.createOrEdit(
				location
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditLocationModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);