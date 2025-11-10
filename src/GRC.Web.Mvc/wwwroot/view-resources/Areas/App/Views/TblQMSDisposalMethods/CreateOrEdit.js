ï»¿(function () {
    $(function () {
        var _tblQMSDisposalMethodsService = abp.services.app.tblQMSDisposalMethods;

        var _$tblQMSDisposalMethodInformationForm = $('form[name=TblQMSDisposalMethodInformationsForm]');
        _$tblQMSDisposalMethodInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblQMSDisposalMethodInformationForm.valid()) {
                return;
            }

            var tblQMSDisposalMethod = _$tblQMSDisposalMethodInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblQMSDisposalMethodsService.createOrEdit(
				tblQMSDisposalMethod
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblQMSDisposalMethodModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblQMSDisposalMethodInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblQMSDisposalMethods";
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