ï»¿(function () {
    $(function () {
        var _documentTypesService = abp.services.app.documentTypes;

        var _$documentTypeInformationForm = $('form[name=DocumentTypeInformationsForm]');
        _$documentTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$documentTypeInformationForm.valid()) {
                return;
            }

            var documentType = _$documentTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _documentTypesService.createOrEdit(
				documentType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditDocumentTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$documentTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/DocumentTypes";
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