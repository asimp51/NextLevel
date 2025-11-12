ï»¿(function ($) {
    app.modals.CreateOrEditManagementReviewParticipantModal = function () {

        var _managementReviewParticipantsService = abp.services.app.managementReviewParticipants;

        var _modalManager;
        var _$managementReviewParticipantInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$managementReviewParticipantInformationForm = _modalManager.getModal().find('form[name=ManagementReviewParticipantInformationsForm]');
            _$managementReviewParticipantInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$managementReviewParticipantInformationForm.valid()) {
                return;
            }

            var managementReviewParticipant = _$managementReviewParticipantInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _managementReviewParticipantsService.createOrEdit(
				managementReviewParticipant
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditManagementReviewParticipantModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);