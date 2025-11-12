ï»¿(function () {
    $(function () {
        var _incidentAssaultsService = abp.services.app.incidentAssaults;

        var _$incidentAssaultInformationForm = $('form[name=IncidentAssaultInformationsForm]');
        _$incidentAssaultInformationForm.validate();

		        var _IncidentAssaultuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentAssaults/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentAssaults/_IncidentAssaultUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _IncidentAssaultorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentAssaults/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentAssaults/_IncidentAssaultOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });        var _IncidentAssaultincidentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentAssaults/IncidentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentAssaults/_IncidentAssaultIncidentLookupTableModal.js',
            modalClass: 'IncidentLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenUserLookupTableButton').click(function () {

            var incidentAssault = _$incidentAssaultInformationForm.serializeFormToObject();

            _IncidentAssaultuserLookupTableModal.open({ id: incidentAssault.userId, displayName: incidentAssault.userName }, function (data) {
                _$incidentAssaultInformationForm.find('input[name=userName]').val(data.displayName); 
                _$incidentAssaultInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$incidentAssaultInformationForm.find('input[name=userName]').val(''); 
                _$incidentAssaultInformationForm.find('input[name=userId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var incidentAssault = _$incidentAssaultInformationForm.serializeFormToObject();

            _IncidentAssaultorganizationUnitLookupTableModal.open({ id: incidentAssault.organizationUnitId, displayName: incidentAssault.organizationUnitDisplayName }, function (data) {
                _$incidentAssaultInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$incidentAssaultInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$incidentAssaultInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$incidentAssaultInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		
        $('#OpenIncidentLookupTableButton').click(function () {

            var incidentAssault = _$incidentAssaultInformationForm.serializeFormToObject();

            _IncidentAssaultincidentLookupTableModal.open({ id: incidentAssault.incidentId, displayName: incidentAssault.incidentIncidentName }, function (data) {
                _$incidentAssaultInformationForm.find('input[name=incidentIncidentName]').val(data.displayName); 
                _$incidentAssaultInformationForm.find('input[name=incidentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentIncidentNameButton').click(function () {
                _$incidentAssaultInformationForm.find('input[name=incidentIncidentName]').val(''); 
                _$incidentAssaultInformationForm.find('input[name=incidentId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentAssaultInformationForm.valid()) {
                return;
            }
            if ($('#IncidentAssault_UserId').prop('required') && $('#IncidentAssault_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#IncidentAssault_OrganizationUnitId').prop('required') && $('#IncidentAssault_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#IncidentAssault_IncidentId').prop('required') && $('#IncidentAssault_IncidentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Incident')));
                return;
            }

            var incidentAssault = _$incidentAssaultInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentAssaultsService.createOrEdit(
				incidentAssault
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentAssaultModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentAssaultInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentAssaults";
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