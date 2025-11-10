ï»¿(function () {
    $(function () {
        var _tblPreRequisiteProgramsService = abp.services.app.tblPreRequisitePrograms;

        var _$tblPreRequisiteProgramInformationForm = $('form[name=TblPreRequisiteProgramInformationsForm]');
        _$tblPreRequisiteProgramInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblPreRequisiteProgramInformationForm.valid()) {
                return;
            }

            var tblPreRequisiteProgram = _$tblPreRequisiteProgramInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblPreRequisiteProgramsService.createOrEdit(
				tblPreRequisiteProgram
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblPreRequisiteProgramModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblPreRequisiteProgramInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblPreRequisitePrograms";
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