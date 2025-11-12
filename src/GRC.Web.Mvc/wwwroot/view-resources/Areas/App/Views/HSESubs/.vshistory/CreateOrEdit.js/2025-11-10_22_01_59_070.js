ï»¿(function () {
    $(function () {
        var _hseSubsService = abp.services.app.hseSubs;

        var _$hseSubInformationForm = $('form[name=HSESubInformationsForm]');
        _$hseSubInformationForm.validate();

		        var _HSESubhseCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSESubs/HSECategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/HSESubs/_HSESubHSECategoryLookupTableModal.js',
            modalClass: 'HSECategoryLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenHSECategoryLookupTableButton').click(function () {

            var hseSub = _$hseSubInformationForm.serializeFormToObject();

            _HSESubhseCategoryLookupTableModal.open({ id: hseSub.hseCategoryId, displayName: hseSub.hseCategoryName }, function (data) {
                _$hseSubInformationForm.find('input[name=hseCategoryName]').val(data.displayName); 
                _$hseSubInformationForm.find('input[name=hseCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearHSECategoryNameButton').click(function () {
                _$hseSubInformationForm.find('input[name=hseCategoryName]').val(''); 
                _$hseSubInformationForm.find('input[name=hseCategoryId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$hseSubInformationForm.valid()) {
                return;
            }
            if ($('#HSESub_HSECategoryId').prop('required') && $('#HSESub_HSECategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('HSECategory')));
                return;
            }

            var hseSub = _$hseSubInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _hseSubsService.createOrEdit(
				hseSub
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditHSESubModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$hseSubInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/HSESubs";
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