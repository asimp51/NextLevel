ï»¿(function () {
    $(function () {
        var _projectSubTypesService = abp.services.app.projectSubTypes;

        var _$projectSubTypeInformationForm = $('form[name=ProjectSubTypeInformationsForm]');
        _$projectSubTypeInformationForm.validate();

		        var _ProjectSubTypeprojectTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectSubTypes/ProjectTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectSubTypes/_ProjectSubTypeProjectTypeLookupTableModal.js',
            modalClass: 'ProjectTypeLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenProjectTypeLookupTableButton').click(function () {

            var projectSubType = _$projectSubTypeInformationForm.serializeFormToObject();

            _ProjectSubTypeprojectTypeLookupTableModal.open({ id: projectSubType.projectTypeId, displayName: projectSubType.projectTypeName }, function (data) {
                _$projectSubTypeInformationForm.find('input[name=projectTypeName]').val(data.displayName); 
                _$projectSubTypeInformationForm.find('input[name=projectTypeId]').val(data.id); 
            });
        });
		
		$('#ClearProjectTypeNameButton').click(function () {
                _$projectSubTypeInformationForm.find('input[name=projectTypeName]').val(''); 
                _$projectSubTypeInformationForm.find('input[name=projectTypeId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$projectSubTypeInformationForm.valid()) {
                return;
            }
            if ($('#ProjectSubType_ProjectTypeId').prop('required') && $('#ProjectSubType_ProjectTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ProjectType')));
                return;
            }

            var projectSubType = _$projectSubTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _projectSubTypesService.createOrEdit(
				projectSubType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditProjectSubTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$projectSubTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ProjectSubTypes";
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