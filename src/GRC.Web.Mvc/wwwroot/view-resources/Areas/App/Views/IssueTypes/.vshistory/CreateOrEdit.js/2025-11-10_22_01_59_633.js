ï»¿(function () {
    $(function () {
        var _issueTypesService = abp.services.app.issueTypes;

        var _$issueTypeInformationForm = $('form[name=IssueTypeInformationsForm]');
        _$issueTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$issueTypeInformationForm.valid()) {
                return;
            }

            var issueType = _$issueTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _issueTypesService.createOrEdit(
				issueType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIssueTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$issueTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IssueTypes";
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