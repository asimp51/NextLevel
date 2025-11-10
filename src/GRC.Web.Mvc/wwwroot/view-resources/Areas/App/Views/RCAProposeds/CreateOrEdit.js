ï»¿(function () {
    $(function () {
        var _rcaProposedsService = abp.services.app.rcaProposeds;

        var _$rcaProposedInformationForm = $('form[name=RCAProposedInformationsForm]');
        _$rcaProposedInformationForm.validate();

		        var _RCAProposedcorrectiveActionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RCAProposeds/CorrectiveActionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RCAProposeds/_RCAProposedCorrectiveActionLookupTableModal.js',
            modalClass: 'CorrectiveActionLookupTableModal'
        });        var _RCAProposeduserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RCAProposeds/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RCAProposeds/_RCAProposedUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenCorrectiveActionLookupTableButton').click(function () {

            var rcaProposed = _$rcaProposedInformationForm.serializeFormToObject();

            _RCAProposedcorrectiveActionLookupTableModal.open({ id: rcaProposed.correctiveActionId, displayName: rcaProposed.correctiveActionNCDescription }, function (data) {
                _$rcaProposedInformationForm.find('input[name=correctiveActionNCDescription]').val(data.displayName); 
                _$rcaProposedInformationForm.find('input[name=correctiveActionId]').val(data.id); 
            });
        });
		
		$('#ClearCorrectiveActionNCDescriptionButton').click(function () {
                _$rcaProposedInformationForm.find('input[name=correctiveActionNCDescription]').val(''); 
                _$rcaProposedInformationForm.find('input[name=correctiveActionId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var rcaProposed = _$rcaProposedInformationForm.serializeFormToObject();

            _RCAProposeduserLookupTableModal.open({ id: rcaProposed.userId, displayName: rcaProposed.userName }, function (data) {
                _$rcaProposedInformationForm.find('input[name=userName]').val(data.displayName); 
                _$rcaProposedInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$rcaProposedInformationForm.find('input[name=userName]').val(''); 
                _$rcaProposedInformationForm.find('input[name=userId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$rcaProposedInformationForm.valid()) {
                return;
            }
            if ($('#RCAProposed_CorrectiveActionId').prop('required') && $('#RCAProposed_CorrectiveActionId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('CorrectiveAction')));
                return;
            }
            if ($('#RCAProposed_UserId').prop('required') && $('#RCAProposed_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var rcaProposed = _$rcaProposedInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _rcaProposedsService.createOrEdit(
				rcaProposed
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditRCAProposedModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$rcaProposedInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/RCAProposeds";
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