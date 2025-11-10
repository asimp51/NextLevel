ï»¿(function () {
    $(function () {
        var _tblPostOperationalChecksService = abp.services.app.tblPostOperationalChecks;

        var _$tblPostOperationalCheckInformationForm = $('form[name=TblPostOperationalCheckInformationsForm]');
        _$tblPostOperationalCheckInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblPostOperationalCheckInformationForm.valid()) {
                return;
            }

            var tblPostOperationalCheck = _$tblPostOperationalCheckInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblPostOperationalChecksService.createOrEdit(
				tblPostOperationalCheck
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblPostOperationalCheckModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblPostOperationalCheckInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblPostOperationalChecks";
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