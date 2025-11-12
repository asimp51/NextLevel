ï»¿(function () {
    $(function () {
        var _documentManagementReviewersService = abp.services.app.documentManagementReviewers;

        var _$documentManagementReviewerInformationForm = $('form[name=DocumentManagementReviewerInformationsForm]');
        _$documentManagementReviewerInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$documentManagementReviewerInformationForm.valid()) {
                return;
            }

            var documentManagementReviewer = _$documentManagementReviewerInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _documentManagementReviewersService.createOrEdit(
				documentManagementReviewer
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditDocumentManagementReviewerModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$documentManagementReviewerInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/DocumentManagementReviewers";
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