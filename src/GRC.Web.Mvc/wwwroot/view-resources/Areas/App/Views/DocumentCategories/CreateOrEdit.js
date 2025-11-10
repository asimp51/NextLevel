ï»¿(function () {
    $(function () {
        var _documentCategoriesService = abp.services.app.documentCategories;

        var _$documentCategoryInformationForm = $('form[name=DocumentCategoryInformationsForm]');
        _$documentCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$documentCategoryInformationForm.valid()) {
                return;
            }

            var documentCategory = _$documentCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _documentCategoriesService.createOrEdit(
				documentCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditDocumentCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$documentCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/DocumentCategories";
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