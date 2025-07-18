(function () {
    $(function () {
        var _salesCompanyTypesService = abp.services.app.salesCompanyTypes;
        var _modalManager = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesVisitManager/SalesCompanyTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisitManager/SalesCompanyTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesCompanyTypeModal'
        });

        var _$salesCompanyTypeInformationForm = $('form[name=salesCompanyTypeInformationForm]');

        function save() {
            if (!_$salesCompanyTypeInformationForm.valid()) {
                return;
            }

            var salesCompanyType = _$salesCompanyTypeInformationForm.serializeFormToObject();

            abp.ui.setBusy(_$salesCompanyTypeInformationForm);
            _salesCompanyTypesService.createOrUpdateSalesCompanyType(salesCompanyType).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditSalesCompanyTypeModalSaved');
            }).always(function () {
                abp.ui.clearBusy(_$salesCompanyTypeInformationForm);
            });
        }

        $('#btnSave').click(function (e) {
            e.preventDefault();
            save();
        });

        _$salesCompanyTypeInformationForm.find('input').on('keypress', function (e) {
            if (e.which === 13) {
                e.preventDefault();
                save();
            }
        });

        $('.modal').on('shown.bs.modal', function () {
            _$salesCompanyTypeInformationForm.find('input[type=text]:first').focus();
        });
    });
})();