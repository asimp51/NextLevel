(function ($) {
    app.modals.CreateOrEditInspectionLocationModal = function () {

        var _inspectionLocationsService = abp.services.app.inspectionLocations;

        var _modalManager;
        var _$inspectionLocationInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$inspectionLocationInformationForm = _modalManager.getModal().find('form[name=InspectionLocationInformationsForm]');
            _$inspectionLocationInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$inspectionLocationInformationForm.valid()) {
                return;
            }

            

            var inspectionLocation = _$inspectionLocationInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _inspectionLocationsService.createOrEdit(
				inspectionLocation
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInspectionLocationModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);