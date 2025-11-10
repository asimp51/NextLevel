ï»¿(function () {
    $(function () {
        var _followUpsService = abp.services.app.followUps;

        var _$followUpInformationForm = $('form[name=FollowUpInformationsForm]');
        _$followUpInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$followUpInformationForm.valid()) {
                return;
            }

            var followUp = _$followUpInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _followUpsService.createOrEdit(
				followUp
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditFollowUpModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$followUpInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/FollowUps";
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