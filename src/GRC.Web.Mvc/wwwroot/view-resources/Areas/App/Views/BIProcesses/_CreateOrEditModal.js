(function ($) {
    app.modals.CreateOrEditBIProcessModal = function () {

        var _biProcessesService = abp.services.app.biProcesses;

        var _modalManager;
        var _$biProcessInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$biProcessInformationForm = _modalManager.getModal().find('form[name=BIProcessInformationsForm]');
            _$biProcessInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$biProcessInformationForm.valid()) {
                return;
            }

            

            var biProcess = _$biProcessInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _biProcessesService.createOrEdit(
				biProcess
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBIProcessModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);