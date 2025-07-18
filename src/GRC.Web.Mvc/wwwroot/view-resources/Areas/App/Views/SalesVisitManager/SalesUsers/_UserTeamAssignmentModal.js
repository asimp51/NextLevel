(function () {
    $(function () {
        var _salesUsersService = abp.services.app.salesUsers;
        var _modalManager = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesVisitManager/SalesUsers/UserTeamAssignmentModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisitManager/SalesUsers/_UserTeamAssignmentModal.js',
            modalClass: 'UserTeamAssignmentModal'
        });

        var _$userTeamAssignmentForm = $('form[name=userTeamAssignmentForm]');

        function save() {
            if (!_$userTeamAssignmentForm.valid()) {
                return;
            }

            var assignment = _$userTeamAssignmentForm.serializeFormToObject();

            abp.ui.setBusy(_$userTeamAssignmentForm);
            _salesUsersService.updateUserTeamAssignment(assignment).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.userTeamAssignmentModalSaved');
            }).always(function () {
                abp.ui.clearBusy(_$userTeamAssignmentForm);
            });
        }

        $('#btnSave').click(function (e) {
            e.preventDefault();
            save();
        });

        // Initialize Select2 dropdowns
        $('#SalesTeamId').select2({
            placeholder: app.localize('PleaseSelect'),
            allowClear: true
        });

        $('#SalesAreaId').select2({
            placeholder: app.localize('PleaseSelect'),
            allowClear: true
        });

        $('.modal').on('shown.bs.modal', function () {
            $('#SalesTeamId').focus();
        });
    });
})();