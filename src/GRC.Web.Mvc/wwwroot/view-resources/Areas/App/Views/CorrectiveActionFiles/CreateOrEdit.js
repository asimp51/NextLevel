ï»¿(function () {
    $(function () {
        var _correctiveActionFilesService = abp.services.app.correctiveActionFiles;

        var _$correctiveActionFileInformationForm = $('form[name=CorrectiveActionFileInformationsForm]');
        _$correctiveActionFileInformationForm.validate();

		        var _CorrectiveActionFilecorrectiveActionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActionFiles/CorrectiveActionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/CorrectiveActionFiles/_CorrectiveActionFileCorrectiveActionLookupTableModal.js',
            modalClass: 'CorrectiveActionLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenCorrectiveActionLookupTableButton').click(function () {

            var correctiveActionFile = _$correctiveActionFileInformationForm.serializeFormToObject();

            _CorrectiveActionFilecorrectiveActionLookupTableModal.open({ id: correctiveActionFile.correctiveActionId, displayName: correctiveActionFile.correctiveActionNCSubject }, function (data) {
                _$correctiveActionFileInformationForm.find('input[name=correctiveActionNCSubject]').val(data.displayName); 
                _$correctiveActionFileInformationForm.find('input[name=correctiveActionId]').val(data.id); 
            });
        });
		
		$('#ClearCorrectiveActionNCSubjectButton').click(function () {
                _$correctiveActionFileInformationForm.find('input[name=correctiveActionNCSubject]').val(''); 
                _$correctiveActionFileInformationForm.find('input[name=correctiveActionId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$correctiveActionFileInformationForm.valid()) {
                return;
            }
            if ($('#CorrectiveActionFile_CorrectiveActionId').prop('required') && $('#CorrectiveActionFile_CorrectiveActionId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('CorrectiveAction')));
                return;
            }

            var correctiveActionFile = _$correctiveActionFileInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _correctiveActionFilesService.createOrEdit(
				correctiveActionFile
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditCorrectiveActionFileModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$correctiveActionFileInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/CorrectiveActionFiles";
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