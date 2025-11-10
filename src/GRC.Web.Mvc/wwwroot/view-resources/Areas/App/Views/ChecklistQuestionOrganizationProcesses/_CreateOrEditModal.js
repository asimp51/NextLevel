(function ($) {
    app.modals.CreateOrEditChecklistQuestionOrganizationProcessModal = function () {

        var _checklistQuestionOrganizationProcessesService = abp.services.app.checklistQuestionOrganizationProcesses;

        var _modalManager;
        var _$checklistQuestionOrganizationProcessInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$checklistQuestionOrganizationProcessInformationForm = _modalManager.getModal().find('form[name=ChecklistQuestionOrganizationProcessInformationsForm]');
            _$checklistQuestionOrganizationProcessInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$checklistQuestionOrganizationProcessInformationForm.valid()) {
                return;
            }

            var checklistQuestionOrganizationProcess = _$checklistQuestionOrganizationProcessInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _checklistQuestionOrganizationProcessesService.createOrEdit(
				checklistQuestionOrganizationProcess
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditChecklistQuestionOrganizationProcessModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);