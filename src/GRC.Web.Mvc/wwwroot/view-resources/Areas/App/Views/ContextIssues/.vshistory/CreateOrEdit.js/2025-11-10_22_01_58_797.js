ï»¿(function () {
    $(function () {
        var _contextIssuesService = abp.services.app.contextIssues;

        var _$contextIssueInformationForm = $('form[name=ContextIssueInformationsForm]');
        _$contextIssueInformationForm.validate();

        var _ContextIssueissueTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ContextIssues/IssueTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ContextIssues/_ContextIssueIssueTypeLookupTableModal.js',
            modalClass: 'IssueTypeLookupTableModal'
        }); var _ContextIssueissueCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ContextIssues/IssueCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ContextIssues/_ContextIssueIssueCategoryLookupTableModal.js',
            modalClass: 'IssueCategoryLookupTableModal'
        });

        $('.repeater').repeater({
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
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
        //var $repeater = $('.repeater').repeater({
        //    repeaters: [{
        //        selector: '.inner-repeater',
        //        //repeaters: [{
        //        //    selector: '.deep-inner-repeater'
        //        //}]
        //    }]
        //});

        // $(".selectpicker").selectpicker()



        $('#OpenIssueTypeLookupTableButton').click(function () {

            var contextIssue = _$contextIssueInformationForm.serializeFormToObject();

            _ContextIssueissueTypeLookupTableModal.open({ id: contextIssue.issueTypeId, displayName: contextIssue.issueTypeIssueTypeName }, function (data) {
                _$contextIssueInformationForm.find('input[name=issueTypeIssueTypeName]').val(data.displayName);
                _$contextIssueInformationForm.find('input[name=issueTypeId]').val(data.id);
            });
        });

        $('#ClearIssueTypeIssueTypeNameButton').click(function () {
            _$contextIssueInformationForm.find('input[name=issueTypeIssueTypeName]').val('');
            _$contextIssueInformationForm.find('input[name=issueTypeId]').val('');
        });

        $('#OpenIssueCategoryLookupTableButton').click(function () {

            var contextIssue = _$contextIssueInformationForm.serializeFormToObject();

            _ContextIssueissueCategoryLookupTableModal.open({ id: contextIssue.issueCategoryId, displayName: contextIssue.issueCategoryIssueCategoryName }, function (data) {
                _$contextIssueInformationForm.find('input[name=issueCategoryIssueCategoryName]').val(data.displayName);
                _$contextIssueInformationForm.find('input[name=issueCategoryId]').val(data.id);
            });
        });

        $('#ClearIssueCategoryIssueCategoryNameButton').click(function () {
            _$contextIssueInformationForm.find('input[name=issueCategoryIssueCategoryName]').val('');
            _$contextIssueInformationForm.find('input[name=issueCategoryId]').val('');
        });



        function save(successCallback) {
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
                json["IssueCategoryId"] = contextIssue.Repeated[i].issueCategoryId || '';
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

                abp.ui.setBusy();
            _contextIssuesService.createOrEdit(
                contextIssue
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditContextIssueModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ContextImpacts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ContextImpacts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditContextImpactModal'
        });     

        function clearForm() {
            _$contextIssueInformationForm[0].reset();
        }
        $('#CreateNewContextImpactButton').click(function () {
            var id=this.value
            _createOrEditModal.open({ id:  });                                
        });  
        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/ContextIssues";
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