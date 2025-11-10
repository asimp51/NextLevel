ï»¿(function ($) {
    app.modals.CreateOrEditRecordGroupTypeModal = function () {

        var _recordGroupTypesService = abp.services.app.recordGroupTypes;

        var _modalManager;
        var _$recordGroupTypeInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$recordGroupTypeInformationForm = _modalManager.getModal().find('form[name=RecordGroupTypeInformationsForm]');
            _$recordGroupTypeInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$recordGroupTypeInformationForm.valid()) {
                return;
            }

            

            var recordGroupType = _$recordGroupTypeInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _recordGroupTypesService.createOrEdit(
				recordGroupType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRecordGroupTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);