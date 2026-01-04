(function ($) {
    app.modals.CreateOrEditBCMSTermModal = function () {

        var _bcmsTermsService = abp.services.app.bCMSTerms;

        var _modalManager;
        var _$bcmsTermInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcmsTermInformationForm = _modalManager.getModal().find('form[name=BCMSTermInformationsForm]');
            _$bcmsTermInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$bcmsTermInformationForm.valid()) {
                return;
            }

            

            var bcmsTerm = _$bcmsTermInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _bcmsTermsService.createOrEdit(
				bcmsTerm
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCMSTermModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);