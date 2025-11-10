ï»¿(function () {
    $(function () {
        var _internalAuditScheduleAuditCriteriasesService = abp.services.app.internalAuditScheduleAuditCriteriases;

        var _$internalAuditScheduleAuditCriteriasInformationForm = $('form[name=InternalAuditScheduleAuditCriteriasInformationsForm]');
        _$internalAuditScheduleAuditCriteriasInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$internalAuditScheduleAuditCriteriasInformationForm.valid()) {
                return;
            }

            var internalAuditScheduleAuditCriterias = _$internalAuditScheduleAuditCriteriasInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _internalAuditScheduleAuditCriteriasesService.createOrEdit(
				internalAuditScheduleAuditCriterias
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditInternalAuditScheduleAuditCriteriasModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$internalAuditScheduleAuditCriteriasInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/InternalAuditScheduleAuditCriteriases";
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