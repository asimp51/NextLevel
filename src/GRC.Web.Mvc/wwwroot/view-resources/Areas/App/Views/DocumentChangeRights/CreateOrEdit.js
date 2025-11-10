ï»¿(function () {
    $(function () {
        var _documentChangeRightsService = abp.services.app.documentChangeRights;

        var _$documentChangeRightInformationForm = $('form[name=DocumentChangeRightInformationsForm]');
        _$documentChangeRightInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$documentChangeRightInformationForm.valid()) {
                return;
            }

            var documentChangeRight = _$documentChangeRightInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _documentChangeRightsService.createOrEdit(
				documentChangeRight
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditDocumentChangeRightModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$documentChangeRightInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/DocumentChangeRights";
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