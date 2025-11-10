ï»¿(function () {
    $(function () {
        var _tblHSESpecialInstructionsService = abp.services.app.tblHSESpecialInstructions;

        var _$tblHSESpecialInstructionInformationForm = $('form[name=TblHSESpecialInstructionInformationsForm]');
        _$tblHSESpecialInstructionInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSESpecialInstructionInformationForm.valid()) {
                return;
            }

            var tblHSESpecialInstruction = _$tblHSESpecialInstructionInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSESpecialInstructionsService.createOrEdit(
				tblHSESpecialInstruction
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSESpecialInstructionModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSESpecialInstructionInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSESpecialInstructions";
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