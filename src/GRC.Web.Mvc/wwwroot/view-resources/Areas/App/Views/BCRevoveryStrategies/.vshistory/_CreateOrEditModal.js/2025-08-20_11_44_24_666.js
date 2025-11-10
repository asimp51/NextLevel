ï»¿(function ($) {
    app.modals.CreateOrEditBCRevoveryStrategyModal = function () {

        var _bcRevoveryStrategiesService = abp.services.app.bCRevoveryStrategies;

        var _modalManager;
        var _$bcRevoveryStrategyInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcRevoveryStrategyInformationForm = _modalManager.getModal().find('form[name=BCRevoveryStrategyInformationsForm]');
            _$bcRevoveryStrategyInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$bcRevoveryStrategyInformationForm.valid()) {
                return;
            }

            

            var bcRevoveryStrategy = _$bcRevoveryStrategyInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _bcRevoveryStrategiesService.createOrEdit(
				bcRevoveryStrategy
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCRevoveryStrategyModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);