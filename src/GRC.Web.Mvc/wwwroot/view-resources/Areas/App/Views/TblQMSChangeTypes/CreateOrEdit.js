ï»¿(function () {
    $(function () {
        var _tblQMSChangeTypesService = abp.services.app.tblQMSChangeTypes;

        var _$tblQMSChangeTypeInformationForm = $('form[name=TblQMSChangeTypeInformationsForm]');
        _$tblQMSChangeTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblQMSChangeTypeInformationForm.valid()) {
                return;
            }

            var tblQMSChangeType = _$tblQMSChangeTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblQMSChangeTypesService.createOrEdit(
				tblQMSChangeType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblQMSChangeTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblQMSChangeTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblQMSChangeTypes";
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