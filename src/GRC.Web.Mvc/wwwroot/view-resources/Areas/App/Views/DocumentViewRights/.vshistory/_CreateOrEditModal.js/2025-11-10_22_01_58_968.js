ï»¿(function ($) {
    app.modals.CreateOrEditDocumentViewRightModal = function () {

        var _documentViewRightsService = abp.services.app.documentViewRights;

        var _modalManager;
        var _$documentViewRightInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$documentViewRightInformationForm = _modalManager.getModal().find('form[name=DocumentViewRightInformationsForm]');
            _$documentViewRightInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$documentViewRightInformationForm.valid()) {
                return;
            }

            var documentViewRight = _$documentViewRightInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _documentViewRightsService.createOrEdit(
				documentViewRight
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditDocumentViewRightModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);