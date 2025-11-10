ï»¿(function ($) {
    app.modals.CreateOrEditIncidentUnsafePeopleModal = function () {

        var _incidentUnsafePeoplesService = abp.services.app.incidentUnsafePeoples;

        var _modalManager;
        var _$incidentUnsafePeopleInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentUnsafePeopleInformationForm = _modalManager.getModal().find('form[name=IncidentUnsafePeopleInformationsForm]');
            _$incidentUnsafePeopleInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$incidentUnsafePeopleInformationForm.valid()) {
                return;
            }

            var incidentUnsafePeople = _$incidentUnsafePeopleInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentUnsafePeoplesService.createOrEdit(
				incidentUnsafePeople
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentUnsafePeopleModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);