(function ($) {
    app.modals.CreateOrEditManagementOfChangeModal = function () {

        var _managementOfChangesService = abp.services.app.managementOfChanges;

        var _modalManager;
        var _$managementOfChangeInformationForm = null;

		        var _ManagementOfChangeuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_ManagementOfChangeUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _ManagementOfChangetypeOfChangeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/TypeOfChangeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_ManagementOfChangeTypeOfChangeLookupTableModal.js',
            modalClass: 'TypeOfChangeLookupTableModal'
        });        var _ManagementOfChangeorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_ManagementOfChangeOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$managementOfChangeInformationForm = _modalManager.getModal().find('form[name=ManagementOfChangeInformationsForm]');
            _$managementOfChangeInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangeuserLookupTableModal.open({ id: managementOfChange.assignedToId, displayName: managementOfChange.userName }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=userName]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=assignedToId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$managementOfChangeInformationForm.find('input[name=userName]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=assignedToId]').val(''); 
        });
		
        $('#OpenUser2LookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangeuserLookupTableModal.open({ id: managementOfChange.implementedById, displayName: managementOfChange.userName2 }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=userName2]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=implementedById]').val(data.id); 
            });
        });
		
		$('#ClearUserName2Button').click(function () {
                _$managementOfChangeInformationForm.find('input[name=userName2]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=implementedById]').val(''); 
        });
		
        $('#OpenTypeOfChangeLookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangetypeOfChangeLookupTableModal.open({ id: managementOfChange.typeOfChangeId, displayName: managementOfChange.typeOfChangeTitle }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeTitle]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeId]').val(data.id); 
            });
        });
		
		$('#ClearTypeOfChangeTitleButton').click(function () {
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeTitle]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangeorganizationUnitLookupTableModal.open({ id: managementOfChange.organizationUnitId, displayName: managementOfChange.organizationUnitDisplayName }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$managementOfChangeInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		


        this.save = function () {
            if (!_$managementOfChangeInformationForm.valid()) {
                return;
            }
            if ($('#ManagementOfChange_AssignedToId').prop('required') && $('#ManagementOfChange_AssignedToId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#ManagementOfChange_ImplementedById').prop('required') && $('#ManagementOfChange_ImplementedById').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#ManagementOfChange_TypeOfChangeId').prop('required') && $('#ManagementOfChange_TypeOfChangeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TypeOfChange')));
                return;
            }
            if ($('#ManagementOfChange_OrganizationUnitId').prop('required') && $('#ManagementOfChange_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }

            

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _managementOfChangesService.createOrEdit(
				managementOfChange
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditManagementOfChangeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);