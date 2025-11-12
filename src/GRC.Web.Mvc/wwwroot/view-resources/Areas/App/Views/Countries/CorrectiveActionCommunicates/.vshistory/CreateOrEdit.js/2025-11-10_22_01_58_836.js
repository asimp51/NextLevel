ï»¿(function () {
    $(function () {
        var _correctiveActionCommunicatesService = abp.services.app.correctiveActionCommunicates;

        var _$correctiveActionCommunicateInformationForm = $('form[name=CorrectiveActionCommunicateInformationsForm]');
        _$correctiveActionCommunicateInformationForm.validate();

		        var _CorrectiveActionCommunicateuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActionCommunicates/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/CorrectiveActionCommunicates/_CorrectiveActionCommunicateUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _CorrectiveActionCommunicatecorrectiveActionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActionCommunicates/CorrectiveActionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/CorrectiveActionCommunicates/_CorrectiveActionCommunicateCorrectiveActionLookupTableModal.js',
            modalClass: 'CorrectiveActionLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenUserLookupTableButton').click(function () {

            var correctiveActionCommunicate = _$correctiveActionCommunicateInformationForm.serializeFormToObject();

            _CorrectiveActionCommunicateuserLookupTableModal.open({ id: correctiveActionCommunicate.userId, displayName: correctiveActionCommunicate.userName }, function (data) {
                _$correctiveActionCommunicateInformationForm.find('input[name=userName]').val(data.displayName); 
                _$correctiveActionCommunicateInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$correctiveActionCommunicateInformationForm.find('input[name=userName]').val(''); 
                _$correctiveActionCommunicateInformationForm.find('input[name=userId]').val(''); 
        });
		
        $('#OpenCorrectiveActionLookupTableButton').click(function () {

            var correctiveActionCommunicate = _$correctiveActionCommunicateInformationForm.serializeFormToObject();

            _CorrectiveActionCommunicatecorrectiveActionLookupTableModal.open({ id: correctiveActionCommunicate.correctiveActionId, displayName: correctiveActionCommunicate.correctiveActionNCDescription }, function (data) {
                _$correctiveActionCommunicateInformationForm.find('input[name=correctiveActionNCDescription]').val(data.displayName); 
                _$correctiveActionCommunicateInformationForm.find('input[name=correctiveActionId]').val(data.id); 
            });
        });
		
		$('#ClearCorrectiveActionNCDescriptionButton').click(function () {
                _$correctiveActionCommunicateInformationForm.find('input[name=correctiveActionNCDescription]').val(''); 
                _$correctiveActionCommunicateInformationForm.find('input[name=correctiveActionId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$correctiveActionCommunicateInformationForm.valid()) {
                return;
            }
            if ($('#CorrectiveActionCommunicate_UserId').prop('required') && $('#CorrectiveActionCommunicate_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#CorrectiveActionCommunicate_CorrectiveActionId').prop('required') && $('#CorrectiveActionCommunicate_CorrectiveActionId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('CorrectiveAction')));
                return;
            }

            var correctiveActionCommunicate = _$correctiveActionCommunicateInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _correctiveActionCommunicatesService.createOrEdit(
				correctiveActionCommunicate
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditCorrectiveActionCommunicateModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$correctiveActionCommunicateInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/CorrectiveActionCommunicates";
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