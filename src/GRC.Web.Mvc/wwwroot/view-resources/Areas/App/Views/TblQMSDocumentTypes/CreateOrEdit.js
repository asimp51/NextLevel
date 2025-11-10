ï»¿(function () {
    $(function () {
        var _tblQMSDocumentTypesService = abp.services.app.tblQMSDocumentTypes;

        var _$tblQMSDocumentTypeInformationForm = $('form[name=TblQMSDocumentTypeInformationsForm]');
        _$tblQMSDocumentTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblQMSDocumentTypeInformationForm.valid()) {
                return;
            }

            var tblQMSDocumentType = _$tblQMSDocumentTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblQMSDocumentTypesService.createOrEdit(
				tblQMSDocumentType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblQMSDocumentTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblQMSDocumentTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblQMSDocumentTypes";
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