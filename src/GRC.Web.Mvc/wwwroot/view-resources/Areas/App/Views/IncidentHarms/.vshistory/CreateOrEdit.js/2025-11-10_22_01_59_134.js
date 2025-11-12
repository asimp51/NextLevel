ï»¿(function () {
    $(function () {
        var _incidentHarmsService = abp.services.app.incidentHarms;

        var _$incidentHarmInformationForm = $('form[name=IncidentHarmInformationsForm]');
        _$incidentHarmInformationForm.validate();

		        var _IncidentHarmincidentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentHarms/IncidentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentHarms/_IncidentHarmIncidentLookupTableModal.js',
            modalClass: 'IncidentLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenIncidentLookupTableButton').click(function () {

            var incidentHarm = _$incidentHarmInformationForm.serializeFormToObject();

            _IncidentHarmincidentLookupTableModal.open({ id: incidentHarm.incidentId, displayName: incidentHarm.incidentIncidentName }, function (data) {
                _$incidentHarmInformationForm.find('input[name=incidentIncidentName]').val(data.displayName); 
                _$incidentHarmInformationForm.find('input[name=incidentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentIncidentNameButton').click(function () {
                _$incidentHarmInformationForm.find('input[name=incidentIncidentName]').val(''); 
                _$incidentHarmInformationForm.find('input[name=incidentId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentHarmInformationForm.valid()) {
                return;
            }
            if ($('#IncidentHarm_IncidentId').prop('required') && $('#IncidentHarm_IncidentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Incident')));
                return;
            }

            var incidentHarm = _$incidentHarmInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentHarmsService.createOrEdit(
				incidentHarm
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentHarmModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentHarmInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentHarms";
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