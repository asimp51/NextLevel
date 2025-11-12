ï»¿(function ($) {
    app.modals.CreateOrEditProjectTypeModal = function () {

        var _projectTypesService = abp.services.app.projectTypes;

        var _modalManager;
        var _$projectTypeInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$projectTypeInformationForm = _modalManager.getModal().find('form[name=ProjectTypeInformationsForm]');
            _$projectTypeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$projectTypeInformationForm.valid()) {
                return;
            }

            var projectType = _$projectTypeInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _projectTypesService.createOrEdit(
				projectType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditProjectTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);