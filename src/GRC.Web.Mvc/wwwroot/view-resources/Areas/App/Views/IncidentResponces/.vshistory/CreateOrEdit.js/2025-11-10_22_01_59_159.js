ï»¿(function () {
    $(function () {
        var _incidentResponcesService = abp.services.app.incidentResponces;

        var _$incidentResponceInformationForm = $('form[name=IncidentResponceInformationsForm]');
        _$incidentResponceInformationForm.validate();

		        var _IncidentResponceuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentResponces/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentResponces/_IncidentResponceUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenUserLookupTableButton').click(function () {

            var incidentResponce = _$incidentResponceInformationForm.serializeFormToObject();

            _IncidentResponceuserLookupTableModal.open({ id: incidentResponce.assignedToId, displayName: incidentResponce.userName }, function (data) {
                _$incidentResponceInformationForm.find('input[name=userName]').val(data.displayName); 
                _$incidentResponceInformationForm.find('input[name=assignedToId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$incidentResponceInformationForm.find('input[name=userName]').val(''); 
                _$incidentResponceInformationForm.find('input[name=assignedToId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentResponceInformationForm.valid()) {
                return;
            }
            if ($('#IncidentResponce_AssignedToId').prop('required') && $('#IncidentResponce_AssignedToId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var incidentResponce = _$incidentResponceInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentResponcesService.createOrEdit(
				incidentResponce
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentResponceModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentResponceInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentResponces";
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