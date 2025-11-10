ï»¿(function () {
    $(function () {
        var _tblPreOperationalChecksService = abp.services.app.tblPreOperationalChecks;

        var _$tblPreOperationalCheckInformationForm = $('form[name=TblPreOperationalCheckInformationsForm]');
        _$tblPreOperationalCheckInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblPreOperationalCheckInformationForm.valid()) {
                return;
            }

            var tblPreOperationalCheck = _$tblPreOperationalCheckInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblPreOperationalChecksService.createOrEdit(
				tblPreOperationalCheck
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblPreOperationalCheckModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblPreOperationalCheckInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblPreOperationalChecks";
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