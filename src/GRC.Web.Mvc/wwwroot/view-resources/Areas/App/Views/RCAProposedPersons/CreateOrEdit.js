ï»¿(function () {
    $(function () {
        var _rcaProposedPersonsService = abp.services.app.rcaProposedPersons;

        var _$rcaProposedPersonInformationForm = $('form[name=RCAProposedPersonInformationsForm]');
        _$rcaProposedPersonInformationForm.validate();

		        var _RCAProposedPersoncorrectiveActionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RCAProposedPersons/CorrectiveActionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RCAProposedPersons/_RCAProposedPersonCorrectiveActionLookupTableModal.js',
            modalClass: 'CorrectiveActionLookupTableModal'
        });        var _RCAProposedPersonuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RCAProposedPersons/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RCAProposedPersons/_RCAProposedPersonUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenCorrectiveActionLookupTableButton').click(function () {

            var rcaProposedPerson = _$rcaProposedPersonInformationForm.serializeFormToObject();

            _RCAProposedPersoncorrectiveActionLookupTableModal.open({ id: rcaProposedPerson.correctiveActionId, displayName: rcaProposedPerson.correctiveActionNCDescription }, function (data) {
                _$rcaProposedPersonInformationForm.find('input[name=correctiveActionNCDescription]').val(data.displayName); 
                _$rcaProposedPersonInformationForm.find('input[name=correctiveActionId]').val(data.id); 
            });
        });
		
		$('#ClearCorrectiveActionNCDescriptionButton').click(function () {
                _$rcaProposedPersonInformationForm.find('input[name=correctiveActionNCDescription]').val(''); 
                _$rcaProposedPersonInformationForm.find('input[name=correctiveActionId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var rcaProposedPerson = _$rcaProposedPersonInformationForm.serializeFormToObject();

            _RCAProposedPersonuserLookupTableModal.open({ id: rcaProposedPerson.userId, displayName: rcaProposedPerson.userName }, function (data) {
                _$rcaProposedPersonInformationForm.find('input[name=userName]').val(data.displayName); 
                _$rcaProposedPersonInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$rcaProposedPersonInformationForm.find('input[name=userName]').val(''); 
                _$rcaProposedPersonInformationForm.find('input[name=userId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$rcaProposedPersonInformationForm.valid()) {
                return;
            }
            if ($('#RCAProposedPerson_CorrectiveActionId').prop('required') && $('#RCAProposedPerson_CorrectiveActionId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('CorrectiveAction')));
                return;
            }
            if ($('#RCAProposedPerson_UserId').prop('required') && $('#RCAProposedPerson_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var rcaProposedPerson = _$rcaProposedPersonInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _rcaProposedPersonsService.createOrEdit(
				rcaProposedPerson
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditRCAProposedPersonModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$rcaProposedPersonInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/RCAProposedPersons";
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