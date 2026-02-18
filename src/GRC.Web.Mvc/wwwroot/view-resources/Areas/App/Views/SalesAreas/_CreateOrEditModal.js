(function ($) {
    app.modals.CreateOrEditSalesAreaModal = function () {

        var _salesAreasService = abp.services.app.salesAreas;

        var _modalManager;
        var _$salesAreaInformationForm = null;

		
		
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
            modal.find('#SalesArea_CountryId').select2({
                placeholder: app.localize('SelectACountry'),
                allowClear: true,
                width: 'resolve'
            });

            _$salesAreaInformationForm = _modalManager.getModal().find('form[name=SalesAreaInformationsForm]');
            _$salesAreaInformationForm.validate();
            $('#SaveSalesAreaButton').click(function () {
                _this.save();

            });
        };

		  

        this.save = function () {
            if (!_$salesAreaInformationForm.valid()) {
                return;
            }

            

            var salesArea = _$salesAreaInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _salesAreasService.createOrEdit(
				salesArea
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesAreaModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);