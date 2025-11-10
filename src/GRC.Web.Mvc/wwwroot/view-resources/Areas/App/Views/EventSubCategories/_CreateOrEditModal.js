ï»¿(function ($) {
    app.modals.CreateOrEditEventSubCategoryModal = function () {

        var _eventSubCategoriesService = abp.services.app.eventSubCategories;

        var _modalManager;
        var _$eventSubCategoryInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$eventSubCategoryInformationForm = _modalManager.getModal().find('form[name=EventSubCategoryInformationsForm]');
            _$eventSubCategoryInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$eventSubCategoryInformationForm.valid()) {
                return;
            }

            var eventSubCategory = _$eventSubCategoryInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _eventSubCategoriesService.createOrEdit(
				eventSubCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditEventSubCategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);