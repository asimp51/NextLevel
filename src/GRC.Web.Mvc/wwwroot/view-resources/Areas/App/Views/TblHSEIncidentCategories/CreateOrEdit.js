ï»¿(function () {
    $(function () {
        var _tblHSEIncidentCategoriesService = abp.services.app.tblHSEIncidentCategories;

        var _$tblHSEIncidentCategoryInformationForm = $('form[name=TblHSEIncidentCategoryInformationsForm]');
        _$tblHSEIncidentCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEIncidentCategoryInformationForm.valid()) {
                return;
            }

            var tblHSEIncidentCategory = _$tblHSEIncidentCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEIncidentCategoriesService.createOrEdit(
				tblHSEIncidentCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEIncidentCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEIncidentCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEIncidentCategories";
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