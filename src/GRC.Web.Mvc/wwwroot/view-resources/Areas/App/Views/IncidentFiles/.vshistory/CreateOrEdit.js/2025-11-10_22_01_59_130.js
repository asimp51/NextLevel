ï»¿(function () {
    $(function () {
        var _incidentFilesService = abp.services.app.incidentFiles;

        var _$incidentFileInformationForm = $('form[name=IncidentFileInformationsForm]');
        _$incidentFileInformationForm.validate();

		        var _IncidentFileincidentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentFiles/IncidentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentFiles/_IncidentFileIncidentLookupTableModal.js',
            modalClass: 'IncidentLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenIncidentLookupTableButton').click(function () {

            var incidentFile = _$incidentFileInformationForm.serializeFormToObject();

            _IncidentFileincidentLookupTableModal.open({ id: incidentFile.incidentId, displayName: incidentFile.incidentIncidentName }, function (data) {
                _$incidentFileInformationForm.find('input[name=incidentIncidentName]').val(data.displayName); 
                _$incidentFileInformationForm.find('input[name=incidentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentIncidentNameButton').click(function () {
                _$incidentFileInformationForm.find('input[name=incidentIncidentName]').val(''); 
                _$incidentFileInformationForm.find('input[name=incidentId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentFileInformationForm.valid()) {
                return;
            }
            if ($('#IncidentFile_IncidentId').prop('required') && $('#IncidentFile_IncidentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Incident')));
                return;
            }

            var incidentFile = _$incidentFileInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentFilesService.createOrEdit(
				incidentFile
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentFileModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentFileInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentFiles";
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