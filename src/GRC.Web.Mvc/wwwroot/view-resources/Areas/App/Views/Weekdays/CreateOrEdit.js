(function () {
    $(function () {
        var _weekdaysService = abp.services.app.weekdays;

        var _$weekdayInformationForm = $('form[name=WeekdayInformationsForm]');
        _$weekdayInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$weekdayInformationForm.valid()) {
                return;
            }

            var weekday = _$weekdayInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _weekdaysService.createOrEdit(
				weekday
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditWeekdayModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$weekdayInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Weekdays";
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