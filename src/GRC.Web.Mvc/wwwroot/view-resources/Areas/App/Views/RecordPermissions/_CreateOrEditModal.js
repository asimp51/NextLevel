(function ($) {
    app.modals.CreateOrEditRecordPermissionModal = function () {

        var _recordPermissionsService = abp.services.app.recordPermissions;

        var _modalManager;
        var _$recordPermissionInformationForm = null;

		        var _RecordPermissionuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RecordPermissions/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RecordPermissions/_RecordPermissionUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$recordPermissionInformationForm = _modalManager.getModal().find('form[name=RecordPermissionInformationsForm]');
            _$recordPermissionInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var recordPermission = _$recordPermissionInformationForm.serializeFormToObject();

            _RecordPermissionuserLookupTableModal.open({ id: recordPermission.userId, displayName: recordPermission.userName }, function (data) {
                _$recordPermissionInformationForm.find('input[name=userName]').val(data.displayName); 
                _$recordPermissionInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$recordPermissionInformationForm.find('input[name=userName]').val(''); 
                _$recordPermissionInformationForm.find('input[name=userId]').val(''); 
        });
		


        this.save = function () {
            if (!_$recordPermissionInformationForm.valid()) {
                return;
            }
            if ($('#RecordPermission_UserId').prop('required') && $('#RecordPermission_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            

            var recordPermission = _$recordPermissionInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _recordPermissionsService.createOrEdit(
				recordPermission
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRecordPermissionModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);