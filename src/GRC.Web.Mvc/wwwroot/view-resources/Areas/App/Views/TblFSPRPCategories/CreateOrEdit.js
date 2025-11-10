ï»¿(function () {
    $(function () {
        var _tblFSPRPCategoriesService = abp.services.app.tblFSPRPCategories;

        var _$tblFSPRPCategoryInformationForm = $('form[name=TblFSPRPCategoryInformationsForm]');
        _$tblFSPRPCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblFSPRPCategoryInformationForm.valid()) {
                return;
            }

            var tblFSPRPCategory = _$tblFSPRPCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblFSPRPCategoriesService.createOrEdit(
				tblFSPRPCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblFSPRPCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblFSPRPCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblFSPRPCategories";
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