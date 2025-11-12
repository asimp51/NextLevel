ï»¿(function () {
    $(function () {
        var _todolistsService = abp.services.app.todolists;

        var _$todolistInformationForm = $('form[name=TodolistInformationsForm]');
        _$todolistInformationForm.validate();

		        var _TodolistuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_TodolistUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenUserLookupTableButton').click(function () {

            var todolist = _$todolistInformationForm.serializeFormToObject();

            _TodolistuserLookupTableModal.open({ id: todolist.assignedTo, displayName: todolist.userName }, function (data) {
                _$todolistInformationForm.find('input[name=userName]').val(data.displayName); 
                _$todolistInformationForm.find('input[name=assignedTo]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$todolistInformationForm.find('input[name=userName]').val(''); 
                _$todolistInformationForm.find('input[name=assignedTo]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$todolistInformationForm.valid()) {
                return;
            }
            if ($('#Todolist_AssignedTo').prop('required') && $('#Todolist_AssignedTo').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var todolist = _$todolistInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _todolistsService.createOrEdit(
				todolist
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTodolistModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$todolistInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Todolists";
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