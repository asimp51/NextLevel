ï»¿(function () {
    $(function () {
        var _contextOfOrganizationsService = abp.services.app.contextOfOrganizations;

        var _$contextOfOrganizationInformationForm = $('form[name=ContextOfOrganizationInformationsForm]');
        _$contextOfOrganizationInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$contextOfOrganizationInformationForm.valid()) {
                return;
            }

            var contextOfOrganization = _$contextOfOrganizationInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _contextOfOrganizationsService.createOrEdit(
				contextOfOrganization
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditContextOfOrganizationModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$contextOfOrganizationInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ContextOfOrganizations";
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