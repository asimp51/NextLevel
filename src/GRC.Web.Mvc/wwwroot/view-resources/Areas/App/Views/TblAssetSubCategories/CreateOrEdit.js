ï»¿(function () {
    $(function () {
        var _tblAssetSubCategoriesService = abp.services.app.tblAssetSubCategories;

        var _$tblAssetSubCategoryInformationForm = $('form[name=TblAssetSubCategoryInformationsForm]');
        _$tblAssetSubCategoryInformationForm.validate();

		        var _TblAssetSubCategorytblAssetCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblAssetSubCategories/TblAssetCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblAssetSubCategories/_TblAssetSubCategoryTblAssetCategoryLookupTableModal.js',
            modalClass: 'TblAssetCategoryLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenTblAssetCategoryLookupTableButton').click(function () {

            var tblAssetSubCategory = _$tblAssetSubCategoryInformationForm.serializeFormToObject();

            _TblAssetSubCategorytblAssetCategoryLookupTableModal.open({ id: tblAssetSubCategory.tblAssetCategoryId, displayName: tblAssetSubCategory.tblAssetCategoryAssetCategory }, function (data) {
                _$tblAssetSubCategoryInformationForm.find('input[name=tblAssetCategoryAssetCategory]').val(data.displayName); 
                _$tblAssetSubCategoryInformationForm.find('input[name=tblAssetCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearTblAssetCategoryAssetCategoryButton').click(function () {
                _$tblAssetSubCategoryInformationForm.find('input[name=tblAssetCategoryAssetCategory]').val(''); 
                _$tblAssetSubCategoryInformationForm.find('input[name=tblAssetCategoryId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$tblAssetSubCategoryInformationForm.valid()) {
                return;
            }
            if ($('#TblAssetSubCategory_TblAssetCategoryId').prop('required') && $('#TblAssetSubCategory_TblAssetCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblAssetCategory')));
                return;
            }

            var tblAssetSubCategory = _$tblAssetSubCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblAssetSubCategoriesService.createOrEdit(
				tblAssetSubCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblAssetSubCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblAssetSubCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblAssetSubCategories";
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