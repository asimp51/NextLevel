ï»¿(function () {
    $(function () {
        var _tblHSEProposedControlTypesService = abp.services.app.tblHSEProposedControlTypes;

        var _$tblHSEProposedControlTypeInformationForm = $('form[name=TblHSEProposedControlTypeInformationsForm]');
        _$tblHSEProposedControlTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEProposedControlTypeInformationForm.valid()) {
                return;
            }

            var tblHSEProposedControlType = _$tblHSEProposedControlTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEProposedControlTypesService.createOrEdit(
				tblHSEProposedControlType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEProposedControlTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEProposedControlTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEProposedControlTypes";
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