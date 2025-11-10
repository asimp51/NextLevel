ï»¿(function () {
    $(function () {
        var _tblITAssetSubCategoriesService = abp.services.app.tblITAssetSubCategories;

        var _$tblITAssetSubCategoryInformationForm = $('form[name=TblITAssetSubCategoryInformationsForm]');
        _$tblITAssetSubCategoryInformationForm.validate();

		        var _TblITAssetSubCategorytblAssetCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblITAssetSubCategories/TblAssetCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblITAssetSubCategories/_TblITAssetSubCategoryTblAssetCategoryLookupTableModal.js',
            modalClass: 'TblAssetCategoryLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenTblAssetCategoryLookupTableButton').click(function () {

            var tblITAssetSubCategory = _$tblITAssetSubCategoryInformationForm.serializeFormToObject();

            _TblITAssetSubCategorytblAssetCategoryLookupTableModal.open({ id: tblITAssetSubCategory.assetCategoryId, displayName: tblITAssetSubCategory.tblAssetCategoryAssetCategory }, function (data) {
                _$tblITAssetSubCategoryInformationForm.find('input[name=tblAssetCategoryAssetCategory]').val(data.displayName); 
                _$tblITAssetSubCategoryInformationForm.find('input[name=assetCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearTblAssetCategoryAssetCategoryButton').click(function () {
                _$tblITAssetSubCategoryInformationForm.find('input[name=tblAssetCategoryAssetCategory]').val(''); 
                _$tblITAssetSubCategoryInformationForm.find('input[name=assetCategoryId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$tblITAssetSubCategoryInformationForm.valid()) {
                return;
            }
            if ($('#TblITAssetSubCategory_AssetCategoryId').prop('required') && $('#TblITAssetSubCategory_AssetCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblAssetCategory')));
                return;
            }

            var tblITAssetSubCategory = _$tblITAssetSubCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblITAssetSubCategoriesService.createOrEdit(
				tblITAssetSubCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblITAssetSubCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblITAssetSubCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblITAssetSubCategories";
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