ï»¿(function ($) {
    app.modals.CreateOrEditTblQMSIssueCategoryModal = function () {

        var _issueCategoriesService = abp.services.app.issueCategories;
           

        var _modalManager;
        var _$issueCategoryInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$issueCategoryInformationForm = _modalManager.getModal().find('form[name=IssueCategoryInformationsForm]');
            _$issueCategoryInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$issueCategoryInformationForm.valid()) {
                return;
            }

            var issueCategory = _$issueCategoryInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
            _issueCategoriesService.createOrEdit(
                 issueCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
                 abp.event.trigger('app.createOrEditIssueCategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);