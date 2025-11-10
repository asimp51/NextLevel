ï»¿(function ($) {
    app.modals.CreateOrEditDocumentCategoryModal = function () {

        var _documentCategoriesService = abp.services.app.documentCategories;

        var _modalManager;
        var _$ltAuditCriteriaInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$documentCategoryInformationForm = _modalManager.getModal().find('form[name=DocumentCategoryInformationsForm]');
            _$documentCategoryInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$documentCategoryInformationForm.valid()) {
                return;
            }
          
            var documentCategory = _$documentCategoryInformationForm.serializeFormToObject();
			 _modalManager.setBusy(true);
            _documentCategoriesService.createOrEdit(
                documentCategory
            ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
                abp.event.trigger('app.createOrEditDocumentCategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);