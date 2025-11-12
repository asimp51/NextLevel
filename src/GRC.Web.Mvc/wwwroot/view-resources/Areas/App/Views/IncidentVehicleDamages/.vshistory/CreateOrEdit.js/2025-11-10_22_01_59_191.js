ï»¿(function () {
    $(function () {
        var _incidentVehicleDamagesService = abp.services.app.incidentVehicleDamages;

        var _$incidentVehicleDamageInformationForm = $('form[name=IncidentVehicleDamageInformationsForm]');
        _$incidentVehicleDamageInformationForm.validate();

		        var _IncidentVehicleDamageincidentVehicleLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentVehicleDamages/IncidentVehicleLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentVehicleDamages/_IncidentVehicleDamageIncidentVehicleLookupTableModal.js',
            modalClass: 'IncidentVehicleLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenIncidentVehicleLookupTableButton').click(function () {

            var incidentVehicleDamage = _$incidentVehicleDamageInformationForm.serializeFormToObject();

            _IncidentVehicleDamageincidentVehicleLookupTableModal.open({ id: incidentVehicleDamage.incidentVehicleId, displayName: incidentVehicleDamage.incidentVehicleVehicleModel }, function (data) {
                _$incidentVehicleDamageInformationForm.find('input[name=incidentVehicleVehicleModel]').val(data.displayName); 
                _$incidentVehicleDamageInformationForm.find('input[name=incidentVehicleId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentVehicleVehicleModelButton').click(function () {
                _$incidentVehicleDamageInformationForm.find('input[name=incidentVehicleVehicleModel]').val(''); 
                _$incidentVehicleDamageInformationForm.find('input[name=incidentVehicleId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentVehicleDamageInformationForm.valid()) {
                return;
            }
            if ($('#IncidentVehicleDamage_IncidentVehicleId').prop('required') && $('#IncidentVehicleDamage_IncidentVehicleId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentVehicle')));
                return;
            }

            var incidentVehicleDamage = _$incidentVehicleDamageInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentVehicleDamagesService.createOrEdit(
				incidentVehicleDamage
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentVehicleDamageModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentVehicleDamageInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentVehicleDamages";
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