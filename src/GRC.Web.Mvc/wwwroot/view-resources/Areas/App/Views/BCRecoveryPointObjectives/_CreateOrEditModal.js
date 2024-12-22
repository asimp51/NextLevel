(function ($) {
    app.modals.CreateOrEditBCRecoveryPointObjectiveModal = function () {

        var _bcRecoveryPointObjectivesService = abp.services.app.bcRecoveryPointObjectives;

        var _modalManager;
        var _$bcRecoveryPointObjectiveInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcRecoveryPointObjectiveInformationForm = _modalManager.getModal().find('form[name=BCRecoveryPointObjectiveInformationsForm]');
            _$bcRecoveryPointObjectiveInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$bcRecoveryPointObjectiveInformationForm.valid()) {
                return;
            }

            

            var bcRecoveryPointObjective = _$bcRecoveryPointObjectiveInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _bcRecoveryPointObjectivesService.createOrEdit(
				bcRecoveryPointObjective
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCRecoveryPointObjectiveModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);