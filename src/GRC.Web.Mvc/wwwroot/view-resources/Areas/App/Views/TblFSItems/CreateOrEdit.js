ï»¿(function () {
    $(function () {
        var _tblFSItemsService = abp.services.app.tblFSItems;

        var _$tblFSItemInformationForm = $('form[name=TblFSItemInformationsForm]');
        _$tblFSItemInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblFSItemInformationForm.valid()) {
                return;
            }

            var tblFSItem = _$tblFSItemInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblFSItemsService.createOrEdit(
				tblFSItem
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblFSItemModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblFSItemInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblFSItems";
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