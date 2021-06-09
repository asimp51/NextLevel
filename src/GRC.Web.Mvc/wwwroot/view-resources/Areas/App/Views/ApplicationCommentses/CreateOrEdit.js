(function () {
    $(function () {
        var _applicationCommentsesService = abp.services.app.applicationCommentses;

        var _$applicationCommentsInformationForm = $('form[name=ApplicationCommentsInformationsForm]');
        _$applicationCommentsInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$applicationCommentsInformationForm.valid()) {
                return;
            }

            var applicationComments = _$applicationCommentsInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _applicationCommentsesService.createOrEdit(
				applicationComments
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditApplicationCommentsModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$applicationCommentsInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ApplicationCommentses";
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