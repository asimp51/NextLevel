ï»¿(function ($) {
    app.modals.CreateOrEditTblTeamMemberModal = function () {

        var _tblTeamMembersService = abp.services.app.tblTeamMembers;

        var _modalManager;
        var _$tblTeamMemberInformationForm = null;

		        var _TblTeamMembertblTeamLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblTeamMembers/TblTeamLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeamMembers/_TblTeamMemberTblTeamLookupTableModal.js',
            modalClass: 'TblTeamLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$tblTeamMemberInformationForm = _modalManager.getModal().find('form[name=TblTeamMemberInformationsForm]');
            _$tblTeamMemberInformationForm.validate();
        };

		          $('#OpenTblTeamLookupTableButton').click(function () {

            var tblTeamMember = _$tblTeamMemberInformationForm.serializeFormToObject();

            _TblTeamMembertblTeamLookupTableModal.open({ id: tblTeamMember.tblTeamId, displayName: tblTeamMember.tblTeamTeamName }, function (data) {
                _$tblTeamMemberInformationForm.find('input[name=tblTeamTeamName]').val(data.displayName); 
                _$tblTeamMemberInformationForm.find('input[name=tblTeamId]').val(data.id); 
            });
        });
		
		$('#ClearTblTeamTeamNameButton').click(function () {
                _$tblTeamMemberInformationForm.find('input[name=tblTeamTeamName]').val(''); 
                _$tblTeamMemberInformationForm.find('input[name=tblTeamId]').val(''); 
        });
		


        this.save = function () {
            if (!_$tblTeamMemberInformationForm.valid()) {
                return;
            }
            if ($('#TblTeamMember_TblTeamId').prop('required') && $('#TblTeamMember_TblTeamId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblTeam')));
                return;
            }

            var tblTeamMember = _$tblTeamMemberInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _tblTeamMembersService.createOrEdit(
				tblTeamMember
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTblTeamMemberModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);