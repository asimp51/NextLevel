ï»¿(function ($) {
    app.modals.CreateOrEditNCSourceModal = function () {

        var _ncSourcesService = abp.services.app.nCSources;

        var _modalManager;
        var _$ncSourceInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$ncSourceInformationForm = _modalManager.getModal().find('form[name=NCSourceInformationsForm]');
            _$ncSourceInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$ncSourceInformationForm.valid()) {
                return;
            }

            var ncSource = _$ncSourceInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _ncSourcesService.createOrEdit(
				ncSource
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditNCSourceModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);