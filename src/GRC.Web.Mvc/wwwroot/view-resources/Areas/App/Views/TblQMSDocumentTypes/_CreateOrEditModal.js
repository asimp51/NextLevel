ï»¿(function ($) {
    app.modals.CreateOrEditTblQMSDocumentTypeModal = function () {

        var _tblQMSDocumentTypesService = abp.services.app.tblQMSDocumentTypes;

        var _modalManager;
        var _$tblQMSDocumentTypeInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$tblQMSDocumentTypeInformationForm = _modalManager.getModal().find('form[name=TblQMSDocumentTypeInformationsForm]');
            _$tblQMSDocumentTypeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$tblQMSDocumentTypeInformationForm.valid()) {
                return;
            }

            var tblQMSDocumentType = _$tblQMSDocumentTypeInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _tblQMSDocumentTypesService.createOrEdit(
				tblQMSDocumentType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTblQMSDocumentTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);