ï»¿(function ($) {
    app.modals.CreateOrEditKPICategoryModal = function () {

        var _kpiCategoriesService = abp.services.app.kPICategories;

        var _modalManager;
        var _$kpiCategoryInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$kpiCategoryInformationForm = _modalManager.getModal().find('form[name=KPICategoryInformationsForm]');
            _$kpiCategoryInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$kpiCategoryInformationForm.valid()) {
                return;
            }

            

            var kpiCategory = _$kpiCategoryInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _kpiCategoriesService.createOrEdit(
				kpiCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditKPICategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);