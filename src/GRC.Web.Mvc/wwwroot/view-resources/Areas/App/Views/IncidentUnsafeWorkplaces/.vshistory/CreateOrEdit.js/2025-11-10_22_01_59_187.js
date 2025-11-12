ï»¿(function () {
    $(function () {
        var _incidentUnsafeWorkplacesService = abp.services.app.incidentUnsafeWorkplaces;

        var _$incidentUnsafeWorkplaceInformationForm = $('form[name=IncidentUnsafeWorkplaceInformationsForm]');
        _$incidentUnsafeWorkplaceInformationForm.validate();

		        var _IncidentUnsafeWorkplaceincidentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafeWorkplaces/IncidentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentUnsafeWorkplaces/_IncidentUnsafeWorkplaceIncidentLookupTableModal.js',
            modalClass: 'IncidentLookupTableModal'
        });        var _IncidentUnsafeWorkplaceincidentUnsafeConditionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafeWorkplaces/IncidentUnsafeConditionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentUnsafeWorkplaces/_IncidentUnsafeWorkplaceIncidentUnsafeConditionLookupTableModal.js',
            modalClass: 'IncidentUnsafeConditionLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenIncidentLookupTableButton').click(function () {

            var incidentUnsafeWorkplace = _$incidentUnsafeWorkplaceInformationForm.serializeFormToObject();

            _IncidentUnsafeWorkplaceincidentLookupTableModal.open({ id: incidentUnsafeWorkplace.incidentId, displayName: incidentUnsafeWorkplace.incidentIncidentName }, function (data) {
                _$incidentUnsafeWorkplaceInformationForm.find('input[name=incidentIncidentName]').val(data.displayName); 
                _$incidentUnsafeWorkplaceInformationForm.find('input[name=incidentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentIncidentNameButton').click(function () {
                _$incidentUnsafeWorkplaceInformationForm.find('input[name=incidentIncidentName]').val(''); 
                _$incidentUnsafeWorkplaceInformationForm.find('input[name=incidentId]').val(''); 
        });
		
        $('#OpenIncidentUnsafeConditionLookupTableButton').click(function () {

            var incidentUnsafeWorkplace = _$incidentUnsafeWorkplaceInformationForm.serializeFormToObject();

            _IncidentUnsafeWorkplaceincidentUnsafeConditionLookupTableModal.open({ id: incidentUnsafeWorkplace.incidentUnsafeConditionId, displayName: incidentUnsafeWorkplace.incidentUnsafeConditionName }, function (data) {
                _$incidentUnsafeWorkplaceInformationForm.find('input[name=incidentUnsafeConditionName]').val(data.displayName); 
                _$incidentUnsafeWorkplaceInformationForm.find('input[name=incidentUnsafeConditionId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentUnsafeConditionNameButton').click(function () {
                _$incidentUnsafeWorkplaceInformationForm.find('input[name=incidentUnsafeConditionName]').val(''); 
                _$incidentUnsafeWorkplaceInformationForm.find('input[name=incidentUnsafeConditionId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentUnsafeWorkplaceInformationForm.valid()) {
                return;
            }
            if ($('#IncidentUnsafeWorkplace_IncidentId').prop('required') && $('#IncidentUnsafeWorkplace_IncidentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Incident')));
                return;
            }
            if ($('#IncidentUnsafeWorkplace_IncidentUnsafeConditionId').prop('required') && $('#IncidentUnsafeWorkplace_IncidentUnsafeConditionId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentUnsafeCondition')));
                return;
            }

            var incidentUnsafeWorkplace = _$incidentUnsafeWorkplaceInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentUnsafeWorkplacesService.createOrEdit(
				incidentUnsafeWorkplace
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentUnsafeWorkplaceModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentUnsafeWorkplaceInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentUnsafeWorkplaces";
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