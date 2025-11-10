ï»¿(function () {
    $(function () {
        var _tblQMSBreakdownCategoriesService = abp.services.app.tblQMSBreakdownCategories;

        var _$tblQMSBreakdownCategoryInformationForm = $('form[name=TblQMSBreakdownCategoryInformationsForm]');
        _$tblQMSBreakdownCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblQMSBreakdownCategoryInformationForm.valid()) {
                return;
            }

            var tblQMSBreakdownCategory = _$tblQMSBreakdownCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblQMSBreakdownCategoriesService.createOrEdit(
				tblQMSBreakdownCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblQMSBreakdownCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblQMSBreakdownCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblQMSBreakdownCategories";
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