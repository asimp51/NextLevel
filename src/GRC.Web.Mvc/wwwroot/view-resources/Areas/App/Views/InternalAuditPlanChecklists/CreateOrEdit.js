ï»¿(function () {
    $(function () {
        var _internalAuditPlanChecklistsService = abp.services.app.internalAuditPlanChecklists;

        var _$internalAuditPlanChecklistInformationForm = $('form[name=InternalAuditPlanChecklistInformationsForm]');
        _$internalAuditPlanChecklistInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$internalAuditPlanChecklistInformationForm.valid()) {
                return;
            }

            var internalAuditPlanChecklist = _$internalAuditPlanChecklistInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _internalAuditPlanChecklistsService.createOrEdit(
				internalAuditPlanChecklist
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditInternalAuditPlanChecklistModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$internalAuditPlanChecklistInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/InternalAuditPlanChecklists";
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