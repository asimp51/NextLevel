(function () {
    $(function () {
        var _assetTypesService = abp.services.app.assetTypes;

        var _$assetTypeInformationForm = $('form[name=AssetTypeInformationsForm]');
        _$assetTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$assetTypeInformationForm.valid()) {
                return;
            }

            var assetType = _$assetTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _assetTypesService.createOrEdit(
				assetType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditAssetTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$assetTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/AssetTypes";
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