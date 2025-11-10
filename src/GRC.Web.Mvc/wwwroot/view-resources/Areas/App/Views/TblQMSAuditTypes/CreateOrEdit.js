ï»¿(function () {
    $(function () {
        var _tblQMSAuditTypesService = abp.services.app.tblQMSAuditTypes;

        var _$tblQMSAuditTypeInformationForm = $('form[name=TblQMSAuditTypeInformationsForm]');
        _$tblQMSAuditTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblQMSAuditTypeInformationForm.valid()) {
                return;
            }

            var tblQMSAuditType = _$tblQMSAuditTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblQMSAuditTypesService.createOrEdit(
				tblQMSAuditType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblQMSAuditTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblQMSAuditTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblQMSAuditTypes";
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