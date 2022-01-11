(function ($) {
    app.modals.CreateOrEditSuggestedChangeModal = function () {

        var _suggestedChangesService = abp.services.app.suggestedChanges;

        var _modalManager;
        var _$suggestedChangeInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$suggestedChangeInformationForm = _modalManager.getModal().find('form[name=SuggestedChangeInformationsForm]');
            _$suggestedChangeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$suggestedChangeInformationForm.valid()) {
                return;
            }

            var suggestedChange = _$suggestedChangeInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _suggestedChangesService.createOrEdit(
				suggestedChange
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSuggestedChangeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);