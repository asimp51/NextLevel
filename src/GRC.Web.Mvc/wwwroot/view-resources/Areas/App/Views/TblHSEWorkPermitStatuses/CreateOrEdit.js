ï»¿(function () {
    $(function () {
        var _tblHSEWorkPermitStatusesService = abp.services.app.tblHSEWorkPermitStatuses;

        var _$tblHSEWorkPermitStatusInformationForm = $('form[name=TblHSEWorkPermitStatusInformationsForm]');
        _$tblHSEWorkPermitStatusInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEWorkPermitStatusInformationForm.valid()) {
                return;
            }

            var tblHSEWorkPermitStatus = _$tblHSEWorkPermitStatusInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEWorkPermitStatusesService.createOrEdit(
				tblHSEWorkPermitStatus
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEWorkPermitStatusModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEWorkPermitStatusInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEWorkPermitStatuses";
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