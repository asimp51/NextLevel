(function ($) {
    app.modals.CreateOrEditSkillSetModal = function () {

        var _skillSetsService = abp.services.app.skillSets;

        var _modalManager;
        var _$skillSetInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$skillSetInformationForm = _modalManager.getModal().find('form[name=SkillSetInformationsForm]');
            _$skillSetInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$skillSetInformationForm.valid()) {
                return;
            }

            

            var skillSet = _$skillSetInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _skillSetsService.createOrEdit(
				skillSet
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSkillSetModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);