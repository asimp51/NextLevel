(function ($) {
    app.modals.CreateOrEditSalesServiceModal = function () {

        var _salesServicesService = abp.services.app.salesServices;

        var _modalManager;
        var _$salesServiceInformationForm = null;

		
        var _this = this;
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').each(function () {
                flatpickr(this, {
                    dateFormat: 'Y-m-d',
                    locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
                });
            });

            _$salesServiceInformationForm = _modalManager.getModal().find('form[name=SalesServiceInformationsForm]');
            _$salesServiceInformationForm.validate();
            $('#SaveSalesServicesButton').click(function () {
                _this.save();

            });
        };

		  

        this.save = function () {
            if (!_$salesServiceInformationForm.valid()) {
                return;
            }

            

            var salesService = _$salesServiceInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _salesServicesService.createOrEdit(
				salesService
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesServiceModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);