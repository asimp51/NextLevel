ï»¿(function () {
    $(function () {
        var _incidentCategoriesService = abp.services.app.incidentCategories;

        var _$incidentCategoryInformationForm = $('form[name=IncidentCategoryInformationsForm]');
        _$incidentCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$incidentCategoryInformationForm.valid()) {
                return;
            }

            var incidentCategory = _$incidentCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentCategoriesService.createOrEdit(
				incidentCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentCategories";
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