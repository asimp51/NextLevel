ï»¿(function ($) {
    app.modals.CreateOrEditTblQMSIssueTypesModal = function () {

        var _issueTypesService = abp.services.app.issueTypes;

        var _modalManager;
        var _$issueTypeInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$issueTypeInformationForm = _modalManager.getModal().find('form[name=IssueTypeInformationsForm]');
            _$issueTypeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$issueTypeInformationForm.valid()) {
                return;
            }

            var issueType = _$issueTypeInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
            _issueTypesService.createOrEdit(
                 issueType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
                 abp.event.trigger('app.createOrEditIssueTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);