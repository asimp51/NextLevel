ï»¿(function () {
    $(function () {
        var _ltMonitoringFrequenciesService = abp.services.app.lTMonitoringFrequencies;

        var _$ltMonitoringFrequencyInformationForm = $('form[name=LTMonitoringFrequencyInformationsForm]');
        _$ltMonitoringFrequencyInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$ltMonitoringFrequencyInformationForm.valid()) {
                return;
            }

            var ltMonitoringFrequency = _$ltMonitoringFrequencyInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _ltMonitoringFrequenciesService.createOrEdit(
				ltMonitoringFrequency
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditLTMonitoringFrequencyModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$ltMonitoringFrequencyInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/LTMonitoringFrequencies";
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