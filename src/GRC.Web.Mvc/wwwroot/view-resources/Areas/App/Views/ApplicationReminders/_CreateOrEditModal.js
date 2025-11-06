(function ($) {
    app.modals.CreateOrEditApplicationReminderModal = function () {

        var _applicationRemindersService = abp.services.app.applicationReminders;

        var _modalManager;
        var _$applicationReminderInformationForm = null;

		        var _ApplicationRemindertblTeamLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ApplicationReminders/TblTeamLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ApplicationReminders/_ApplicationReminderTblTeamLookupTableModal.js',
            modalClass: 'TblTeamLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$applicationReminderInformationForm = _modalManager.getModal().find('form[name=ApplicationReminderInformationsForm]');
            _$applicationReminderInformationForm.validate();
        };

		          $('#OpenTblTeamLookupTableButton').click(function () {

            var applicationReminder = _$applicationReminderInformationForm.serializeFormToObject();

            _ApplicationRemindertblTeamLookupTableModal.open({ id: applicationReminder.tblTeamId, displayName: applicationReminder.tblTeamTeamName }, function (data) {
                _$applicationReminderInformationForm.find('input[name=tblTeamTeamName]').val(data.displayName); 
                _$applicationReminderInformationForm.find('input[name=tblTeamId]').val(data.id); 
            });
        });
		
		$('#ClearTblTeamTeamNameButton').click(function () {
                _$applicationReminderInformationForm.find('input[name=tblTeamTeamName]').val(''); 
                _$applicationReminderInformationForm.find('input[name=tblTeamId]').val(''); 
        });
		


        this.save = function () {
            if (!_$applicationReminderInformationForm.valid()) {
                return;
            }
            if ($('#ApplicationReminder_TblTeamId').prop('required') && $('#ApplicationReminder_TblTeamId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblTeam')));
                return;
            }

            var applicationReminder = _$applicationReminderInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _applicationRemindersService.createOrEdit(
				applicationReminder
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditApplicationReminderModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);