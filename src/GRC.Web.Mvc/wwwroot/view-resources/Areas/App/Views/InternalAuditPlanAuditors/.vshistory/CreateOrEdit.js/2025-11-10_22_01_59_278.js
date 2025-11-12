ï»¿(function () {
    $(function () {
        var _internalAuditPlanAuditorsService = abp.services.app.internalAuditPlanAuditors;

        var _$internalAuditPlanAuditorInformationForm = $('form[name=InternalAuditPlanAuditorInformationsForm]');
        _$internalAuditPlanAuditorInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$internalAuditPlanAuditorInformationForm.valid()) {
                return;
            }

            var internalAuditPlanAuditor = _$internalAuditPlanAuditorInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _internalAuditPlanAuditorsService.createOrEdit(
				internalAuditPlanAuditor
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditInternalAuditPlanAuditorModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$internalAuditPlanAuditorInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/InternalAuditPlanAuditors";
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