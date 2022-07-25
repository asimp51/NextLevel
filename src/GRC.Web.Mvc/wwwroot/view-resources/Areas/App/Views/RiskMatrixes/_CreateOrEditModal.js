(function ($) {
    app.modals.CreateOrEditRiskMatrixModal = function () {

        var _riskMatrixesService = abp.services.app.riskMatrixes;

        var _modalManager;
        var _$riskMatrixInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskMatrixInformationForm = _modalManager.getModal().find('form[name=RiskMatrixInformationsForm]');
            _$riskMatrixInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$riskMatrixInformationForm.valid()) {
                return;
            }

            var riskMatrix = _$riskMatrixInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _riskMatrixesService.createOrEdit(
				riskMatrix
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRiskMatrixModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);