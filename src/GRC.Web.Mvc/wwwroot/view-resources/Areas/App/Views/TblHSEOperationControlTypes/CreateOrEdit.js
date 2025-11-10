ï»¿(function () {
    $(function () {
        var _tblHSEOperationControlTypesService = abp.services.app.tblHSEOperationControlTypes;

        var _$tblHSEOperationControlTypeInformationForm = $('form[name=TblHSEOperationControlTypeInformationsForm]');
        _$tblHSEOperationControlTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEOperationControlTypeInformationForm.valid()) {
                return;
            }

            var tblHSEOperationControlType = _$tblHSEOperationControlTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEOperationControlTypesService.createOrEdit(
				tblHSEOperationControlType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEOperationControlTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEOperationControlTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEOperationControlTypes";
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