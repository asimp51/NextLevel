(function ($) {
    app.modals.CreateOrEditInterestedPartyModal = function () {

        var _interestedPartiesService = abp.services.app.interestedParties;

        var _modalManager;
        var _$interestedPartyInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$interestedPartyInformationForm = _modalManager.getModal().find('form[name=InterestedPartyInformationsForm]');
            _$interestedPartyInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$interestedPartyInformationForm.valid()) {
                return;
            }

            var interestedParty = _$interestedPartyInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _interestedPartiesService.createOrEdit(
				interestedParty
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInterestedPartyModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);