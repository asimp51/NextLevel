ï»¿(function () {
    $(function () {
        var _tblQMSIncomingMaterialCategoriesService = abp.services.app.tblQMSIncomingMaterialCategories;

        var _$tblQMSIncomingMaterialCategoryInformationForm = $('form[name=TblQMSIncomingMaterialCategoryInformationsForm]');
        _$tblQMSIncomingMaterialCategoryInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblQMSIncomingMaterialCategoryInformationForm.valid()) {
                return;
            }

            var tblQMSIncomingMaterialCategory = _$tblQMSIncomingMaterialCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblQMSIncomingMaterialCategoriesService.createOrEdit(
				tblQMSIncomingMaterialCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblQMSIncomingMaterialCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblQMSIncomingMaterialCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblQMSIncomingMaterialCategories";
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