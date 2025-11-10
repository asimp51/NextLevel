ï»¿(function ($) {
    app.modals.CreateOrEditRiskCategoryModal = function () {

        var _riskCategoriesService = abp.services.app.riskCategories;

        var _modalManager;
        var _$riskCategoryInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskCategoryInformationForm = _modalManager.getModal().find('form[name=RiskCategoryInformationsForm]');
            _$riskCategoryInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$riskCategoryInformationForm.valid()) {
                return;
            }

            

            var riskCategory = _$riskCategoryInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _riskCategoriesService.createOrEdit(
				riskCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRiskCategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);