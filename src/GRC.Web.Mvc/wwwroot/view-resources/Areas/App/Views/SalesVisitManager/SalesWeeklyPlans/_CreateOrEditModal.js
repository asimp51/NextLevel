(function () {
    $(function () {
        var _salesWeeklyPlansService = abp.services.app.salesWeeklyPlans;
        var _modalManager = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesVisitManager/SalesWeeklyPlans/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisitManager/SalesWeeklyPlans/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesWeeklyPlanModal'
        });

        var _$salesWeeklyPlanInformationForm = $('form[name=salesWeeklyPlanInformationForm]');

        function save() {
            if (!_$salesWeeklyPlanInformationForm.valid()) {
                return;
            }

            var salesWeeklyPlan = _$salesWeeklyPlanInformationForm.serializeFormToObject();

            abp.ui.setBusy(_$salesWeeklyPlanInformationForm);
            _salesWeeklyPlansService.createOrUpdateSalesWeeklyPlan(salesWeeklyPlan).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditSalesWeeklyPlanModalSaved');
            }).always(function () {
                abp.ui.clearBusy(_$salesWeeklyPlanInformationForm);
            });
        }

        $('#btnSave').click(function (e) {
            e.preventDefault();
            save();
        });

        _$salesWeeklyPlanInformationForm.find('input').on('keypress', function (e) {
            if (e.which === 13) {
                e.preventDefault();
                save();
            }
        });

        $('.modal').on('shown.bs.modal', function () {
            _$salesWeeklyPlanInformationForm.find('input[type=text]:first').focus();
        });

        // Initialize Select2 for Sales User dropdown
        $('#SalesWeeklyPlan_SalesUserId').select2({
            placeholder: app.localize('PleaseSelect'),
            allowClear: true
        });

        // Initialize date pickers
        $('.date-picker').datepicker({
            format: 'yyyy-mm-dd',
            autoclose: true
        });
    });
})();