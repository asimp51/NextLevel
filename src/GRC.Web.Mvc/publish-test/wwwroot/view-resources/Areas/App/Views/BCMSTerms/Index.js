(function () {
    $(function () {

        var _$bcmsTermsTable = $('#BCMSTermsTable');
        var _bcmsTermsService = abp.services.app.bCMSTerms;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCMSTerms.Create'),
            edit: abp.auth.hasPermission('Pages.BCMSTerms.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCMSTerms.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCMSTerms/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCMSTerms/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCMSTermModal'
        });






        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z");
        }

        var dataTable = _$bcmsTermsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _bcmsTermsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCMSTermsTableFilter').val(),
                        termFilter: $('#TermFilterId').val(),
                        abbreviationFilter: $('#AbbreviationFilterId').val(),
                        explanationFilter: $('#ExplanationFilterId').val()
                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    width: 120,
                    targets: 3,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.bcmsTerm.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCMSTerm(data.record.bcmsTerm);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcmsTerm.term",
                    name: "term"
                },
                {
                    targets: 1,
                    data: "bcmsTerm.abbreviation",
                    name: "abbreviation"
                },
                {
                    targets: 2,
                    data: "bcmsTerm.explanation",
                    name: "explanation"
                }
            ]
        });

        function getBCMSTerms() {
            dataTable.ajax.reload();
        }

        function deleteBCMSTerm(bcmsTerm) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcmsTermsService.delete({
                            id: bcmsTerm.id
                        }).done(function () {
                            getBCMSTerms(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });

        $('#CreateNewBCMSTermButton').click(function () {
            _createOrEditModal.open();
        });



        abp.event.on('app.createOrEditBCMSTermModalSaved', function () {
            getBCMSTerms();
        });

        $('#GetBCMSTermsButton').click(function (e) {
            e.preventDefault();
            getBCMSTerms();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCMSTerms();
            }
        });



    });
})();
