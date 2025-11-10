ï»¿(function () {
    $(function () {
        var _tblQMSIssueCategoriesService = abp.services.app.tblQMSIssueCategories;

        var _$tblQMSIssueCategoryInformationForm = $('form[name=TblQMSIssueCategoryInformationsForm]');
        _$tblQMSIssueCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblQMSIssueCategoryInformationForm.valid()) {
                return;
            }

            var tblQMSIssueCategory = _$tblQMSIssueCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblQMSIssueCategoriesService.createOrEdit(
				tblQMSIssueCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblQMSIssueCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblQMSIssueCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblQMSIssueCategories";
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