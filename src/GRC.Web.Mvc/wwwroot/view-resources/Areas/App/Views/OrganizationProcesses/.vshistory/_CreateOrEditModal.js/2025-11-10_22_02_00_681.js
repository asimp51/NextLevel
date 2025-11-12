ï»¿(function ($) {
    app.modals.CreateOrEditOrganizationProcessModal = function () {

        var _organizationProcessesService = abp.services.app.organizationProcesses;

        var _modalManager;
        var _$organizationProcessInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$organizationProcessInformationForm = _modalManager.getModal().find('form[name=OrganizationProcessInformationsForm]');
            _$organizationProcessInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$organizationProcessInformationForm.valid()) {
                return;
            }

            var organizationProcess = _$organizationProcessInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _organizationProcessesService.createOrEdit(
				organizationProcess
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditOrganizationProcessModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);