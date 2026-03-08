(function ($) {
    app.modals.CreateOrEditSalesTeamMemberModal = function () {

        var _salesTeamMembersService = abp.services.app.salesTeamMembers;

        var _modalManager;
        var _$salesTeamMemberInformationForm = null;

		        var _SalesTeamMemberuserLookupTableModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesTeamMembers/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesTeamMembers/_SalesTeamMemberUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _SalesTeamMembersalesTeamLookupTableModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesTeamMembers/SalesTeamLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesTeamMembers/_SalesTeamMemberSalesTeamLookupTableModal.js',
            modalClass: 'SalesTeamLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').each(function () {
                flatpickr(this, {
                    dateFormat: 'Y-m-d',
                    locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
                });
            });

            _$salesTeamMemberInformationForm = _modalManager.getModal().find('form[name=SalesTeamMemberInformationsForm]');
            _$salesTeamMemberInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var salesTeamMember = _$salesTeamMemberInformationForm.serializeFormToObject();

            _SalesTeamMemberuserLookupTableModal.open({ id: salesTeamMember.userId, displayName: salesTeamMember.userName }, function (data) {
                _$salesTeamMemberInformationForm.find('input[name=userName]').val(data.displayName); 
                _$salesTeamMemberInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$salesTeamMemberInformationForm.find('input[name=userName]').val(''); 
                _$salesTeamMemberInformationForm.find('input[name=userId]').val(''); 
        });
		
        $('#OpenSalesTeamLookupTableButton').click(function () {

            var salesTeamMember = _$salesTeamMemberInformationForm.serializeFormToObject();

            _SalesTeamMembersalesTeamLookupTableModal.open({ id: salesTeamMember.salesTeamId, displayName: salesTeamMember.salesTeamName }, function (data) {
                _$salesTeamMemberInformationForm.find('input[name=salesTeamName]').val(data.displayName); 
                _$salesTeamMemberInformationForm.find('input[name=salesTeamId]').val(data.id); 
            });
        });
		
		$('#ClearSalesTeamNameButton').click(function () {
                _$salesTeamMemberInformationForm.find('input[name=salesTeamName]').val(''); 
                _$salesTeamMemberInformationForm.find('input[name=salesTeamId]').val(''); 
        });
		


        this.save = function () {
            if (!_$salesTeamMemberInformationForm.valid()) {
                return;
            }
            if ($('#SalesTeamMember_UserId').prop('required') && $('#SalesTeamMember_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#SalesTeamMember_SalesTeamId').prop('required') && $('#SalesTeamMember_SalesTeamId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesTeam')));
                return;
            }

            

            var salesTeamMember = _$salesTeamMemberInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _salesTeamMembersService.createOrEdit(
				salesTeamMember
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesTeamMemberModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);