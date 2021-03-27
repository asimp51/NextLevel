(function () {
    $(function () {

        var _$ltAuditCriteriasTable = $('#LTAuditCriteriasTable');
        var _ltAuditCriteriasService = abp.services.app.lTAuditCriterias;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.LTAuditCriterias.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.LTAuditCriterias.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.LTAuditCriterias.Delete')
        };



        var _viewLTAuditCriteriaModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTAuditCriterias/ViewltAuditCriteriaModal',
            modalClass: 'ViewLTAuditCriteriaModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$ltAuditCriteriasTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _ltAuditCriteriasService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#LTAuditCriteriasTableFilter').val(),
                        auditCriteriaNameFilter: $('#AuditCriteriaNameFilterId').val(),
                        minLTAuditTypeIdFilter: $('#MinLTAuditTypeIdFilterId').val(),
                        maxLTAuditTypeIdFilter: $('#MaxLTAuditTypeIdFilterId').val(),
                        ltAuditTypeAuditTypeNameFilter: $('#LTAuditTypeAuditTypeNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 0,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                action: function (data) {
                                    window.location = "/App/LTAuditCriterias/ViewLTAuditCriteria/" + data.record.ltAuditCriteria.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/LTAuditCriterias/CreateOrEdit/" + data.record.ltAuditCriteria.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteLTAuditCriteria(data.record.ltAuditCriteria);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "ltAuditCriteria.auditCriteriaName",
                    name: "auditCriteriaName"
                },

                {
                    targets: 2,
                    data: "ltAuditTypeAuditTypeName",
                    name: "ltAuditTypeFk.auditTypeName"
                }
            ]
        });

        function getLTAuditCriterias() {
            dataTable.ajax.reload();
        }

        function deleteLTAuditCriteria(ltAuditCriteria) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _ltAuditCriteriasService.delete({
                            id: ltAuditCriteria.id
                        }).done(function () {
                            getLTAuditCriterias(true);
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



        $('#ExportToExcelButton').click(function () {
            _ltAuditCriteriasService
                .getLTAuditCriteriasToExcel({
                    filter: $('#LTAuditCriteriasTableFilter').val(),
                    auditCriteriaNameFilter: $('#AuditCriteriaNameFilterId').val(),
                    minLTAuditTypeIdFilter: $('#MinLTAuditTypeIdFilterId').val(),
                    maxLTAuditTypeIdFilter: $('#MaxLTAuditTypeIdFilterId').val(),
                    ltAuditTypeAuditTypeNameFilter: $('#LTAuditTypeAuditTypeNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLTAuditCriteriaModalSaved', function () {
            getLTAuditCriterias();
        });

        $('#GetLTAuditCriteriasButton').click(function (e) {
            e.preventDefault();
            getLTAuditCriterias();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getLTAuditCriterias();
            }
        });
    });
})();