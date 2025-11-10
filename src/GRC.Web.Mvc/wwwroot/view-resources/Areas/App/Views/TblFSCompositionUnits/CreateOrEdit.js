ï»¿(function () {
    $(function () {
        var _tblFSCompositionUnitsService = abp.services.app.tblFSCompositionUnits;

        var _$tblFSCompositionUnitInformationForm = $('form[name=TblFSCompositionUnitInformationsForm]');
        _$tblFSCompositionUnitInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblFSCompositionUnitInformationForm.valid()) {
                return;
            }

            var tblFSCompositionUnit = _$tblFSCompositionUnitInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblFSCompositionUnitsService.createOrEdit(
				tblFSCompositionUnit
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblFSCompositionUnitModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblFSCompositionUnitInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblFSCompositionUnits";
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