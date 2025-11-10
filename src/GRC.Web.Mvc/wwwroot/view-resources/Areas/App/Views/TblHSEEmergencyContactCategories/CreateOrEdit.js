ï»¿(function () {
    $(function () {
        var _tblHSEEmergencyContactCategoriesService = abp.services.app.tblHSEEmergencyContactCategories;

        var _$tblHSEEmergencyContactCategoryInformationForm = $('form[name=TblHSEEmergencyContactCategoryInformationsForm]');
        _$tblHSEEmergencyContactCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEEmergencyContactCategoryInformationForm.valid()) {
                return;
            }

            var tblHSEEmergencyContactCategory = _$tblHSEEmergencyContactCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEEmergencyContactCategoriesService.createOrEdit(
				tblHSEEmergencyContactCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEEmergencyContactCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEEmergencyContactCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEEmergencyContactCategories";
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