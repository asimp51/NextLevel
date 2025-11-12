ï»¿(function () {
    $(function () {

        var _$ltDesignationsTable = $('#LTDesignationsTable');
        var _ltDesignationsService = abp.services.app.lTDesignations;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.LTDesignations.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.LTDesignations.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.LTDesignations.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTDesignations/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/LTDesignations/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditLTDesignationModal'
        });

        var _viewLTDesignationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTDesignations/ViewltDesignationModal',
            modalClass: 'ViewLTDesignationModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$ltDesignationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _ltDesignationsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#LTDesignationsTableFilter').val(),
                        designationTitleFilter: $('#DesignationTitleFilterId').val(),
                        minParentIdFilter: $('#MinParentIdFilterId').val(),
                        maxParentIdFilter: $('#MaxParentIdFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    //  width: 120,
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        _viewLTDesignationModal.open({ id: data.record.ltDesignation.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.ltDesignation.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteLTDesignation(data.record.ltDesignation);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "ltDesignation.designationTitle",
                    name: "designationTitle"
                },
                //{
                //	targets: 2,
                //	 data: "ltDesignation.parentId",
                //	 name: "parentId"   
                //}
            ]
        });

        function getLTDesignations() {
            dataTable.ajax.reload();
        }

        function deleteLTDesignation(ltDesignation) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _ltDesignationsService.delete({
                            id: ltDesignation.id
                        }).done(function () {
                            getLTDesignations(true);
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

        $('#CreateNewLTDesignationButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _ltDesignationsService
                .getLTDesignationsToExcel({
                    filter: $('#LTDesignationsTableFilter').val(),
                    designationTitleFilter: $('#DesignationTitleFilterId').val(),
                    minParentIdFilter: $('#MinParentIdFilterId').val(),
                    maxParentIdFilter: $('#MaxParentIdFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLTDesignationModalSaved', function () {
            getLTDesignations();
        });

        $('#GetLTDesignationsButton').click(function (e) {
            e.preventDefault();
            getLTDesignations();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getLTDesignations();
            }
        });
    });
})();