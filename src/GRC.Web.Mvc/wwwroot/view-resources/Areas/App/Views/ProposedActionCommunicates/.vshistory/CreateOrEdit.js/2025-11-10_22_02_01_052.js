ï»¿(function () {
    $(function () {
        var _proposedActionCommunicatesService = abp.services.app.proposedActionCommunicates;

        var _$proposedActionCommunicateInformationForm = $('form[name=ProposedActionCommunicateInformationsForm]');
        _$proposedActionCommunicateInformationForm.validate();

		        var _ProposedActionCommunicatecorrectiveActionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProposedActionCommunicates/CorrectiveActionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProposedActionCommunicates/_ProposedActionCommunicateCorrectiveActionLookupTableModal.js',
            modalClass: 'CorrectiveActionLookupTableModal'
        });        var _ProposedActionCommunicateuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProposedActionCommunicates/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProposedActionCommunicates/_ProposedActionCommunicateUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenCorrectiveActionLookupTableButton').click(function () {

            var proposedActionCommunicate = _$proposedActionCommunicateInformationForm.serializeFormToObject();

            _ProposedActionCommunicatecorrectiveActionLookupTableModal.open({ id: proposedActionCommunicate.correctiveActionId, displayName: proposedActionCommunicate.correctiveActionNCDescription }, function (data) {
                _$proposedActionCommunicateInformationForm.find('input[name=correctiveActionNCDescription]').val(data.displayName); 
                _$proposedActionCommunicateInformationForm.find('input[name=correctiveActionId]').val(data.id); 
            });
        });
		
		$('#ClearCorrectiveActionNCDescriptionButton').click(function () {
                _$proposedActionCommunicateInformationForm.find('input[name=correctiveActionNCDescription]').val(''); 
                _$proposedActionCommunicateInformationForm.find('input[name=correctiveActionId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var proposedActionCommunicate = _$proposedActionCommunicateInformationForm.serializeFormToObject();

            _ProposedActionCommunicateuserLookupTableModal.open({ id: proposedActionCommunicate.userId, displayName: proposedActionCommunicate.userName }, function (data) {
                _$proposedActionCommunicateInformationForm.find('input[name=userName]').val(data.displayName); 
                _$proposedActionCommunicateInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$proposedActionCommunicateInformationForm.find('input[name=userName]').val(''); 
                _$proposedActionCommunicateInformationForm.find('input[name=userId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$proposedActionCommunicateInformationForm.valid()) {
                return;
            }
            if ($('#ProposedActionCommunicate_CorrectiveActionId').prop('required') && $('#ProposedActionCommunicate_CorrectiveActionId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('CorrectiveAction')));
                return;
            }
            if ($('#ProposedActionCommunicate_UserId').prop('required') && $('#ProposedActionCommunicate_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var proposedActionCommunicate = _$proposedActionCommunicateInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _proposedActionCommunicatesService.createOrEdit(
				proposedActionCommunicate
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditProposedActionCommunicateModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$proposedActionCommunicateInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ProposedActionCommunicates";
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