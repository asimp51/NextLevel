ï»¿(function () {
    $(function () {
        var _userDesignationsService = abp.services.app.userDesignations;

        var _$userDesignationInformationForm = $('form[name=UserDesignationInformationsForm]');
        _$userDesignationInformationForm.validate();

		        var _UserDesignationltDesignationLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/UserDesignations/LTDesignationLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/UserDesignations/_UserDesignationLTDesignationLookupTableModal.js',
            modalClass: 'LTDesignationLookupTableModal'
        });        var _UserDesignationuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/UserDesignations/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/UserDesignations/_UserDesignationUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenLTDesignationLookupTableButton').click(function () {

            var userDesignation = _$userDesignationInformationForm.serializeFormToObject();

            _UserDesignationltDesignationLookupTableModal.open({ id: userDesignation.designationId, displayName: userDesignation.ltDesignationDesignationTitle }, function (data) {
                _$userDesignationInformationForm.find('input[name=ltDesignationDesignationTitle]').val(data.displayName); 
                _$userDesignationInformationForm.find('input[name=designationId]').val(data.id); 
            });
        });
		
		$('#ClearLTDesignationDesignationTitleButton').click(function () {
                _$userDesignationInformationForm.find('input[name=ltDesignationDesignationTitle]').val(''); 
                _$userDesignationInformationForm.find('input[name=designationId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var userDesignation = _$userDesignationInformationForm.serializeFormToObject();

            _UserDesignationuserLookupTableModal.open({ id: userDesignation.userId, displayName: userDesignation.userName }, function (data) {
                _$userDesignationInformationForm.find('input[name=userName]').val(data.displayName); 
                _$userDesignationInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$userDesignationInformationForm.find('input[name=userName]').val(''); 
                _$userDesignationInformationForm.find('input[name=userId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$userDesignationInformationForm.valid()) {
                return;
            }
            if ($('#UserDesignation_DesignationId').prop('required') && $('#UserDesignation_DesignationId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('LTDesignation')));
                return;
            }
            if ($('#UserDesignation_UserId').prop('required') && $('#UserDesignation_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var userDesignation = _$userDesignationInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _userDesignationsService.createOrEdit(
				userDesignation
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditUserDesignationModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$userDesignationInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/UserDesignations";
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