ï»¿(function () {
    $(function () {
        var _internalAuditActivitiesService = abp.services.app.internalAuditActivities;

        var _$internalAuditActivityInformationForm = $('form[name=InternalAuditActivityInformationsForm]');
        _$internalAuditActivityInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$internalAuditActivityInformationForm.valid()) {
                return;
            }

            var internalAuditActivity = _$internalAuditActivityInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _internalAuditActivitiesService.createOrEdit(
				internalAuditActivity
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditInternalAuditActivityModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$internalAuditActivityInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/InternalAuditActivities";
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