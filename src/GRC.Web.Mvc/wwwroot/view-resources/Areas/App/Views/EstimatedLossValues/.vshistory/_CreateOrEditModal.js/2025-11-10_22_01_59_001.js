ï»¿(function ($) {
    app.modals.CreateOrEditEstimatedLossValueModal = function () {

        var _estimatedLossValuesService = abp.services.app.estimatedLossValues;

        var _modalManager;
        var _$estimatedLossValueInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$estimatedLossValueInformationForm = _modalManager.getModal().find('form[name=EstimatedLossValueInformationsForm]');
            _$estimatedLossValueInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$estimatedLossValueInformationForm.valid()) {
                return;
            }

            

            var estimatedLossValue = _$estimatedLossValueInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _estimatedLossValuesService.createOrEdit(
				estimatedLossValue
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditEstimatedLossValueModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);