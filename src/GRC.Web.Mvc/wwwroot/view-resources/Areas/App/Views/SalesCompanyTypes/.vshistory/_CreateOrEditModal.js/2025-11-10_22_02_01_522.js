ï»¿(function ($) {
    app.modals.CreateOrEditSalesCompanyTypeModal = function () {

        var _salesCompanyTypesService = abp.services.app.salesCompanyTypes;

        var _modalManager;
        var _$salesCompanyTypeInformationForm = null;

		
		
        var _this = this;

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$salesCompanyTypeInformationForm = _modalManager.getModal().find('form[name=SalesCompanyTypeInformationsForm]');
            _$salesCompanyTypeInformationForm.validate();
            $('#SaveSalesCompanyTypeButton').click(function () {
                _this.save();
            });
        };

		  

        this.save = function () {
            if (!_$salesCompanyTypeInformationForm.valid()) {
                return;
            }

            

            var salesCompanyType = _$salesCompanyTypeInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _salesCompanyTypesService.createOrEdit(
				salesCompanyType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesCompanyTypeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);