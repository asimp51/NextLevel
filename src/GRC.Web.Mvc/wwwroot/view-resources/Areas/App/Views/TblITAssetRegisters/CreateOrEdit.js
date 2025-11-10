ï»¿(function () {
    $(function () {
        var _tblITAssetRegistersService = abp.services.app.tblITAssetRegisters;

        var _$tblITAssetRegisterInformationForm = $('form[name=TblITAssetRegisterInformationsForm]');
        _$tblITAssetRegisterInformationForm.validate();

		        var _TblITAssetRegistertblITAssetCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblITAssetRegisters/TblITAssetCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblITAssetRegisters/_TblITAssetRegisterTblITAssetCategoryLookupTableModal.js',
            modalClass: 'TblITAssetCategoryLookupTableModal'
        });        var _TblITAssetRegistertblITAssetSubCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblITAssetRegisters/TblITAssetSubCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblITAssetRegisters/_TblITAssetRegisterTblITAssetSubCategoryLookupTableModal.js',
            modalClass: 'TblITAssetSubCategoryLookupTableModal'
        });        var _TblITAssetRegisteruserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblITAssetRegisters/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblITAssetRegisters/_TblITAssetRegisterUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenTblITAssetCategoryLookupTableButton').click(function () {

            var tblITAssetRegister = _$tblITAssetRegisterInformationForm.serializeFormToObject();

            _TblITAssetRegistertblITAssetCategoryLookupTableModal.open({ id: tblITAssetRegister.assetCategoryId, displayName: tblITAssetRegister.tblITAssetCategoryAssetCategory }, function (data) {
                _$tblITAssetRegisterInformationForm.find('input[name=tblITAssetCategoryAssetCategory]').val(data.displayName); 
                _$tblITAssetRegisterInformationForm.find('input[name=assetCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearTblITAssetCategoryAssetCategoryButton').click(function () {
                _$tblITAssetRegisterInformationForm.find('input[name=tblITAssetCategoryAssetCategory]').val(''); 
                _$tblITAssetRegisterInformationForm.find('input[name=assetCategoryId]').val(''); 
        });
		
        $('#OpenTblITAssetSubCategoryLookupTableButton').click(function () {

            var tblITAssetRegister = _$tblITAssetRegisterInformationForm.serializeFormToObject();

            _TblITAssetRegistertblITAssetSubCategoryLookupTableModal.open({ id: tblITAssetRegister.assetSubCategoryId, displayName: tblITAssetRegister.tblITAssetSubCategoryAssetSubCategoryName }, function (data) {
                _$tblITAssetRegisterInformationForm.find('input[name=tblITAssetSubCategoryAssetSubCategoryName]').val(data.displayName); 
                _$tblITAssetRegisterInformationForm.find('input[name=assetSubCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearTblITAssetSubCategoryAssetSubCategoryNameButton').click(function () {
                _$tblITAssetRegisterInformationForm.find('input[name=tblITAssetSubCategoryAssetSubCategoryName]').val(''); 
                _$tblITAssetRegisterInformationForm.find('input[name=assetSubCategoryId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var tblITAssetRegister = _$tblITAssetRegisterInformationForm.serializeFormToObject();

            _TblITAssetRegisteruserLookupTableModal.open({ id: tblITAssetRegister.assetOwnerId, displayName: tblITAssetRegister.userName }, function (data) {
                _$tblITAssetRegisterInformationForm.find('input[name=userName]').val(data.displayName); 
                _$tblITAssetRegisterInformationForm.find('input[name=assetOwnerId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$tblITAssetRegisterInformationForm.find('input[name=userName]').val(''); 
                _$tblITAssetRegisterInformationForm.find('input[name=assetOwnerId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$tblITAssetRegisterInformationForm.valid()) {
                return;
            }
            if ($('#TblITAssetRegister_AssetCategoryId').prop('required') && $('#TblITAssetRegister_AssetCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblITAssetCategory')));
                return;
            }
            if ($('#TblITAssetRegister_AssetSubCategoryId').prop('required') && $('#TblITAssetRegister_AssetSubCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblITAssetSubCategory')));
                return;
            }
            if ($('#TblITAssetRegister_AssetOwnerId').prop('required') && $('#TblITAssetRegister_AssetOwnerId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var tblITAssetRegister = _$tblITAssetRegisterInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblITAssetRegistersService.createOrEdit(
				tblITAssetRegister
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblITAssetRegisterModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblITAssetRegisterInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblITAssetRegisters";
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