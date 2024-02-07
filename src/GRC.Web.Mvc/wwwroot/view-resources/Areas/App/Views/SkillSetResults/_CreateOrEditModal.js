(function ($) {
    app.modals.CreateOrEditSkillSetResultModal = function () {

        var _skillSetResultsService = abp.services.app.skillSetResults;

        var _modalManager;
        var _$skillSetResultInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$skillSetResultInformationForm = _modalManager.getModal().find('form[name=SkillSetResultInformationsForm]');
            _$skillSetResultInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$skillSetResultInformationForm.valid()) {
                return;
            }

            

            var skillSetResult = _$skillSetResultInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _skillSetResultsService.createOrEdit(
				skillSetResult
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSkillSetResultModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);