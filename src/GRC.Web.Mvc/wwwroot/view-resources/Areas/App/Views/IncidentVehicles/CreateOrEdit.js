ï»¿(function () {
    $(function () {
        var _incidentVehiclesService = abp.services.app.incidentVehicles;

        var _$incidentVehicleInformationForm = $('form[name=IncidentVehicleInformationsForm]');
        _$incidentVehicleInformationForm.validate();

		        var _IncidentVehicleincidentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentVehicles/IncidentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentVehicles/_IncidentVehicleIncidentLookupTableModal.js',
            modalClass: 'IncidentLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenIncidentLookupTableButton').click(function () {

            var incidentVehicle = _$incidentVehicleInformationForm.serializeFormToObject();

            _IncidentVehicleincidentLookupTableModal.open({ id: incidentVehicle.incidentId, displayName: incidentVehicle.incidentIncidentName }, function (data) {
                _$incidentVehicleInformationForm.find('input[name=incidentIncidentName]').val(data.displayName); 
                _$incidentVehicleInformationForm.find('input[name=incidentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentIncidentNameButton').click(function () {
                _$incidentVehicleInformationForm.find('input[name=incidentIncidentName]').val(''); 
                _$incidentVehicleInformationForm.find('input[name=incidentId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentVehicleInformationForm.valid()) {
                return;
            }
            if ($('#IncidentVehicle_IncidentId').prop('required') && $('#IncidentVehicle_IncidentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Incident')));
                return;
            }

            var incidentVehicle = _$incidentVehicleInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentVehiclesService.createOrEdit(
				incidentVehicle
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentVehicleModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentVehicleInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentVehicles";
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