ï»¿(function () {
    $(function () {
        var _projectTypesService = abp.services.app.projectTypes;

        var _$projectTypeInformationForm = $('form[name=ProjectTypeInformationsForm]');
        _$projectTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$projectTypeInformationForm.valid()) {
                return;
            }

            var projectType = _$projectTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _projectTypesService.createOrEdit(
				projectType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditProjectTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$projectTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ProjectTypes";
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