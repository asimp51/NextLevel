(function ($) {
    app.modals.CreateOrEditBusinessImpactModal = function () {

        var _businessImpactsService = abp.services.app.businessImpacts;

        var _modalManager;
        var _$businessImpactInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$businessImpactInformationForm = _modalManager.getModal().find('form[name=BusinessImpactInformationsForm]');
            _$businessImpactInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$businessImpactInformationForm.valid()) {
                return;
            }

            

            var businessImpact = _$businessImpactInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _businessImpactsService.createOrEdit(
				businessImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBusinessImpactModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);