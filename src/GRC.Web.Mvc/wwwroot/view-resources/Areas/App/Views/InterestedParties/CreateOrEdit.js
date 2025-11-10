ï»¿(function () {
    $(function () {
        var _interestedPartiesService = abp.services.app.interestedParties;

        var _$interestedPartyInformationForm = $('form[name=InterestedPartyInformationsForm]');
        _$interestedPartyInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$interestedPartyInformationForm.valid()) {
                return;
            }

            var interestedParty = _$interestedPartyInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _interestedPartiesService.createOrEdit(
				interestedParty
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditInterestedPartyModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$interestedPartyInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/InterestedParties";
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