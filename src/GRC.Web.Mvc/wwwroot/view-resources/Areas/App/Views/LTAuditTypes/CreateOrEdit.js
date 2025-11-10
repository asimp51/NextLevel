ï»¿(function () {
    $(function () {
        var _ltAuditTypesService = abp.services.app.lTAuditTypes;

        var _$ltAuditTypeInformationForm = $('form[name=LTAuditTypeInformationsForm]');
        _$ltAuditTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$ltAuditTypeInformationForm.valid()) {
                return;
            }

            var ltAuditType = _$ltAuditTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _ltAuditTypesService.createOrEdit(
				ltAuditType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditLTAuditTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$ltAuditTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/LTAuditTypes";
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