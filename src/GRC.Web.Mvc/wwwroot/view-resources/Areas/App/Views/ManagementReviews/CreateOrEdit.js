(function () {
    $(function () {
        var _managementReviewsService = abp.services.app.managementReviews;

        var _$managementReviewInformationForm = $('form[name=ManagementReviewInformationsForm]');
        _$managementReviewInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$managementReviewInformationForm.valid()) {
                return;
            }

            var managementReview = _$managementReviewInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _managementReviewsService.createOrEdit(
				managementReview
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditManagementReviewModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$managementReviewInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ManagementReviews";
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