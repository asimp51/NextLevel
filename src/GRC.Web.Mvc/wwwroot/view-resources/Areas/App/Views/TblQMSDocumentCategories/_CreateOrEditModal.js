ï»¿(function ($) {
    app.modals.CreateOrEditTblQMSDocumentCategoryModal = function () {

        var _tblQMSDocumentCategoriesService = abp.services.app.tblQMSDocumentCategories;

        var _modalManager;
        var _$tblQMSDocumentCategoryInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$tblQMSDocumentCategoryInformationForm = _modalManager.getModal().find('form[name=TblQMSDocumentCategoryInformationsForm]');
            _$tblQMSDocumentCategoryInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$tblQMSDocumentCategoryInformationForm.valid()) {
                return;
            }

            var tblQMSDocumentCategory = _$tblQMSDocumentCategoryInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _tblQMSDocumentCategoriesService.createOrEdit(
				tblQMSDocumentCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTblQMSDocumentCategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);