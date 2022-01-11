(function ($) {
    app.modals.CreateOrEditBodyPartModal = function () {

        var _bodyPartsService = abp.services.app.bodyParts;

        var _modalManager;
        var _$bodyPartInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bodyPartInformationForm = _modalManager.getModal().find('form[name=BodyPartInformationsForm]');
            _$bodyPartInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$bodyPartInformationForm.valid()) {
                return;
            }

            var bodyPart = _$bodyPartInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _bodyPartsService.createOrEdit(
				bodyPart
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBodyPartModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);