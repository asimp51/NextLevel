ï»¿(function () {
    $(function () {
        var _tblHSESolidWasteTypesService = abp.services.app.tblHSESolidWasteTypes;

        var _$tblHSESolidWasteTypeInformationForm = $('form[name=TblHSESolidWasteTypeInformationsForm]');
        _$tblHSESolidWasteTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSESolidWasteTypeInformationForm.valid()) {
                return;
            }

            var tblHSESolidWasteType = _$tblHSESolidWasteTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSESolidWasteTypesService.createOrEdit(
				tblHSESolidWasteType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSESolidWasteTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSESolidWasteTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSESolidWasteTypes";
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