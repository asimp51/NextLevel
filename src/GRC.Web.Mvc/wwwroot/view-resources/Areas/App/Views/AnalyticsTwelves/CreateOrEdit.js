(function () {
    $(function () {
        var _analyticsTwelvesService = abp.services.app.analyticsTwelves;

        var _$analyticsTwelveInformationForm = $('form[name=AnalyticsTwelveInformationsForm]');
        _$analyticsTwelveInformationForm.validate();

		        var _AnalyticsTwelveuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_AnalyticsTwelveUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _AnalyticsTwelveorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_AnalyticsTwelveOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });        var _AnalyticsTwelvehseSiteLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/HSESiteLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_AnalyticsTwelveHSESiteLookupTableModal.js',
            modalClass: 'HSESiteLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenUserLookupTableButton').click(function () {

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            _AnalyticsTwelveuserLookupTableModal.open({ id: analyticsTwelve.userId, displayName: analyticsTwelve.userName }, function (data) {
                _$analyticsTwelveInformationForm.find('input[name=userName]').val(data.displayName); 
                _$analyticsTwelveInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$analyticsTwelveInformationForm.find('input[name=userName]').val(''); 
                _$analyticsTwelveInformationForm.find('input[name=userId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            _AnalyticsTwelveorganizationUnitLookupTableModal.open({ id: analyticsTwelve.organizationUnitId, displayName: analyticsTwelve.organizationUnitDisplayName }, function (data) {
                _$analyticsTwelveInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$analyticsTwelveInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$analyticsTwelveInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$analyticsTwelveInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		
        $('#OpenHSESiteLookupTableButton').click(function () {

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            _AnalyticsTwelvehseSiteLookupTableModal.open({ id: analyticsTwelve.hseSiteId, displayName: analyticsTwelve.hseSiteSiteName }, function (data) {
                _$analyticsTwelveInformationForm.find('input[name=hseSiteSiteName]').val(data.displayName); 
                _$analyticsTwelveInformationForm.find('input[name=hseSiteId]').val(data.id); 
            });
        });
		
		$('#ClearHSESiteSiteNameButton').click(function () {
                _$analyticsTwelveInformationForm.find('input[name=hseSiteSiteName]').val(''); 
                _$analyticsTwelveInformationForm.find('input[name=hseSiteId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$analyticsTwelveInformationForm.valid()) {
                return;
            }
            if ($('#AnalyticsTwelve_UserId').prop('required') && $('#AnalyticsTwelve_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#AnalyticsTwelve_OrganizationUnitId').prop('required') && $('#AnalyticsTwelve_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#AnalyticsTwelve_HSESiteId').prop('required') && $('#AnalyticsTwelve_HSESiteId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('HSESite')));
                return;
            }

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _analyticsTwelvesService.createOrEdit(
				analyticsTwelve
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditAnalyticsTwelveModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$analyticsTwelveInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/AnalyticsTwelves";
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