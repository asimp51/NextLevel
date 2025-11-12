ï»¿(function ($) {
    app.modals.CreateOrEditDocumentTypeModal = function () {

        var _documentTypesService = abp.services.app.documentTypes;

        var _modalManager;
        var _$documentTypeInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$documentTypeInformationForm = _modalManager.getModal().find('form[name=DocumentTypeInformationsForm]');
            _$documentTypeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$documentTypeInformationForm.valid()) {
                return;
            }
            
            debugger;
            var documentType = _$documentTypeInformationForm.serializeFormToObject();
			 _modalManager.setBusy(true);
            _documentTypesService.createOrEdit(
                documentType
            ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
                abp.event.trigger('app.createOrEditDocumentTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);