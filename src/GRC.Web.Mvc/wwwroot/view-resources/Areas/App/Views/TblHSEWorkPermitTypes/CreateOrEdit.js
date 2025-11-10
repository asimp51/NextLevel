ï»¿(function () {
    $(function () {
        var _tblHSEWorkPermitTypesService = abp.services.app.tblHSEWorkPermitTypes;

        var _$tblHSEWorkPermitTypeInformationForm = $('form[name=TblHSEWorkPermitTypeInformationsForm]');
        _$tblHSEWorkPermitTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEWorkPermitTypeInformationForm.valid()) {
                return;
            }

            var tblHSEWorkPermitType = _$tblHSEWorkPermitTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEWorkPermitTypesService.createOrEdit(
				tblHSEWorkPermitType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEWorkPermitTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEWorkPermitTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEWorkPermitTypes";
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