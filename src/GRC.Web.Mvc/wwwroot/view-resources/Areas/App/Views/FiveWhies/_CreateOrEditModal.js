(function ($) {
    app.modals.CreateOrEditFiveWhyModal = function () {

        var _fiveWhiesService = abp.services.app.fiveWhies;

        var _modalManager;
        var _$fiveWhyInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$fiveWhyInformationForm = _modalManager.getModal().find('form[name=FiveWhyInformationsForm]');
            _$fiveWhyInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$fiveWhyInformationForm.valid()) {
                return;
            }

            var fiveWhy = _$fiveWhyInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _fiveWhiesService.createOrEdit(
				fiveWhy
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditFiveWhyModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);