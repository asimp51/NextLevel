ï»¿(function ($) {
    app.modals.CreateOrEditEstimatesLossValueModal = function () {

        var _estimatesLossValuesService = abp.services.app.estimatesLossValues;

        var _modalManager;
        var _$estimatesLossValueInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$estimatesLossValueInformationForm = _modalManager.getModal().find('form[name=EstimatesLossValueInformationsForm]');
            _$estimatesLossValueInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$estimatesLossValueInformationForm.valid()) {
                return;
            }

            

            var estimatesLossValue = _$estimatesLossValueInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _estimatesLossValuesService.createOrEdit(
				estimatesLossValue
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditEstimatesLossValueModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);