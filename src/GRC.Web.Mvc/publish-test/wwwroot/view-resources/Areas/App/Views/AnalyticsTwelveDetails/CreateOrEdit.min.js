(function () {
    $(function () {
        var _analyticsTwelveDetailsService = abp.services.app.analyticsTwelveDetails;

        var _$analyticsTwelveDetailInformationForm = $('form[name=AnalyticsTwelveDetailInformationsForm]');
        _$analyticsTwelveDetailInformationForm.validate();

		        var _AnalyticsTwelveDetailanalyticsTwelveLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelveDetails/AnalyticsTwelveLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelveDetails/_AnalyticsTwelveDetailAnalyticsTwelveLookupTableModal.js',
            modalClass: 'AnalyticsTwelveLookupTableModal'
        });        var _AnalyticsTwelveDetailanayticsCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelveDetails/AnayticsCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelveDetails/_AnalyticsTwelveDetailAnayticsCategoryLookupTableModal.js',
            modalClass: 'AnayticsCategoryLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenAnalyticsTwelveLookupTableButton').click(function () {

            var analyticsTwelveDetail = _$analyticsTwelveDetailInformationForm.serializeFormToObject();

            _AnalyticsTwelveDetailanalyticsTwelveLookupTableModal.open({ id: analyticsTwelveDetail.analyticsTwelveId, displayName: analyticsTwelveDetail.analyticsTwelveTitle }, function (data) {
                _$analyticsTwelveDetailInformationForm.find('input[name=analyticsTwelveTitle]').val(data.displayName); 
                _$analyticsTwelveDetailInformationForm.find('input[name=analyticsTwelveId]').val(data.id); 
            });
        });
		
		$('#ClearAnalyticsTwelveTitleButton').click(function () {
                _$analyticsTwelveDetailInformationForm.find('input[name=analyticsTwelveTitle]').val(''); 
                _$analyticsTwelveDetailInformationForm.find('input[name=analyticsTwelveId]').val(''); 
        });
		
        $('#OpenAnayticsCategoryLookupTableButton').click(function () {

            var analyticsTwelveDetail = _$analyticsTwelveDetailInformationForm.serializeFormToObject();

            _AnalyticsTwelveDetailanayticsCategoryLookupTableModal.open({ id: analyticsTwelveDetail.anayticsCategoryId, displayName: analyticsTwelveDetail.anayticsCategoryDisplayName }, function (data) {
                _$analyticsTwelveDetailInformationForm.find('input[name=anayticsCategoryDisplayName]').val(data.displayName); 
                _$analyticsTwelveDetailInformationForm.find('input[name=anayticsCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearAnayticsCategoryDisplayNameButton').click(function () {
                _$analyticsTwelveDetailInformationForm.find('input[name=anayticsCategoryDisplayName]').val(''); 
                _$analyticsTwelveDetailInformationForm.find('input[name=anayticsCategoryId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$analyticsTwelveDetailInformationForm.valid()) {
                return;
            }
            if ($('#AnalyticsTwelveDetail_AnalyticsTwelveId').prop('required') && $('#AnalyticsTwelveDetail_AnalyticsTwelveId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('AnalyticsTwelve')));
                return;
            }
            if ($('#AnalyticsTwelveDetail_AnayticsCategoryId').prop('required') && $('#AnalyticsTwelveDetail_AnayticsCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('AnayticsCategory')));
                return;
            }

            var analyticsTwelveDetail = _$analyticsTwelveDetailInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _analyticsTwelveDetailsService.createOrEdit(
				analyticsTwelveDetail
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditAnalyticsTwelveDetailModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$analyticsTwelveDetailInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/AnalyticsTwelveDetails";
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