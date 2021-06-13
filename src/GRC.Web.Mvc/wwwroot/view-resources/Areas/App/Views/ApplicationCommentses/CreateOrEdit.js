(function () {
    $(function () {
        var _applicationCommentsesService = abp.services.app.applicationCommentses;

        var _$applicationCommentsInformationForm = $('form[name=ApplicationCommentsInformationsForm]');
        _$applicationCommentsInformationForm.validate();

		        var _ApplicationCommentsuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ApplicationCommentses/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ApplicationCommentses/_ApplicationCommentsUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenUserLookupTableButton').click(function () {

            var applicationComments = _$applicationCommentsInformationForm.serializeFormToObject();

            _ApplicationCommentsuserLookupTableModal.open({ id: applicationComments.userId, displayName: applicationComments.userName }, function (data) {
                _$applicationCommentsInformationForm.find('input[name=userName]').val(data.displayName); 
                _$applicationCommentsInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$applicationCommentsInformationForm.find('input[name=userName]').val(''); 
                _$applicationCommentsInformationForm.find('input[name=userId]').val(''); 
        });
		
        $('#OpenUser2LookupTableButton').click(function () {

            var applicationComments = _$applicationCommentsInformationForm.serializeFormToObject();

            _ApplicationCommentsuserLookupTableModal.open({ id: applicationComments.targetUserId, displayName: applicationComments.userName2 }, function (data) {
                _$applicationCommentsInformationForm.find('input[name=userName2]').val(data.displayName); 
                _$applicationCommentsInformationForm.find('input[name=targetUserId]').val(data.id); 
            });
        });
		
		$('#ClearUserName2Button').click(function () {
                _$applicationCommentsInformationForm.find('input[name=userName2]').val(''); 
                _$applicationCommentsInformationForm.find('input[name=targetUserId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$applicationCommentsInformationForm.valid()) {
                return;
            }
            if ($('#ApplicationComments_UserId').prop('required') && $('#ApplicationComments_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#ApplicationComments_TargetUserId').prop('required') && $('#ApplicationComments_TargetUserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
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