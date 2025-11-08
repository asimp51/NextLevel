(function ($) {
    app.modals.CreateOrEditBCCriticalityModal = function () {

        var _bcCriticalitiesService = abp.services.app.bCCriticalities;

        var _modalManager;
        var _$bcCriticalityInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcCriticalityInformationForm = _modalManager.getModal().find('form[name=BCCriticalityInformationsForm]');
            _$bcCriticalityInformationForm.validate();

            // Auto-populate priority for new records
            var args = _modalManager.getArgs();
            if (args && args.nextPriority && !args.id) {
                $('#BCCriticality_Priority').val(args.nextPriority);
            }
        };

		  

        this.save = function () {
            if (!_$bcCriticalityInformationForm.valid()) {
                return;
            }

            

            var bcCriticality = _$bcCriticalityInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _bcCriticalitiesService.createOrEdit(
				bcCriticality
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
                 abp.event.trigger('app.createOrEditBCCriticalityModalSaved');
                 abp.event.trigger('app.UpdateROM');


			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);