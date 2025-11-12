ï»¿(function () {
    $(function () {
        var _incidentInjuryTreatmentsService = abp.services.app.incidentInjuryTreatments;

        var _$incidentInjuryTreatmentInformationForm = $('form[name=IncidentInjuryTreatmentInformationsForm]');
        _$incidentInjuryTreatmentInformationForm.validate();

		        var _IncidentInjuryTreatmentincidentInjuryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuryTreatments/IncidentInjuryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjuryTreatments/_IncidentInjuryTreatmentIncidentInjuryLookupTableModal.js',
            modalClass: 'IncidentInjuryLookupTableModal'
        });        var _IncidentInjuryTreatmentincidentTreatmentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuryTreatments/IncidentTreatmentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjuryTreatments/_IncidentInjuryTreatmentIncidentTreatmentLookupTableModal.js',
            modalClass: 'IncidentTreatmentLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenIncidentInjuryLookupTableButton').click(function () {

            var incidentInjuryTreatment = _$incidentInjuryTreatmentInformationForm.serializeFormToObject();

            _IncidentInjuryTreatmentincidentInjuryLookupTableModal.open({ id: incidentInjuryTreatment.incidentInjuryId, displayName: incidentInjuryTreatment.incidentInjuryEmployeeName }, function (data) {
                _$incidentInjuryTreatmentInformationForm.find('input[name=incidentInjuryEmployeeName]').val(data.displayName); 
                _$incidentInjuryTreatmentInformationForm.find('input[name=incidentInjuryId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentInjuryEmployeeNameButton').click(function () {
                _$incidentInjuryTreatmentInformationForm.find('input[name=incidentInjuryEmployeeName]').val(''); 
                _$incidentInjuryTreatmentInformationForm.find('input[name=incidentInjuryId]').val(''); 
        });
		
        $('#OpenIncidentTreatmentLookupTableButton').click(function () {

            var incidentInjuryTreatment = _$incidentInjuryTreatmentInformationForm.serializeFormToObject();

            _IncidentInjuryTreatmentincidentTreatmentLookupTableModal.open({ id: incidentInjuryTreatment.incidentTreatmentId, displayName: incidentInjuryTreatment.incidentTreatmentName }, function (data) {
                _$incidentInjuryTreatmentInformationForm.find('input[name=incidentTreatmentName]').val(data.displayName); 
                _$incidentInjuryTreatmentInformationForm.find('input[name=incidentTreatmentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentTreatmentNameButton').click(function () {
                _$incidentInjuryTreatmentInformationForm.find('input[name=incidentTreatmentName]').val(''); 
                _$incidentInjuryTreatmentInformationForm.find('input[name=incidentTreatmentId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentInjuryTreatmentInformationForm.valid()) {
                return;
            }
            if ($('#IncidentInjuryTreatment_IncidentInjuryId').prop('required') && $('#IncidentInjuryTreatment_IncidentInjuryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentInjury')));
                return;
            }
            if ($('#IncidentInjuryTreatment_IncidentTreatmentId').prop('required') && $('#IncidentInjuryTreatment_IncidentTreatmentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentTreatment')));
                return;
            }

            var incidentInjuryTreatment = _$incidentInjuryTreatmentInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentInjuryTreatmentsService.createOrEdit(
				incidentInjuryTreatment
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentInjuryTreatmentModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentInjuryTreatmentInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentInjuryTreatments";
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