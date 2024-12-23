(function ($) {
    app.modals.CreateOrEditBCDependencyModal = function () {

        var _bcDependenciesService = abp.services.app.bCDependencies;

        var _modalManager;
        var _$bcDependencyInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcDependencyInformationForm = _modalManager.getModal().find('form[name=BCDependencyInformationsForm]');
            _$bcDependencyInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$bcDependencyInformationForm.valid()) {
                return;
            }

            

            var bcDependency = _$bcDependencyInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _bcDependenciesService.createOrEdit(
				bcDependency
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCDependencyModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);