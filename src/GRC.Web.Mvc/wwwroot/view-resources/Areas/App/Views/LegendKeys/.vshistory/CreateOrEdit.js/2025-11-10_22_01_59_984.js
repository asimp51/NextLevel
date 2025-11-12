ï»¿(function () {
    $(function () {
        var _legendKeysService = abp.services.app.legendKeys;

        var _$legendKeyInformationForm = $('form[name=LegendKeyInformationsForm]');
        _$legendKeyInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$legendKeyInformationForm.valid()) {
                return;
            }

            var legendKey = _$legendKeyInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _legendKeysService.createOrEdit(
				legendKey
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditLegendKeyModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$legendKeyInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/LegendKeys";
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