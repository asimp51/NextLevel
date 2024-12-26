(function ($) {
    app.modals.CreateOrEditBCMatrixModal = function () {

        var _bcMatrixesService = abp.services.app.bcMatrixes;

        var _modalManager;
        var _$bcMatrixInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcMatrixInformationForm = _modalManager.getModal().find('form[name=BCMatrixInformationsForm]');
            _$bcMatrixInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$bcMatrixInformationForm.valid()) {
                return;
            }

            

            var bcMatrix = _$bcMatrixInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _bcMatrixesService.createOrEdit(
				bcMatrix
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCMatrixModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);