ï»¿(function ($) {
    app.modals.CreateOrEditMOCCategoryModal = function () {

        var _mocCategoriesService = abp.services.app.mOCCategories;

        var _modalManager;
        var _$mocCategoryInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$mocCategoryInformationForm = _modalManager.getModal().find('form[name=MOCCategoryInformationsForm]');
            _$mocCategoryInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$mocCategoryInformationForm.valid()) {
                return;
            }

            

            var mocCategory = _$mocCategoryInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _mocCategoriesService.createOrEdit(
				mocCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditMOCCategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);