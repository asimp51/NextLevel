ï»¿(function () {
    $(function () {
        var _tblHSEEmergencyContactListsService = abp.services.app.tblHSEEmergencyContactLists;

        var _$tblHSEEmergencyContactListInformationForm = $('form[name=TblHSEEmergencyContactListInformationsForm]');
        _$tblHSEEmergencyContactListInformationForm.validate();

		        var _TblHSEEmergencyContactListtblHSEEmergencyTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEmergencyContactLists/TblHSEEmergencyTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblHSEEmergencyContactLists/_TblHSEEmergencyContactListTblHSEEmergencyTypeLookupTableModal.js',
            modalClass: 'TblHSEEmergencyTypeLookupTableModal'
        });        var _TblHSEEmergencyContactListtblHSEEmergencyContactCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEmergencyContactLists/TblHSEEmergencyContactCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblHSEEmergencyContactLists/_TblHSEEmergencyContactListTblHSEEmergencyContactCategoryLookupTableModal.js',
            modalClass: 'TblHSEEmergencyContactCategoryLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenTblHSEEmergencyTypeLookupTableButton').click(function () {

            var tblHSEEmergencyContactList = _$tblHSEEmergencyContactListInformationForm.serializeFormToObject();

            _TblHSEEmergencyContactListtblHSEEmergencyTypeLookupTableModal.open({ id: tblHSEEmergencyContactList.emergencyTypeId, displayName: tblHSEEmergencyContactList.tblHSEEmergencyTypeEmergencyTypeName }, function (data) {
                _$tblHSEEmergencyContactListInformationForm.find('input[name=tblHSEEmergencyTypeEmergencyTypeName]').val(data.displayName); 
                _$tblHSEEmergencyContactListInformationForm.find('input[name=emergencyTypeId]').val(data.id); 
            });
        });
		
		$('#ClearTblHSEEmergencyTypeEmergencyTypeNameButton').click(function () {
                _$tblHSEEmergencyContactListInformationForm.find('input[name=tblHSEEmergencyTypeEmergencyTypeName]').val(''); 
                _$tblHSEEmergencyContactListInformationForm.find('input[name=emergencyTypeId]').val(''); 
        });
		
        $('#OpenTblHSEEmergencyContactCategoryLookupTableButton').click(function () {

            var tblHSEEmergencyContactList = _$tblHSEEmergencyContactListInformationForm.serializeFormToObject();

            _TblHSEEmergencyContactListtblHSEEmergencyContactCategoryLookupTableModal.open({ id: tblHSEEmergencyContactList.emergencyContactCategoryId, displayName: tblHSEEmergencyContactList.tblHSEEmergencyContactCategoryEmergencyContactCategoryName }, function (data) {
                _$tblHSEEmergencyContactListInformationForm.find('input[name=tblHSEEmergencyContactCategoryEmergencyContactCategoryName]').val(data.displayName); 
                _$tblHSEEmergencyContactListInformationForm.find('input[name=emergencyContactCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearTblHSEEmergencyContactCategoryEmergencyContactCategoryNameButton').click(function () {
                _$tblHSEEmergencyContactListInformationForm.find('input[name=tblHSEEmergencyContactCategoryEmergencyContactCategoryName]').val(''); 
                _$tblHSEEmergencyContactListInformationForm.find('input[name=emergencyContactCategoryId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$tblHSEEmergencyContactListInformationForm.valid()) {
                return;
            }
            if ($('#TblHSEEmergencyContactList_EmergencyTypeId').prop('required') && $('#TblHSEEmergencyContactList_EmergencyTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblHSEEmergencyType')));
                return;
            }
            if ($('#TblHSEEmergencyContactList_EmergencyContactCategoryId').prop('required') && $('#TblHSEEmergencyContactList_EmergencyContactCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblHSEEmergencyContactCategory')));
                return;
            }

            var tblHSEEmergencyContactList = _$tblHSEEmergencyContactListInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEEmergencyContactListsService.createOrEdit(
				tblHSEEmergencyContactList
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEEmergencyContactListModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEEmergencyContactListInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEEmergencyContactLists";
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