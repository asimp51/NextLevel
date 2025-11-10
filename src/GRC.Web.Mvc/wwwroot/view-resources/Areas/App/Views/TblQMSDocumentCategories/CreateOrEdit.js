ï»¿(function () {
    $(function () {
        var _tblQMSDocumentCategoriesService = abp.services.app.tblQMSDocumentCategories;

        var _$tblQMSDocumentCategoryInformationForm = $('form[name=TblQMSDocumentCategoryInformationsForm]');
        _$tblQMSDocumentCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblQMSDocumentCategoryInformationForm.valid()) {
                return;
            }

            var tblQMSDocumentCategory = _$tblQMSDocumentCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblQMSDocumentCategoriesService.createOrEdit(
				tblQMSDocumentCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblQMSDocumentCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblQMSDocumentCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblQMSDocumentCategories";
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