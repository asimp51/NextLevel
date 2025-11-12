ï»¿(function ($) {
    app.modals.CreateOrEditLTMeetingTypeModal = function () {

        var _ltMeetingTypesService = abp.services.app.lTMeetingTypes;

        var _modalManager;
        var _$ltMeetingTypeInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$ltMeetingTypeInformationForm = _modalManager.getModal().find('form[name=LTMeetingTypeInformationsForm]');
            _$ltMeetingTypeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$ltMeetingTypeInformationForm.valid()) {
                return;
            }

            var ltMeetingType = _$ltMeetingTypeInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _ltMeetingTypesService.createOrEdit(
				ltMeetingType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditLTMeetingTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);