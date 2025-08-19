(function ($) {
    app.modals.CreateOrEditSalesWeeklyPlanModal = function () {

        var _salesWeeklyPlansService = abp.services.app.salesWeeklyPlans;

        var _modalManager;
        var _$salesWeeklyPlanInformationForm = null;

		        var _SalesWeeklyPlanuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesWeeklyPlans/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesWeeklyPlans/_SalesWeeklyPlanUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$salesWeeklyPlanInformationForm = _modalManager.getModal().find('form[name=SalesWeeklyPlanInformationsForm]');
            _$salesWeeklyPlanInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var salesWeeklyPlan = _$salesWeeklyPlanInformationForm.serializeFormToObject();

            _SalesWeeklyPlanuserLookupTableModal.open({ id: salesWeeklyPlan.userId, displayName: salesWeeklyPlan.userName }, function (data) {
                _$salesWeeklyPlanInformationForm.find('input[name=userName]').val(data.displayName); 
                _$salesWeeklyPlanInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$salesWeeklyPlanInformationForm.find('input[name=userName]').val(''); 
                _$salesWeeklyPlanInformationForm.find('input[name=userId]').val(''); 
        });
		


        this.save = function () {
            if (!_$salesWeeklyPlanInformationForm.valid()) {
                return;
            }
            if ($('#SalesWeeklyPlan_UserId').prop('required') && $('#SalesWeeklyPlan_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            

            var salesWeeklyPlan = _$salesWeeklyPlanInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _salesWeeklyPlansService.createOrEdit(
				salesWeeklyPlan
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesWeeklyPlanModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);