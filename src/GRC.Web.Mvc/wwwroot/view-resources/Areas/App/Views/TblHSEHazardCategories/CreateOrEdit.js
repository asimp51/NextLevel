ï»¿(function () {
    $(function () {
        var _tblHSEHazardCategoriesService = abp.services.app.tblHSEHazardCategories;

        var _$tblHSEHazardCategoryInformationForm = $('form[name=TblHSEHazardCategoryInformationsForm]');
        _$tblHSEHazardCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEHazardCategoryInformationForm.valid()) {
                return;
            }

            var tblHSEHazardCategory = _$tblHSEHazardCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEHazardCategoriesService.createOrEdit(
				tblHSEHazardCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEHazardCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEHazardCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEHazardCategories";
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