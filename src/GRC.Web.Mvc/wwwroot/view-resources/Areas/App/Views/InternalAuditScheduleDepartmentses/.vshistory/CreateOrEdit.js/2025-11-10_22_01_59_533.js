ï»¿(function () {
    $(function () {
        var _internalAuditScheduleDepartmentsesService = abp.services.app.internalAuditScheduleDepartmentses;

        var _$internalAuditScheduleDepartmentsInformationForm = $('form[name=InternalAuditScheduleDepartmentsInformationsForm]');
        _$internalAuditScheduleDepartmentsInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$internalAuditScheduleDepartmentsInformationForm.valid()) {
                return;
            }

            var internalAuditScheduleDepartments = _$internalAuditScheduleDepartmentsInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _internalAuditScheduleDepartmentsesService.createOrEdit(
				internalAuditScheduleDepartments
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditInternalAuditScheduleDepartmentsModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$internalAuditScheduleDepartmentsInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/InternalAuditScheduleDepartmentses";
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