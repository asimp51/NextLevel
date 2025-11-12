ï»¿(function () {
    $(function () {
        var _documentProcessesService = abp.services.app.documentProcesses;

        var _$documentProcessInformationForm = $('form[name=DocumentProcessInformationsForm]');
        _$documentProcessInformationForm.validate();

		        var _DocumentProcessdocumentManagementLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentProcesses/DocumentManagementLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentProcesses/_DocumentProcessDocumentManagementLookupTableModal.js',
            modalClass: 'DocumentManagementLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenDocumentManagementLookupTableButton').click(function () {

            var documentProcess = _$documentProcessInformationForm.serializeFormToObject();

            _DocumentProcessdocumentManagementLookupTableModal.open({ id: documentProcess.documentManagementId, displayName: documentProcess.documentManagementDocumentName }, function (data) {
                _$documentProcessInformationForm.find('input[name=documentManagementDocumentName]').val(data.displayName); 
                _$documentProcessInformationForm.find('input[name=documentManagementId]').val(data.id); 
            });
        });
		
		$('#ClearDocumentManagementDocumentNameButton').click(function () {
                _$documentProcessInformationForm.find('input[name=documentManagementDocumentName]').val(''); 
                _$documentProcessInformationForm.find('input[name=documentManagementId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$documentProcessInformationForm.valid()) {
                return;
            }
            if ($('#DocumentProcess_DocumentManagementId').prop('required') && $('#DocumentProcess_DocumentManagementId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('DocumentManagement')));
                return;
            }

            var documentProcess = _$documentProcessInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _documentProcessesService.createOrEdit(
				documentProcess
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditDocumentProcessModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$documentProcessInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/DocumentProcesses";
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