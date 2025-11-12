ï»¿(function ($) {
    app.modals.CreateOrEditManagementSystemTypeModal = function () {

        var _managementSystemTypesService = abp.services.app.managementSystemTypes;

        var _modalManager;
        var _$managementSystemTypeInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$managementSystemTypeInformationForm = _modalManager.getModal().find('form[name=ManagementSystemTypeInformationsForm]');
            _$managementSystemTypeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$managementSystemTypeInformationForm.valid()) {
                return;
            }

            var managementSystemType = _$managementSystemTypeInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _managementSystemTypesService.createOrEdit(
				managementSystemType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditManagementSystemTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);