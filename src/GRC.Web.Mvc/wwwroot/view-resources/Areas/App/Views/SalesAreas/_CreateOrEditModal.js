(function () {
    $(function () {
        var _salesAreasService = abp.services.app.salesAreas;
        var _modalManager = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesVisitManager/SalesAreas/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisitManager/SalesAreas/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesAreaModal'
        });

        var _$salesAreaInformationForm = $('form[name=salesAreaInformationForm]');

        function save() {
            if (!_$salesAreaInformationForm.valid()) {
                return;
            }

            var salesArea = _$salesAreaInformationForm.serializeFormToObject();

            abp.ui.setBusy(_$salesAreaInformationForm);
            _salesAreasService.createOrUpdateSalesArea(salesArea).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditSalesAreaModalSaved');
            }).always(function () {
                abp.ui.clearBusy(_$salesAreaInformationForm);
            });
        }

        $('#btnSave').click(function (e) {
            e.preventDefault();
            save();
        });

        _$salesAreaInformationForm.find('input').on('keypress', function (e) {
            if (e.which === 13) {
                e.preventDefault();
                save();
            }
        });

        $('.modal').on('shown.bs.modal', function () {
            _$salesAreaInformationForm.find('input[type=text]:first').focus();
        });
    });
})();