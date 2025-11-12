ï»¿(function () {
    $(function () {
        var _issueCategoriesService = abp.services.app.issueCategories;

        var _$issueCategoryInformationForm = $('form[name=IssueCategoryInformationsForm]');
        _$issueCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$issueCategoryInformationForm.valid()) {
                return;
            }

            var issueCategory = _$issueCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _issueCategoriesService.createOrEdit(
				issueCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIssueCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$issueCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IssueCategories";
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