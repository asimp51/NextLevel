(function ($) {
    app.modals.CreateOrEditSalesTargetModal = function () {

        var _salesTargetsService = abp.services.app.salesTargets;

        var _modalManager;
        var _$salesTargetInformationForm = null;

		        var _SalesTargetuserLookupTableModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesTargets/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesTargets/_SalesTargetUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _SalesTargetsalesTeamLookupTableModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesTargets/SalesTeamLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesTargets/_SalesTargetSalesTeamLookupTableModal.js',
            modalClass: 'SalesTeamLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$salesTargetInformationForm = _modalManager.getModal().find('form[name=SalesTargetInformationsForm]');
            _$salesTargetInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var salesTarget = _$salesTargetInformationForm.serializeFormToObject();

            _SalesTargetuserLookupTableModal.open({ id: salesTarget.userId, displayName: salesTarget.userName }, function (data) {
                _$salesTargetInformationForm.find('input[name=userName]').val(data.displayName); 
                _$salesTargetInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$salesTargetInformationForm.find('input[name=userName]').val(''); 
                _$salesTargetInformationForm.find('input[name=userId]').val(''); 
        });
		
        $('#OpenSalesTeamLookupTableButton').click(function () {

            var salesTarget = _$salesTargetInformationForm.serializeFormToObject();

            _SalesTargetsalesTeamLookupTableModal.open({ id: salesTarget.salesTeamId, displayName: salesTarget.salesTeamName }, function (data) {
                _$salesTargetInformationForm.find('input[name=salesTeamName]').val(data.displayName); 
                _$salesTargetInformationForm.find('input[name=salesTeamId]').val(data.id); 
            });
        });
		
		$('#ClearSalesTeamNameButton').click(function () {
                _$salesTargetInformationForm.find('input[name=salesTeamName]').val(''); 
                _$salesTargetInformationForm.find('input[name=salesTeamId]').val(''); 
        });
		


        this.save = function () {
            if (!_$salesTargetInformationForm.valid()) {
                return;
            }
            if ($('#SalesTarget_UserId').prop('required') && $('#SalesTarget_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#SalesTarget_SalesTeamId').prop('required') && $('#SalesTarget_SalesTeamId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesTeam')));
                return;
            }

            

            var salesTarget = _$salesTargetInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _salesTargetsService.createOrEdit(
				salesTarget
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesTargetModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);