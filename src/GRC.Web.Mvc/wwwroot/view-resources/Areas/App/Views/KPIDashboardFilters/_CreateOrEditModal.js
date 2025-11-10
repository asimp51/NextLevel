ï»¿(function ($) {
    app.modals.CreateOrEditKPIDashboardFilterModal = function () {

        var _kpiDashboardFiltersService = abp.services.app.kpiDashboardFilters;

        var _modalManager;
        var _$kpiDashboardFilterInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$kpiDashboardFilterInformationForm = _modalManager.getModal().find('form[name=KPIDashboardFilterInformationsForm]');
            _$kpiDashboardFilterInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$kpiDashboardFilterInformationForm.valid()) {
                return;
            }

            

            var kpiDashboardFilter = _$kpiDashboardFilterInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _kpiDashboardFiltersService.createOrEdit(
				kpiDashboardFilter
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditKPIDashboardFilterModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);