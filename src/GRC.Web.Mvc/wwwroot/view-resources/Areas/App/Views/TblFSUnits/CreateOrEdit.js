ï»¿(function () {
    $(function () {
        var _tblFSUnitsService = abp.services.app.tblFSUnits;

        var _$tblFSUnitInformationForm = $('form[name=TblFSUnitInformationsForm]');
        _$tblFSUnitInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblFSUnitInformationForm.valid()) {
                return;
            }

            var tblFSUnit = _$tblFSUnitInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblFSUnitsService.createOrEdit(
				tblFSUnit
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblFSUnitModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblFSUnitInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblFSUnits";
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