ï»¿(function () {
    $(function () {
        var _tblQMSIssueTypesService = abp.services.app.tblQMSIssueTypes;

        var _$tblQMSIssueTypeInformationForm = $('form[name=TblQMSIssueTypeInformationsForm]');
        _$tblQMSIssueTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblQMSIssueTypeInformationForm.valid()) {
                return;
            }

            var tblQMSIssueType = _$tblQMSIssueTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblQMSIssueTypesService.createOrEdit(
				tblQMSIssueType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblQMSIssueTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblQMSIssueTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblQMSIssueTypes";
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