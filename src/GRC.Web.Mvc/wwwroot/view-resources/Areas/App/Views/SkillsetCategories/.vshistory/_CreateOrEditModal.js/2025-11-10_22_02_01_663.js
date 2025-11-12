ï»¿(function ($) {
    app.modals.CreateOrEditSkillsetCategoryModal = function () {

        var _skillsetCategoriesService = abp.services.app.skillsetCategories;

        var _modalManager;
        var _$skillsetCategoryInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$skillsetCategoryInformationForm = _modalManager.getModal().find('form[name=SkillsetCategoryInformationsForm]');
            _$skillsetCategoryInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$skillsetCategoryInformationForm.valid()) {
                return;
            }

            

            var skillsetCategory = _$skillsetCategoryInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _skillsetCategoriesService.createOrEdit(
				skillsetCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSkillsetCategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);