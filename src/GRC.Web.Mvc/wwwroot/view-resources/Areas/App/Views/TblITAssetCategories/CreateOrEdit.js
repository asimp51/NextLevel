ï»¿(function () {
    $(function () {
        var _tblITAssetCategoriesService = abp.services.app.tblITAssetCategories;

        var _$tblITAssetCategoryInformationForm = $('form[name=TblITAssetCategoryInformationsForm]');
        _$tblITAssetCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblITAssetCategoryInformationForm.valid()) {
                return;
            }

            var tblITAssetCategory = _$tblITAssetCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblITAssetCategoriesService.createOrEdit(
				tblITAssetCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblITAssetCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblITAssetCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblITAssetCategories";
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