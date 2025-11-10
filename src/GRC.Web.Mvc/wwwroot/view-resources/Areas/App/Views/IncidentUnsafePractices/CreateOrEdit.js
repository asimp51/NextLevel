ï»¿(function () {
    $(function () {
        var _incidentUnsafePracticesService = abp.services.app.incidentUnsafePractices;

        var _$incidentUnsafePracticeInformationForm = $('form[name=IncidentUnsafePracticeInformationsForm]');
        _$incidentUnsafePracticeInformationForm.validate();

		        var _IncidentUnsafePracticeincidentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafePractices/IncidentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentUnsafePractices/_IncidentUnsafePracticeIncidentLookupTableModal.js',
            modalClass: 'IncidentLookupTableModal'
        });        var _IncidentUnsafePracticeincidentUnsafePeopleLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafePractices/IncidentUnsafePeopleLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentUnsafePractices/_IncidentUnsafePracticeIncidentUnsafePeopleLookupTableModal.js',
            modalClass: 'IncidentUnsafePeopleLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenIncidentLookupTableButton').click(function () {

            var incidentUnsafePractice = _$incidentUnsafePracticeInformationForm.serializeFormToObject();

            _IncidentUnsafePracticeincidentLookupTableModal.open({ id: incidentUnsafePractice.incidentId, displayName: incidentUnsafePractice.incidentIncidentName }, function (data) {
                _$incidentUnsafePracticeInformationForm.find('input[name=incidentIncidentName]').val(data.displayName); 
                _$incidentUnsafePracticeInformationForm.find('input[name=incidentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentIncidentNameButton').click(function () {
                _$incidentUnsafePracticeInformationForm.find('input[name=incidentIncidentName]').val(''); 
                _$incidentUnsafePracticeInformationForm.find('input[name=incidentId]').val(''); 
        });
		
        $('#OpenIncidentUnsafePeopleLookupTableButton').click(function () {

            var incidentUnsafePractice = _$incidentUnsafePracticeInformationForm.serializeFormToObject();

            _IncidentUnsafePracticeincidentUnsafePeopleLookupTableModal.open({ id: incidentUnsafePractice.incidentUnsafePeopleId, displayName: incidentUnsafePractice.incidentUnsafePeopleName }, function (data) {
                _$incidentUnsafePracticeInformationForm.find('input[name=incidentUnsafePeopleName]').val(data.displayName); 
                _$incidentUnsafePracticeInformationForm.find('input[name=incidentUnsafePeopleId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentUnsafePeopleNameButton').click(function () {
                _$incidentUnsafePracticeInformationForm.find('input[name=incidentUnsafePeopleName]').val(''); 
                _$incidentUnsafePracticeInformationForm.find('input[name=incidentUnsafePeopleId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentUnsafePracticeInformationForm.valid()) {
                return;
            }
            if ($('#IncidentUnsafePractice_IncidentId').prop('required') && $('#IncidentUnsafePractice_IncidentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Incident')));
                return;
            }
            if ($('#IncidentUnsafePractice_IncidentUnsafePeopleId').prop('required') && $('#IncidentUnsafePractice_IncidentUnsafePeopleId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentUnsafePeople')));
                return;
            }

            var incidentUnsafePractice = _$incidentUnsafePracticeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentUnsafePracticesService.createOrEdit(
				incidentUnsafePractice
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentUnsafePracticeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentUnsafePracticeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentUnsafePractices";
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