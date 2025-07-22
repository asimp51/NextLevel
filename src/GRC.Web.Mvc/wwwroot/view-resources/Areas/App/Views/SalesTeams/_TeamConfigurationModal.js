(function () {
    $(function () {
        var _salesTeamsService = abp.services.app.salesTeams;
        var _salesUsersService = abp.services.app.salesUsers;
        var _modalManager = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesVisitManager/SalesTeams/TeamConfigurationModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisitManager/SalesTeams/_TeamConfigurationModal.js',
            modalClass: 'TeamConfigurationModal'
        });

        var _$teamConfigurationForm = $('form[name=teamConfigurationForm]');

        function save() {
            if (!_$teamConfigurationForm.valid()) {
                return;
            }

            var teamConfig = _$teamConfigurationForm.serializeFormToObject();

            abp.ui.setBusy(_$teamConfigurationForm);
            _salesTeamsService.updateTeamConfiguration(teamConfig).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.teamConfigurationModalSaved');
            }).always(function () {
                abp.ui.clearBusy(_$teamConfigurationForm);
            });
        }

        function addMember() {
            var memberId = $('#NewMemberId').val();
            var teamId = $('input[name=teamId]').val();
            
            if (!memberId) {
                abp.notify.warn(app.localize('PleaseSelectUser'));
                return;
            }

            abp.ui.setBusy($('#btnAddMember'));
            _salesUsersService.addUserToTeam({
                userId: memberId,
                teamId: teamId
            }).done(function () {
                abp.notify.info(app.localize('MemberAddedSuccessfully'));
                // Refresh the modal content
                window.location.reload();
            }).always(function () {
                abp.ui.clearBusy($('#btnAddMember'));
            });
        }

        window.editMember = function (userId) {
            // Open user team assignment modal
            var _createOrEditModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/SalesVisitManager/SalesUsers/UserTeamAssignmentModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisitManager/SalesUsers/_UserTeamAssignmentModal.js',
                modalClass: 'UserTeamAssignmentModal'
            });

            _createOrEditModal.open({ id: userId });
        };

        window.removeMember = function (userId) {
            abp.message.confirm(
                app.localize('RemoveMemberConfirmation'),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        var teamId = $('input[name=teamId]').val();
                        _salesUsersService.removeUserFromTeam({
                            userId: userId,
                            teamId: teamId
                        }).done(function () {
                            abp.notify.info(app.localize('MemberRemovedSuccessfully'));
                            // Refresh the modal content
                            window.location.reload();
                        });
                    }
                }
            );
        };

        $('#btnSave').click(function (e) {
            e.preventDefault();
            save();
        });

        $('#btnAddMember').click(function (e) {
            e.preventDefault();
            addMember();
        });

        // Initialize Select2 dropdowns
        $('#ManagerId').select2({
            placeholder: app.localize('PleaseSelect'),
            allowClear: true
        });

        $('#NewMemberId').select2({
            placeholder: app.localize('SelectUser'),
            allowClear: true
        });

        $('.modal').on('shown.bs.modal', function () {
            $('#ManagerId').focus();
        });
    });
})();