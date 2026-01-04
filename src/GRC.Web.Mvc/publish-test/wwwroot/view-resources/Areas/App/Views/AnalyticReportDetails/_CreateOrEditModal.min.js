(function ($) {
    app.modals.CreateOrEditAnalyticReportDetailModal = function () {

        var _analyticReportDetailsService = abp.services.app.analyticReportDetails;

        var _modalManager;
        var _$analyticReportDetailInformationForm = null;

		        var _AnalyticReportDetailanalyticReportLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticReportDetails/AnalyticReportLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticReportDetails/_AnalyticReportDetailAnalyticReportLookupTableModal.js',
            modalClass: 'AnalyticReportLookupTableModal'
        });        var _AnalyticReportDetailanayticsCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticReportDetails/AnayticsCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticReportDetails/_AnalyticReportDetailAnayticsCategoryLookupTableModal.js',
            modalClass: 'AnayticsCategoryLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$analyticReportDetailInformationForm = _modalManager.getModal().find('form[name=AnalyticReportDetailInformationsForm]');
            _$analyticReportDetailInformationForm.validate();
        };

		          $('#OpenAnalyticReportLookupTableButton').click(function () {

            var analyticReportDetail = _$analyticReportDetailInformationForm.serializeFormToObject();

            _AnalyticReportDetailanalyticReportLookupTableModal.open({ id: analyticReportDetail.analyticReportId, displayName: analyticReportDetail.analyticReportReportName }, function (data) {
                _$analyticReportDetailInformationForm.find('input[name=analyticReportReportName]').val(data.displayName); 
                _$analyticReportDetailInformationForm.find('input[name=analyticReportId]').val(data.id); 
            });
        });
		
		$('#ClearAnalyticReportReportNameButton').click(function () {
                _$analyticReportDetailInformationForm.find('input[name=analyticReportReportName]').val(''); 
                _$analyticReportDetailInformationForm.find('input[name=analyticReportId]').val(''); 
        });
		
        $('#OpenAnayticsCategoryLookupTableButton').click(function () {

            var analyticReportDetail = _$analyticReportDetailInformationForm.serializeFormToObject();

            _AnalyticReportDetailanayticsCategoryLookupTableModal.open({ id: analyticReportDetail.anayticsCategoryId, displayName: analyticReportDetail.anayticsCategoryDisplayName }, function (data) {
                _$analyticReportDetailInformationForm.find('input[name=anayticsCategoryDisplayName]').val(data.displayName); 
                _$analyticReportDetailInformationForm.find('input[name=anayticsCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearAnayticsCategoryDisplayNameButton').click(function () {
                _$analyticReportDetailInformationForm.find('input[name=anayticsCategoryDisplayName]').val(''); 
                _$analyticReportDetailInformationForm.find('input[name=anayticsCategoryId]').val(''); 
        });
		


        this.save = function () {
            if (!_$analyticReportDetailInformationForm.valid()) {
                return;
            }
            if ($('#AnalyticReportDetail_AnalyticReportId').prop('required') && $('#AnalyticReportDetail_AnalyticReportId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('AnalyticReport')));
                return;
            }
            if ($('#AnalyticReportDetail_AnayticsCategoryId').prop('required') && $('#AnalyticReportDetail_AnayticsCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('AnayticsCategory')));
                return;
            }

            var analyticReportDetail = _$analyticReportDetailInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _analyticReportDetailsService.createOrEdit(
				analyticReportDetail
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditAnalyticReportDetailModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);