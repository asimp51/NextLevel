(function () {
    $(function () {
        var _salesServicesService = abp.services.app.salesServices;
        var _modalManager = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesVisitManager/SalesServices/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisitManager/SalesServices/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesServiceModal'
        });

        var _$salesServiceInformationForm = $('form[name=salesServiceInformationForm]');

        function save() {
            if (!_$salesServiceInformationForm.valid()) {
                return;
            }

            var salesService = _$salesServiceInformationForm.serializeFormToObject();

            abp.ui.setBusy(_$salesServiceInformationForm);
            _salesServicesService.createOrUpdateSalesService(salesService).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditSalesServiceModalSaved');
            }).always(function () {
                abp.ui.clearBusy(_$salesServiceInformationForm);
            });
        }

        $('#btnSave').click(function (e) {
            e.preventDefault();
            save();
        });

        _$salesServiceInformationForm.find('input').on('keypress', function (e) {
            if (e.which === 13) {
                e.preventDefault();
                save();
            }
        });

        $('.modal').on('shown.bs.modal', function () {
            _$salesServiceInformationForm.find('input[type=text]:first').focus();
        });
    });
})();