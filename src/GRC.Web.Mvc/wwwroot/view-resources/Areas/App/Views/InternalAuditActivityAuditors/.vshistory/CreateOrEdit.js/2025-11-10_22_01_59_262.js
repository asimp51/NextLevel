ï»¿(function () {
    $(function () {
        var _internalAuditActivityAuditorsService = abp.services.app.internalAuditActivityAuditors;

        var _$internalAuditActivityAuditorInformationForm = $('form[name=InternalAuditActivityAuditorInformationsForm]');
        _$internalAuditActivityAuditorInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$internalAuditActivityAuditorInformationForm.valid()) {
                return;
            }

            var internalAuditActivityAuditor = _$internalAuditActivityAuditorInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _internalAuditActivityAuditorsService.createOrEdit(
				internalAuditActivityAuditor
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditInternalAuditActivityAuditorModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$internalAuditActivityAuditorInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/InternalAuditActivityAuditors";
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