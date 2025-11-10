ï»¿(function () {
    $(function () {
        var _incidentInjusryBodyPartsService = abp.services.app.incidentInjusryBodyParts;

        var _$incidentInjusryBodyPartInformationForm = $('form[name=IncidentInjusryBodyPartInformationsForm]');
        _$incidentInjusryBodyPartInformationForm.validate();

		        var _IncidentInjusryBodyPartincidentInjuryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjusryBodyParts/IncidentInjuryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjusryBodyParts/_IncidentInjusryBodyPartIncidentInjuryLookupTableModal.js',
            modalClass: 'IncidentInjuryLookupTableModal'
        });        var _IncidentInjusryBodyPartbodyPartLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjusryBodyParts/BodyPartLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjusryBodyParts/_IncidentInjusryBodyPartBodyPartLookupTableModal.js',
            modalClass: 'BodyPartLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenIncidentInjuryLookupTableButton').click(function () {

            var incidentInjusryBodyPart = _$incidentInjusryBodyPartInformationForm.serializeFormToObject();

            _IncidentInjusryBodyPartincidentInjuryLookupTableModal.open({ id: incidentInjusryBodyPart.incidentInjuryId, displayName: incidentInjusryBodyPart.incidentInjuryDescription }, function (data) {
                _$incidentInjusryBodyPartInformationForm.find('input[name=incidentInjuryDescription]').val(data.displayName); 
                _$incidentInjusryBodyPartInformationForm.find('input[name=incidentInjuryId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentInjuryDescriptionButton').click(function () {
                _$incidentInjusryBodyPartInformationForm.find('input[name=incidentInjuryDescription]').val(''); 
                _$incidentInjusryBodyPartInformationForm.find('input[name=incidentInjuryId]').val(''); 
        });
		
        $('#OpenBodyPartLookupTableButton').click(function () {

            var incidentInjusryBodyPart = _$incidentInjusryBodyPartInformationForm.serializeFormToObject();

            _IncidentInjusryBodyPartbodyPartLookupTableModal.open({ id: incidentInjusryBodyPart.bodyPartId, displayName: incidentInjusryBodyPart.bodyPartBodyName }, function (data) {
                _$incidentInjusryBodyPartInformationForm.find('input[name=bodyPartBodyName]').val(data.displayName); 
                _$incidentInjusryBodyPartInformationForm.find('input[name=bodyPartId]').val(data.id); 
            });
        });
		
		$('#ClearBodyPartBodyNameButton').click(function () {
                _$incidentInjusryBodyPartInformationForm.find('input[name=bodyPartBodyName]').val(''); 
                _$incidentInjusryBodyPartInformationForm.find('input[name=bodyPartId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentInjusryBodyPartInformationForm.valid()) {
                return;
            }
            if ($('#IncidentInjusryBodyPart_IncidentInjuryId').prop('required') && $('#IncidentInjusryBodyPart_IncidentInjuryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentInjury')));
                return;
            }
            if ($('#IncidentInjusryBodyPart_BodyPartId').prop('required') && $('#IncidentInjusryBodyPart_BodyPartId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BodyPart')));
                return;
            }

            var incidentInjusryBodyPart = _$incidentInjusryBodyPartInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentInjusryBodyPartsService.createOrEdit(
				incidentInjusryBodyPart
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentInjusryBodyPartModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentInjusryBodyPartInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentInjusryBodyParts";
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