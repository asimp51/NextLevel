ï»¿(function () {
    $(function () {
        var _managementOfChangesService = abp.services.app.managementOfChanges;

        var _$managementOfChangeInformationForm = $('form[name=ManagementOfChangeInformationsForm]');
        _$managementOfChangeInformationForm.validate();

		        var _ManagementOfChangeorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_ManagementOfChangeOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });        var _ManagementOfChangeuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_ManagementOfChangeUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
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
		


        function save(successCallback) {
            if (!_$managementOfChangeInformationForm.valid()) {
                return;
            }
            if ($('#ManagementOfChange_OrganizationUnitId').prop('required') && $('#ManagementOfChange_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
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

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _managementOfChangesService.createOrEdit(
				managementOfChange
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditManagementOfChangeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$managementOfChangeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ManagementOfChanges";
            });
        });
        
        $('#saveAndNewBtn').click(function(){
            save(function(){
                if (!$('input[name=id]').val()) {//if it is create page
                   clearForm();
                }
            });
        });
    });
})();