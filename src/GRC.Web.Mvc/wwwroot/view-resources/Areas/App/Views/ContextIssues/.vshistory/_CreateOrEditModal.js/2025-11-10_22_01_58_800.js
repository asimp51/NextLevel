ï»¿(function ($) {
    app.modals.CreateOrEditContextIssuesModal = function () {

        var _contextIssuesService = abp.services.app.contextIssues;

        var _modalManager;
        var _$contextIssueInformationForm = null;



        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$contextIssueInformationForm = _modalManager.getModal().find('form[name=ContextIssueInformationsForm]');
            _$contextIssueInformationForm.validate();
            modal.find('#kt_repeater_1').repeater({
                repeaters: [{
                    selector: '.inner-repeater',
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
                    },
                }],
                show: function () {
                    $(".selectpicker").selectpicker()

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

                    //abp.message.confirm(
                    //    'Are you sure you want to delete this element?',
                    //    function (isConfirmed) {
                    //        if (isConfirmed) {
                    //            $(this).slideUp(deleteElement);
                    //        }
                    //    }
                    //);
                    //if (confirm('Are you sure you want to delete this element?')) {
                    //    $(this).slideUp(deleteElement);
                    //}
                }
            });

        };



        this.save = function () {
            if (!_$contextIssueInformationForm.valid()) {
                return;
            }
            if ($('#ContextIssue_IssueTypeId').prop('required') && $('#ContextIssue_IssueTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IssueType')));
                return;
            }
            if ($('#ContextIssue_IssueCategoryId').prop('required') && $('#ContextIssue_IssueCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IssueCategory')));
                return;
            }
            ContextIssueList = [];

            var contextIssue = _$contextIssueInformationForm.serializeFormToObject();
            debugger;

            for (i in contextIssue.Repeated) {
                var json = {};
                json["Id"] = contextIssue.Repeated[i].id == "" ? 0 : contextIssue.Repeated[i].id || '';
                json["IssueTypeId"] = contextIssue.Repeated[i].issueTypeId || '';
                json["IssueCategoryId"] =  '';
                json["OrganizationUnitId"] = contextIssue.Repeated[i].OrganizationUnitId || '';

                ContextIssueList.push(json);
                ContextImpactList = [];

                for (j in contextIssue.Repeated[i].Repeated0) {
                    var json1 = {};
                    json1["Id"] = contextIssue.Repeated[i].Repeated0[j].impactid == "" ? 0 : contextIssue.Repeated[i].Repeated0[j].impactid || '';
                    json1["PositiveImapct"] = contextIssue.Repeated[i].Repeated0[j].positiveImapct || '';
                    json1["NegativeImpact"] = contextIssue.Repeated[i].Repeated0[j].negativeImpact || '';

                    ContextImpactList.push(json1);
                    ContextIssueList[i].ContextImpactList = ContextImpactList;

                }
            }
            contextIssue.ContextIssueList = ContextIssueList,

                _modalManager.setBusy(true);
            _contextIssuesService.createOrEdit(
                contextIssue
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditContextIssueModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);