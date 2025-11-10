ï»¿(function () {
    $(function () {
        var _tblQMSProductCategoriesService = abp.services.app.tblQMSProductCategories;

        var _$tblQMSProductCategoryInformationForm = $('form[name=TblQMSProductCategoryInformationsForm]');
        _$tblQMSProductCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblQMSProductCategoryInformationForm.valid()) {
                return;
            }

            var tblQMSProductCategory = _$tblQMSProductCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblQMSProductCategoriesService.createOrEdit(
				tblQMSProductCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblQMSProductCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblQMSProductCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblQMSProductCategories";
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