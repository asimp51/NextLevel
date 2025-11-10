ï»¿(function () {
    $(function () {
        var _projectResourcesService = abp.services.app.projectResources;

        var _$projectResourceInformationForm = $('form[name=ProjectResourceInformationsForm]');
        _$projectResourceInformationForm.validate();

		        var _ProjectResourceimprovementProjectLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectResources/ImprovementProjectLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectResources/_ProjectResourceImprovementProjectLookupTableModal.js',
            modalClass: 'ImprovementProjectLookupTableModal'
        });        var _ProjectResourcerequiredResouseLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectResources/RequiredResouseLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectResources/_ProjectResourceRequiredResouseLookupTableModal.js',
            modalClass: 'RequiredResouseLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenImprovementProjectLookupTableButton').click(function () {

            var projectResource = _$projectResourceInformationForm.serializeFormToObject();

            _ProjectResourceimprovementProjectLookupTableModal.open({ id: projectResource.improvementProjectId, displayName: projectResource.improvementProjectTitle }, function (data) {
                _$projectResourceInformationForm.find('input[name=improvementProjectTitle]').val(data.displayName); 
                _$projectResourceInformationForm.find('input[name=improvementProjectId]').val(data.id); 
            });
        });
		
		$('#ClearImprovementProjectTitleButton').click(function () {
                _$projectResourceInformationForm.find('input[name=improvementProjectTitle]').val(''); 
                _$projectResourceInformationForm.find('input[name=improvementProjectId]').val(''); 
        });
		
        $('#OpenRequiredResouseLookupTableButton').click(function () {

            var projectResource = _$projectResourceInformationForm.serializeFormToObject();

            _ProjectResourcerequiredResouseLookupTableModal.open({ id: projectResource.requiredResouseId, displayName: projectResource.requiredResouseTitle }, function (data) {
                _$projectResourceInformationForm.find('input[name=requiredResouseTitle]').val(data.displayName); 
                _$projectResourceInformationForm.find('input[name=requiredResouseId]').val(data.id); 
            });
        });
		
		$('#ClearRequiredResouseTitleButton').click(function () {
                _$projectResourceInformationForm.find('input[name=requiredResouseTitle]').val(''); 
                _$projectResourceInformationForm.find('input[name=requiredResouseId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$projectResourceInformationForm.valid()) {
                return;
            }
            if ($('#ProjectResource_ImprovementProjectId').prop('required') && $('#ProjectResource_ImprovementProjectId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ImprovementProject')));
                return;
            }
            if ($('#ProjectResource_RequiredResouseId').prop('required') && $('#ProjectResource_RequiredResouseId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RequiredResouse')));
                return;
            }

            var projectResource = _$projectResourceInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _projectResourcesService.createOrEdit(
				projectResource
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditProjectResourceModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$projectResourceInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ProjectResources";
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