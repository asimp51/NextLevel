ï»¿(function () {
    $(function () {
        var _linkedObjectivesService = abp.services.app.linkedObjectives;

        var _$linkedObjectiveInformationForm = $('form[name=LinkedObjectiveInformationsForm]');
        _$linkedObjectiveInformationForm.validate();

		        var _LinkedObjectiveobjectiveLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LinkedObjectives/ObjectiveLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/LinkedObjectives/_LinkedObjectiveObjectiveLookupTableModal.js',
            modalClass: 'ObjectiveLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenObjectiveLookupTableButton').click(function () {

            var linkedObjective = _$linkedObjectiveInformationForm.serializeFormToObject();

            _LinkedObjectiveobjectiveLookupTableModal.open({ id: linkedObjective.objectiveId, displayName: linkedObjective.objectiveDescription }, function (data) {
                _$linkedObjectiveInformationForm.find('input[name=objectiveDescription]').val(data.displayName); 
                _$linkedObjectiveInformationForm.find('input[name=objectiveId]').val(data.id); 
            });
        });
		
		$('#ClearObjectiveDescriptionButton').click(function () {
                _$linkedObjectiveInformationForm.find('input[name=objectiveDescription]').val(''); 
                _$linkedObjectiveInformationForm.find('input[name=objectiveId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$linkedObjectiveInformationForm.valid()) {
                return;
            }
            if ($('#LinkedObjective_ObjectiveId').prop('required') && $('#LinkedObjective_ObjectiveId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Objective')));
                return;
            }

            var linkedObjective = _$linkedObjectiveInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _linkedObjectivesService.createOrEdit(
				linkedObjective
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditLinkedObjectiveModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$linkedObjectiveInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/LinkedObjectives";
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