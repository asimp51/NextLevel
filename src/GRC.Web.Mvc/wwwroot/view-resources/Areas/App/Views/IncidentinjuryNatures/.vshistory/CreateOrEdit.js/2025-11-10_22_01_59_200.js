ï»¿(function () {
    $(function () {
        var _incidentinjuryNaturesService = abp.services.app.incidentinjuryNatures;

        var _$incidentinjuryNatureInformationForm = $('form[name=IncidentinjuryNatureInformationsForm]');
        _$incidentinjuryNatureInformationForm.validate();

		        var _IncidentinjuryNatureinjuryNatureLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentinjuryNatures/InjuryNatureLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentinjuryNatures/_IncidentinjuryNatureInjuryNatureLookupTableModal.js',
            modalClass: 'InjuryNatureLookupTableModal'
        });        var _IncidentinjuryNatureincidentInjuryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentinjuryNatures/IncidentInjuryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentinjuryNatures/_IncidentinjuryNatureIncidentInjuryLookupTableModal.js',
            modalClass: 'IncidentInjuryLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenInjuryNatureLookupTableButton').click(function () {

            var incidentinjuryNature = _$incidentinjuryNatureInformationForm.serializeFormToObject();

            _IncidentinjuryNatureinjuryNatureLookupTableModal.open({ id: incidentinjuryNature.injuryNatureId, displayName: incidentinjuryNature.injuryNatureInjuryNatureName }, function (data) {
                _$incidentinjuryNatureInformationForm.find('input[name=injuryNatureInjuryNatureName]').val(data.displayName); 
                _$incidentinjuryNatureInformationForm.find('input[name=injuryNatureId]').val(data.id); 
            });
        });
		
		$('#ClearInjuryNatureInjuryNatureNameButton').click(function () {
                _$incidentinjuryNatureInformationForm.find('input[name=injuryNatureInjuryNatureName]').val(''); 
                _$incidentinjuryNatureInformationForm.find('input[name=injuryNatureId]').val(''); 
        });
		
        $('#OpenIncidentInjuryLookupTableButton').click(function () {

            var incidentinjuryNature = _$incidentinjuryNatureInformationForm.serializeFormToObject();

            _IncidentinjuryNatureincidentInjuryLookupTableModal.open({ id: incidentinjuryNature.incidentInjuryId, displayName: incidentinjuryNature.incidentInjuryEmployeeName }, function (data) {
                _$incidentinjuryNatureInformationForm.find('input[name=incidentInjuryEmployeeName]').val(data.displayName); 
                _$incidentinjuryNatureInformationForm.find('input[name=incidentInjuryId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentInjuryEmployeeNameButton').click(function () {
                _$incidentinjuryNatureInformationForm.find('input[name=incidentInjuryEmployeeName]').val(''); 
                _$incidentinjuryNatureInformationForm.find('input[name=incidentInjuryId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentinjuryNatureInformationForm.valid()) {
                return;
            }
            if ($('#IncidentinjuryNature_InjuryNatureId').prop('required') && $('#IncidentinjuryNature_InjuryNatureId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('InjuryNature')));
                return;
            }
            if ($('#IncidentinjuryNature_IncidentInjuryId').prop('required') && $('#IncidentinjuryNature_IncidentInjuryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentInjury')));
                return;
            }

            var incidentinjuryNature = _$incidentinjuryNatureInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentinjuryNaturesService.createOrEdit(
				incidentinjuryNature
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentinjuryNatureModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentinjuryNatureInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentinjuryNatures";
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