ï»¿(function () {
    $(function () {
        var _tblITIncidentCategoriesService = abp.services.app.tblITIncidentCategories;

        var _$tblITIncidentCategoryInformationForm = $('form[name=TblITIncidentCategoryInformationsForm]');
        _$tblITIncidentCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblITIncidentCategoryInformationForm.valid()) {
                return;
            }

            var tblITIncidentCategory = _$tblITIncidentCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblITIncidentCategoriesService.createOrEdit(
				tblITIncidentCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblITIncidentCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblITIncidentCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblITIncidentCategories";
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