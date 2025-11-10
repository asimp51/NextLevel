ï»¿(function () {
    $(function () {
        var _tblHSEEmployeeCategoriesService = abp.services.app.tblHSEEmployeeCategories;

        var _$tblHSEEmployeeCategoryInformationForm = $('form[name=TblHSEEmployeeCategoryInformationsForm]');
        _$tblHSEEmployeeCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEEmployeeCategoryInformationForm.valid()) {
                return;
            }

            var tblHSEEmployeeCategory = _$tblHSEEmployeeCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEEmployeeCategoriesService.createOrEdit(
				tblHSEEmployeeCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEEmployeeCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEEmployeeCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEEmployeeCategories";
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