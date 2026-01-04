(function ($) {
    app.modals.CreateAnayticsCategoryModal = function () {

        var _anayticsCategoriesService = abp.services.app.anayticsCategories;

        var _modalManager;
        var _$anayticsCategoryInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$anayticsCategoryInformationForm = _modalManager.getModal().find('form[name=AnayticsCategoryInformationsForm]');
            _$anayticsCategoryInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$anayticsCategoryInformationForm.valid()) {
                return;
            }

            var anayticsCategory = _$anayticsCategoryInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
            _anayticsCategoriesService.createOrEdit(
                anayticsCategory
            ).done(function (result) {
               abp.notify.info(app.localize('SavedSuccessfully'));
                 _modalManager.setResult(result);
                 _modalManager.close();
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);