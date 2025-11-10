ï»¿(function () {
    $(function () {
        var _tblFSConditionsService = abp.services.app.tblFSConditions;

        var _$tblFSConditionInformationForm = $('form[name=TblFSConditionInformationsForm]');
        _$tblFSConditionInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblFSConditionInformationForm.valid()) {
                return;
            }

            var tblFSCondition = _$tblFSConditionInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblFSConditionsService.createOrEdit(
				tblFSCondition
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblFSConditionModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblFSConditionInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblFSConditions";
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