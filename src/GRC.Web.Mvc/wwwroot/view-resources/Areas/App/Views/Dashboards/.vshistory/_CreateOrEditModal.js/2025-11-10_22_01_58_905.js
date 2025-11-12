ï»¿(function ($) {
    app.modals.CreateOrEditDashboardModal = function () {

        var _dashboardsService = abp.services.app.dashboards;

        var _modalManager;
        var _$dashboardInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$dashboardInformationForm = _modalManager.getModal().find('form[name=DashboardInformationsForm]');
            _$dashboardInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$dashboardInformationForm.valid()) {
                return;
            }

            

            var dashboard = _$dashboardInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _dashboardsService.createOrEdit(
				dashboard
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditDashboardModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);