(function () {
    $(function () {
        var _documentManagementsService = abp.services.app.documentManagements;

        var _$documentManagementInformationForm = $('form[name=DocumentManagementInformationsForm]');
        _$documentManagementInformationForm.validate();

		        var _DocumentManagementdisposalMethodLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/DisposalMethodLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementDisposalMethodLookupTableModal.js',
            modalClass: 'DisposalMethodLookupTableModal'
        });        var _DocumentManagementdocumentTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/DocumentTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementDocumentTypeLookupTableModal.js',
            modalClass: 'DocumentTypeLookupTableModal'
        });        var _DocumentManagementdocumentCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/DocumentCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementDocumentCategoryLookupTableModal.js',
            modalClass: 'DocumentCategoryLookupTableModal'
        });        var _DocumentManagementorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });        var _DocumentManagementuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenDisposalMethodLookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementdisposalMethodLookupTableModal.open({ id: documentManagement.disposalMethodId, displayName: documentManagement.disposalMethodDisposalMethodName }, function (data) {
                _$documentManagementInformationForm.find('input[name=disposalMethodDisposalMethodName]').val(data.displayName); 
                _$documentManagementInformationForm.find('input[name=disposalMethodId]').val(data.id); 
            });
        });
		
		$('#ClearDisposalMethodDisposalMethodNameButton').click(function () {
                _$documentManagementInformationForm.find('input[name=disposalMethodDisposalMethodName]').val(''); 
                _$documentManagementInformationForm.find('input[name=disposalMethodId]').val(''); 
        });
		
        $('#OpenDocumentTypeLookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementdocumentTypeLookupTableModal.open({ id: documentManagement.documentTypeId, displayName: documentManagement.documentTypeDocumentTypeName }, function (data) {
                _$documentManagementInformationForm.find('input[name=documentTypeDocumentTypeName]').val(data.displayName); 
                _$documentManagementInformationForm.find('input[name=documentTypeId]').val(data.id); 
            });
        });
		
		$('#ClearDocumentTypeDocumentTypeNameButton').click(function () {
                _$documentManagementInformationForm.find('input[name=documentTypeDocumentTypeName]').val(''); 
                _$documentManagementInformationForm.find('input[name=documentTypeId]').val(''); 
        });
		
        $('#OpenDocumentCategoryLookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementdocumentCategoryLookupTableModal.open({ id: documentManagement.documentCategoryId, displayName: documentManagement.documentCategoryDocumentCategoryName }, function (data) {
                _$documentManagementInformationForm.find('input[name=documentCategoryDocumentCategoryName]').val(data.displayName); 
                _$documentManagementInformationForm.find('input[name=documentCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearDocumentCategoryDocumentCategoryNameButton').click(function () {
                _$documentManagementInformationForm.find('input[name=documentCategoryDocumentCategoryName]').val(''); 
                _$documentManagementInformationForm.find('input[name=documentCategoryId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementorganizationUnitLookupTableModal.open({ id: documentManagement.departmentId, displayName: documentManagement.organizationUnitDisplayName }, function (data) {
                _$documentManagementInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$documentManagementInformationForm.find('input[name=departmentId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$documentManagementInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$documentManagementInformationForm.find('input[name=departmentId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementuserLookupTableModal.open({ id: documentManagement.author, displayName: documentManagement.userName }, function (data) {
                _$documentManagementInformationForm.find('input[name=userName]').val(data.displayName); 
                _$documentManagementInformationForm.find('input[name=author]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$documentManagementInformationForm.find('input[name=userName]').val(''); 
                _$documentManagementInformationForm.find('input[name=author]').val(''); 
        });
		
        $('#OpenUser2LookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementuserLookupTableModal.open({ id: documentManagement.approver, displayName: documentManagement.userName2 }, function (data) {
                _$documentManagementInformationForm.find('input[name=userName2]').val(data.displayName); 
                _$documentManagementInformationForm.find('input[name=approver]').val(data.id); 
            });
        });
		
		$('#ClearUserName2Button').click(function () {
                _$documentManagementInformationForm.find('input[name=userName2]').val(''); 
                _$documentManagementInformationForm.find('input[name=approver]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$documentManagementInformationForm.valid()) {
                return;
            }
            if ($('#DocumentManagement_DisposalMethodId').prop('required') && $('#DocumentManagement_DisposalMethodId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('DisposalMethod')));
                return;
            }
            if ($('#DocumentManagement_DocumentTypeId').prop('required') && $('#DocumentManagement_DocumentTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('DocumentType')));
                return;
            }
            if ($('#DocumentManagement_DocumentCategoryId').prop('required') && $('#DocumentManagement_DocumentCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('DocumentCategory')));
                return;
            }
            if ($('#DocumentManagement_DepartmentId').prop('required') && $('#DocumentManagement_DepartmentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#DocumentManagement_Author').prop('required') && $('#DocumentManagement_Author').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#DocumentManagement_Approver').prop('required') && $('#DocumentManagement_Approver').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _documentManagementsService.createOrEdit(
				documentManagement
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$documentManagementInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/DocumentManagements";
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