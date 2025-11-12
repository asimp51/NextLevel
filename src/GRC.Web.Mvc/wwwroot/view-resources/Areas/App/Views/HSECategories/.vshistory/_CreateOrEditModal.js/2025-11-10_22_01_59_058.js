ï»¿(function ($) {
    app.modals.CreateOrEditHSECategoryModal = function () {

        var _hseCategoriesService = abp.services.app.hSECategories;

        var _modalManager;
        var _$hseCategoryInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$hseCategoryInformationForm = _modalManager.getModal().find('form[name=HSECategoryInformationsForm]');
            _$hseCategoryInformationForm.validate();
        };


     


        this.save = function () {
            if (!_$hseCategoryInformationForm.valid()) {
                return;
            }
            debugger;
            var hseCategory = _$hseCategoryInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _hseCategoriesService.createOrEdit(
				hseCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditHSECategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);