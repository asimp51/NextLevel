ï»¿(function ($) {
    app.modals.CreateOrEditIncidentCategoryModal = function () {

        var _incidentCategoriesService = abp.services.app.incidentCategories;

        var _modalManager;
        var _$incidentCategoryInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentCategoryInformationForm = _modalManager.getModal().find('form[name=IncidentCategoryInformationsForm]');
            _$incidentCategoryInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$incidentCategoryInformationForm.valid()) {
                return;
            }

            var incidentCategory = _$incidentCategoryInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentCategoriesService.createOrEdit(
				incidentCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentCategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);