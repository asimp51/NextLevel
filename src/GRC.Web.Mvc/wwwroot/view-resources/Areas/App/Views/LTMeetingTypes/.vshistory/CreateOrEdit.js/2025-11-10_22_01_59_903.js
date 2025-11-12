ï»¿(function () {
    $(function () {
        var _ltMeetingTypesService = abp.services.app.lTMeetingTypes;

        var _$ltMeetingTypeInformationForm = $('form[name=LTMeetingTypeInformationsForm]');
        _$ltMeetingTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$ltMeetingTypeInformationForm.valid()) {
                return;
            }

            var ltMeetingType = _$ltMeetingTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _ltMeetingTypesService.createOrEdit(
				ltMeetingType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditLTMeetingTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$ltMeetingTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/LTMeetingTypes";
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