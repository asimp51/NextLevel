ï»¿(function () {
    $(function () {
        var _keyResultsService = abp.services.app.keyResults;

        var _$keyResultInformationForm = $('form[name=KeyResultInformationsForm]');
        _$keyResultInformationForm.validate();

		        var _KeyResultuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KeyResults/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KeyResults/_KeyResultUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _KeyResultobjectiveLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KeyResults/ObjectiveLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KeyResults/_KeyResultObjectiveLookupTableModal.js',
            modalClass: 'ObjectiveLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenUserLookupTableButton').click(function () {

            var keyResult = _$keyResultInformationForm.serializeFormToObject();

            _KeyResultuserLookupTableModal.open({ id: keyResult.assignedTo, displayName: keyResult.userName }, function (data) {
                _$keyResultInformationForm.find('input[name=userName]').val(data.displayName); 
                _$keyResultInformationForm.find('input[name=assignedTo]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$keyResultInformationForm.find('input[name=userName]').val(''); 
                _$keyResultInformationForm.find('input[name=assignedTo]').val(''); 
        });
		
        $('#OpenObjectiveLookupTableButton').click(function () {

            var keyResult = _$keyResultInformationForm.serializeFormToObject();

            _KeyResultobjectiveLookupTableModal.open({ id: keyResult.objectiveId, displayName: keyResult.objectiveDescription }, function (data) {
                _$keyResultInformationForm.find('input[name=objectiveDescription]').val(data.displayName); 
                _$keyResultInformationForm.find('input[name=objectiveId]').val(data.id); 
            });
        });
		
		$('#ClearObjectiveDescriptionButton').click(function () {
                _$keyResultInformationForm.find('input[name=objectiveDescription]').val(''); 
                _$keyResultInformationForm.find('input[name=objectiveId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$keyResultInformationForm.valid()) {
                return;
            }
            if ($('#KeyResult_AssignedTo').prop('required') && $('#KeyResult_AssignedTo').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#KeyResult_ObjectiveId').prop('required') && $('#KeyResult_ObjectiveId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Objective')));
                return;
            }

            var keyResult = _$keyResultInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _keyResultsService.createOrEdit(
				keyResult
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditKeyResultModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$keyResultInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/KeyResults";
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