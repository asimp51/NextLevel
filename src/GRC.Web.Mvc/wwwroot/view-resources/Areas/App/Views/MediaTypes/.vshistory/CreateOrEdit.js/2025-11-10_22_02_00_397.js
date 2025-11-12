ï»¿(function () {
    $(function () {
        var _mediaTypesService = abp.services.app.mediaTypes;

        var _$mediaTypeInformationForm = $('form[name=MediaTypeInformationsForm]');
        _$mediaTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$mediaTypeInformationForm.valid()) {
                return;
            }

            var mediaType = _$mediaTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _mediaTypesService.createOrEdit(
				mediaType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditMediaTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$mediaTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/MediaTypes";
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