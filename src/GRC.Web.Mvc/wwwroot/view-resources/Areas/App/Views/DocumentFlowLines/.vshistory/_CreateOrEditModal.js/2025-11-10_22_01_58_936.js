ï»¿(function ($) {
    app.modals.CreateOrEditDocumentFlowLineModal = function () {

        var _documentFlowLinesService = abp.services.app.documentFlowLines;

        var _modalManager;
        var _$documentFlowLineInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$documentFlowLineInformationForm = _modalManager.getModal().find('form[name=DocumentFlowLineInformationsForm]');
            _$documentFlowLineInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$documentFlowLineInformationForm.valid()) {
                return;
            }

            var documentFlowLine = _$documentFlowLineInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _documentFlowLinesService.createOrEdit(
				documentFlowLine
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditDocumentFlowLineModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);