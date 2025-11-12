ï»¿(function () {
    $(function () {
        var _interestedPartyIssuesService = abp.services.app.interestedPartyIssues;

        var _$interestedPartyIssueInformationForm = $('form[name=InterestedPartyIssueInformationsForm]');
        _$interestedPartyIssueInformationForm.validate();

        var _InterestedPartyIssueinterestedPartyLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InterestedPartyIssues/InterestedPartyLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InterestedPartyIssues/_InterestedPartyIssueInterestedPartyLookupTableModal.js',
            modalClass: 'InterestedPartyLookupTableModal'
        });

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var $repeater = $('.repeater').repeater({
            //repeaters: [{
            //    selector: '.inner-repeater',
            //    show: function () {

            //        $(this).slideDown();
            //    },

            //    hide: function (deleteElement) {
            //        abp.message.confirm(
            //            'Are you sure you want to delete this element?',
            //            function (isConfirmed) {
            //                if (isConfirmed) {
            //                    $(this).slideUp(deleteElement);
            //                }
            //            }
            //        );
            //        //if (confirm('Are you sure you want to delete this element?')) {
            //        //    $(this).slideUp(deleteElement);
            //        //}
            //    },
            //}],
            show: function () {

                $(this).slideDown();
            },

            hide: function (deleteElement) {
                abp.message.confirm(
                    app.localize('Are you sure you want to delete this element?'),
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            $(this).slideUp(deleteElement);

                            //_organizationUnitService.deleteOrganizationUnit({
                            //    id: node.id
                            //}).done(function () {
                            //    abp.notify.success(app.localize('SuccessfullyDeleted'));
                            //    instance.delete_node(node);
                            //    organizationTree.refreshUnitCount();
                            //}).fail(function (err) {
                            //    setTimeout(function () { abp.message.error(err.message); }, 500);
                            //});
                        }
                    }
                );
                //if (confirm('Are you sure you want to delete this element?')) {
                //    $(this).slideUp(deleteElement);
                //}
            }
        });

        $('#OpenInterestedPartyLookupTableButton').click(function () {

            var interestedPartyIssue = _$interestedPartyIssueInformationForm.serializeFormToObject();

            _InterestedPartyIssueinterestedPartyLookupTableModal.open({ id: interestedPartyIssue.interestedPartyId, displayName: interestedPartyIssue.interestedPartyInterestedPartyName }, function (data) {
                _$interestedPartyIssueInformationForm.find('input[name=interestedPartyInterestedPartyName]').val(data.displayName);
                _$interestedPartyIssueInformationForm.find('input[name=interestedPartyId]').val(data.id);
            });
        });

        $('#ClearInterestedPartyInterestedPartyNameButton').click(function () {
            _$interestedPartyIssueInformationForm.find('input[name=interestedPartyInterestedPartyName]').val('');
            _$interestedPartyIssueInformationForm.find('input[name=interestedPartyId]').val('');
        });



        function save(successCallback) {
            if (!_$interestedPartyIssueInformationForm.valid()) {
                return;
            }
            if ($('#InterestedPartyIssue_InterestedPartyId').prop('required') && $('#InterestedPartyIssue_InterestedPartyId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('InterestedParty')));
                return;
            }
            debugger;
            var interestedPartyIssue = _$interestedPartyIssueInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _interestedPartyIssuesService.createOrEdit(
                interestedPartyIssue
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditInterestedPartyIssueModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$interestedPartyIssueInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/InterestedPartyIssues";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });
    });
})();