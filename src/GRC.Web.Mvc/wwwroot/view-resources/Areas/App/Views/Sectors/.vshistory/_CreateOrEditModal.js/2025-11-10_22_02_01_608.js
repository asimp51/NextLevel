ï»¿(function ($) {
    app.modals.CreateOrEditSectorModal = function () {

        var _sectorsService = abp.services.app.sectors;

        var _modalManager;
        var _$sectorInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$sectorInformationForm = _modalManager.getModal().find('form[name=SectorInformationsForm]');
            _$sectorInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$sectorInformationForm.valid()) {
                return;
            }

            

            var sector = _$sectorInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _sectorsService.createOrEdit(
				sector
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSectorModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);