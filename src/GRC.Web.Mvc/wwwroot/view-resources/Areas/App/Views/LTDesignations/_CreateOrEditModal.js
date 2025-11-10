ï»¿(function ($) {
    app.modals.CreateOrEditLTDesignationModal = function () {

        var _ltDesignationsService = abp.services.app.lTDesignations;

        var _modalManager;
        var _$ltDesignationInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$ltDesignationInformationForm = _modalManager.getModal().find('form[name=LTDesignationInformationsForm]');
            _$ltDesignationInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$ltDesignationInformationForm.valid()) {
                return;
            }

            var ltDesignation = _$ltDesignationInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _ltDesignationsService.createOrEdit(
				ltDesignation
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditLTDesignationModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);