(function () {
    $(function () {
        var _linkedCorporateObjectivesService = abp.services.app.linkedCorporateObjectives;

        var _$linkedCorporateObjectiveInformationForm = $('form[name=LinkedCorporateObjectiveInformationsForm]');
        _$linkedCorporateObjectiveInformationForm.validate();

		        var _LinkedCorporateObjectiveobjectiveLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LinkedCorporateObjectives/ObjectiveLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/LinkedCorporateObjectives/_LinkedCorporateObjectiveObjectiveLookupTableModal.js',
            modalClass: 'ObjectiveLookupTableModal'
        });        var _LinkedCorporateObjectivecorporateObjectiveLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LinkedCorporateObjectives/CorporateObjectiveLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/LinkedCorporateObjectives/_LinkedCorporateObjectiveCorporateObjectiveLookupTableModal.js',
            modalClass: 'CorporateObjectiveLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenObjectiveLookupTableButton').click(function () {

            var linkedCorporateObjective = _$linkedCorporateObjectiveInformationForm.serializeFormToObject();

            _LinkedCorporateObjectiveobjectiveLookupTableModal.open({ id: linkedCorporateObjective.objectiveId, displayName: linkedCorporateObjective.objectiveDescription }, function (data) {
                _$linkedCorporateObjectiveInformationForm.find('input[name=objectiveDescription]').val(data.displayName); 
                _$linkedCorporateObjectiveInformationForm.find('input[name=objectiveId]').val(data.id); 
            });
        });
		
		$('#ClearObjectiveDescriptionButton').click(function () {
                _$linkedCorporateObjectiveInformationForm.find('input[name=objectiveDescription]').val(''); 
                _$linkedCorporateObjectiveInformationForm.find('input[name=objectiveId]').val(''); 
        });
		
        $('#OpenCorporateObjectiveLookupTableButton').click(function () {

            var linkedCorporateObjective = _$linkedCorporateObjectiveInformationForm.serializeFormToObject();

            _LinkedCorporateObjectivecorporateObjectiveLookupTableModal.open({ id: linkedCorporateObjective.corporateObjectiveId, displayName: linkedCorporateObjective.corporateObjectiveObjective }, function (data) {
                _$linkedCorporateObjectiveInformationForm.find('input[name=corporateObjectiveObjective]').val(data.displayName); 
                _$linkedCorporateObjectiveInformationForm.find('input[name=corporateObjectiveId]').val(data.id); 
            });
        });
		
		$('#ClearCorporateObjectiveObjectiveButton').click(function () {
                _$linkedCorporateObjectiveInformationForm.find('input[name=corporateObjectiveObjective]').val(''); 
                _$linkedCorporateObjectiveInformationForm.find('input[name=corporateObjectiveId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$linkedCorporateObjectiveInformationForm.valid()) {
                return;
            }
            if ($('#LinkedCorporateObjective_ObjectiveId').prop('required') && $('#LinkedCorporateObjective_ObjectiveId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Objective')));
                return;
            }
            if ($('#LinkedCorporateObjective_CorporateObjectiveId').prop('required') && $('#LinkedCorporateObjective_CorporateObjectiveId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('CorporateObjective')));
                return;
            }

            var linkedCorporateObjective = _$linkedCorporateObjectiveInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _linkedCorporateObjectivesService.createOrEdit(
				linkedCorporateObjective
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditLinkedCorporateObjectiveModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$linkedCorporateObjectiveInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/LinkedCorporateObjectives";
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