(function ($) {
    app.modals.CreateOrEditSalesTeamModal = function () {

        var _salesTeamsService = abp.services.app.salesTeams;

        var _modalManager;
        var _$salesTeamInformationForm = null;

		        var _SalesTeamuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesTeams/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesTeams/_SalesTeamUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$salesTeamInformationForm = _modalManager.getModal().find('form[name=SalesTeamInformationsForm]');
            _$salesTeamInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var salesTeam = _$salesTeamInformationForm.serializeFormToObject();

            _SalesTeamuserLookupTableModal.open({ id: salesTeam.managerId, displayName: salesTeam.userName }, function (data) {
                _$salesTeamInformationForm.find('input[name=userName]').val(data.displayName); 
                _$salesTeamInformationForm.find('input[name=managerId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$salesTeamInformationForm.find('input[name=userName]').val(''); 
                _$salesTeamInformationForm.find('input[name=managerId]').val(''); 
        });
		


        this.save = function () {
            if (!_$salesTeamInformationForm.valid()) {
                return;
            }
            if ($('#SalesTeam_ManagerId').prop('required') && $('#SalesTeam_ManagerId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            

            var salesTeam = _$salesTeamInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _salesTeamsService.createOrEdit(
				salesTeam
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesTeamModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);