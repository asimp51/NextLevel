ï»¿(function ($) {
    app.modals.CreateOrEditObjectiveLevelModal = function () {

        var _objectiveLevelsService = abp.services.app.objectiveLevels;

        var _modalManager;
        var _$objectiveLevelInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$objectiveLevelInformationForm = _modalManager.getModal().find('form[name=ObjectiveLevelInformationsForm]');
            _$objectiveLevelInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$objectiveLevelInformationForm.valid()) {
                return;
            }

            var objectiveLevel = _$objectiveLevelInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _objectiveLevelsService.createOrEdit(
				objectiveLevel
             ).done(function () {
                 debugger;
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
                 abp.event.trigger('app.createOrEditObjectiveLevelModalSaved');
                 abp.event.trigger('app.createOrEditObjectiveLevelModalSaved1');
                 abp.event.trigger('app.createOrEditObjectiveLevelModalSaved2');

			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);