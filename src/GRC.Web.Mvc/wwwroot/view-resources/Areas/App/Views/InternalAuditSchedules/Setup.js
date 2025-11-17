(function () {
    $(function () {

        // ============================================
        // LTAuditTypes (Tab 1) Section
        // ============================================

        var _$ltAuditTypesTable = $('#LTAuditTypesTable');
        var _ltAuditTypesService = abp.services.app.lTAuditTypes;

        var _permissionsAuditType = {
            create: abp.auth.hasPermission('Pages.Administration.LTAuditTypes.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.LTAuditTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.LTAuditTypes.Delete')
        };

        var _createOrEditAuditTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTAuditTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/LTAuditTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditLTAuditTypeModal'
        });

        $('#CreateNewLTAuditTypeButton').click(function () {
            _createOrEditAuditTypeModal.open();
        });

        var auditTypesDataTable = _$ltAuditTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            responsive: true,
            fixedHeader: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _ltAuditTypesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#LTAuditTypesTableFilter').val()
                    };
                }
            },
            columnDefs: [
                {
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissionsAuditType.edit;
                                },
                                action: function (data) {
                                    _createOrEditAuditTypeModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissionsAuditType.delete;
                                },
                                action: function (data) {
                                    deleteLTAuditType(data.record);
                                }
                            }
                        ]
                    }
                },
                {
                    targets: 0,
                    data: "name",
                    name: "DefaultAuditTypeName"
                },
                //{
                //    targets: 1,
                //    data: ".description",
                //    name: "description"
                //}
            ]
        });

        function getLTAuditTypes() {
            auditTypesDataTable.ajax.reload();
        }

        function deleteLTAuditType(ltAuditType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _ltAuditTypesService.delete({
                            id: ltAuditType.id
                        }).done(function () {
                            getLTAuditTypes(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        abp.event.on('app.createOrEditLTAuditTypeModalSaved', function () {
            getLTAuditTypes();
        });

        $('#GetLTAuditTypesButton').click(function (e) {
            e.preventDefault();
            getLTAuditTypes();
        });

        // ============================================
        // LTAuditCriterias (Tab 2) Section
        // ============================================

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

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTAuditCriterias/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/LTAuditCriterias/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditLTAuditCriteriaModal'
        });

        $('#CreateNewLTAuditCriteriaButton').click(function () {
            _createOrEditModal.open();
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
            responsive: true,
            fixedHeader: true,
            bFilter: false,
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
                    //  width: 120,
                    targets: 2,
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
                            //        window.location = "/App/LTAuditCriterias/ViewLTAuditCriteria/" + data.record.ltAuditCriteria.id;
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.ltAuditCriteria.id });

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
                    targets: 0,
                    data: "ltAuditCriteria.auditCriteriaName",
                    name: "auditCriteriaName"
                },


                {
                    targets: 1,
                    data: "ltAuditTypeAuditTypeName",
                    name: "ltAuditTypeAuditTypeName",
                    render: function (data, type, row, meta) {
                        // Use the actual audit type name from the database (multilingual)
                        return data || '';
                    }
                },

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



        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////





        var _$checklistDetailsTable = $('#ChecklistDetailsTable');
        var _checklistDetailsService = abp.services.app.checklistDetails;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ChecklistDetails.Create'),
            edit: abp.auth.hasPermission('Pages.ChecklistDetails.Edit'),
            'delete': abp.auth.hasPermission('Pages.ChecklistDetails.Delete')
        };



        var _viewChecklistDetailModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ChecklistDetails/ViewchecklistDetailModal',
            modalClass: 'ViewChecklistDetailModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable1 = _$checklistDetailsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _checklistDetailsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ChecklistDetailsTableFilter').val()
                    };
                }
            },
            responsive: true,
            fixedHeader: true,
            columnDefs: [
                //{
                //    targets: 0,
                //    title: 'Actions',
                //    orderable: false,
                //    render: function (data, type, full, meta) {

                //        return `
                //            <a href='javascript:void(0);' class='btn btn-sm  btn-icon btn-inline-block mr-1 deletedata' title='Delete Record' data-id="${full.checklistDetail.id}">
                //                 <i class=\"fal fa-trash\"></i>
                //             </a>
                //            <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata' href='/App/ChecklistDetails/CreateOrEdit/${full.checklistDetail.id}' title='Edit'>
                //                 <i class=\"fal fa-edit\"></i>
                //            </a>

                //        <a class='btn btn-sm  btn-icon btn-inline-block mr-1  viewMinutes' href='javascript:void(0);' data-id="${full.checklistDetail.id}" title='View Checklist '><i class=\"fal fa-eye\"></i></a>

                //        `;

                //    }
                //},

                {
                    //  width: 120,
                    targets: 2,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('CreateChecklist'),
                                visible: function (data) {
                                    return !data.record.checklistDetail.hasChecklistMasters && data.record.checklistDetail.jsonData == null && _permissions.create;
                                },
                                action: function (data) {
                                    window.location = "/App/ChecklistDetails/CreateOrEdit/" + data.record.checklistDetail.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    var hasJsonData = data.record.checklistDetail.jsonData != null && data.record.checklistDetail.jsonData !== '';
                                    return (hasJsonData || (data.record.checklistDetail.hasChecklistMasters &&
                                        !data.record.checklistDetail.isAttachedToAuditPlan)) &&
                                        _permissions.edit;
                                },
                                action: function (data) {
                                    // User will guide on this - for now, navigate to edit page
                                    window.location = "/App/ChecklistDetails/CreateOrEdit/" + data.record.checklistDetail.id;
                                }
                            },
                            {
                                text: app.localize('Clone'),
                                visible: function (data) {
                                    return data.record.checklistDetail.isAttachedToAuditPlan && _permissions.create;
                                },
                                action: function (data) {
                                    cloneChecklistDetail(data.record.checklistDetail.id);
                                }
                            },
                            {
                                text: app.localize('View'),
                                visible: function () {
                                    return true; // Always visible
                                },
                                action: function (data) {
                                    window.location = "/App/ChecklistDetails/ViewChecklistDetail/" + data.record.checklistDetail.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteChecklistDetail(data.record.checklistDetail.id);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "checklistDetail.checklistName",
                    name: "checklistName"
                },
                {
                    targets: 1,
                    data: "checklistDetail.description",
                    name: "description"
                }
            ]
        });

        function getChecklistDetails() {
            dataTable1.ajax.reload();
        }




        $(document).on('click', '.create', function (e) {
            e.preventDefault()

            window.location = "/App/ChecklistDetails/CreateOrEdit/"
        });
        $(document).on('click', '.deletedata', function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();
            var button = $(this);
            var id = button.attr("data-id");
            deleteChecklistDetail(id)
        });

        function deleteChecklistDetail(checklistDetail) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _checklistDetailsService.delete({
                            id: checklistDetail
                        }).done(function () {
                            getChecklistDetails(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        function cloneChecklistDetail(checklistDetailId) {
            abp.message.confirm(
                app.localize('CloneChecklistConfirmMessage'),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.ui.setBusy();
                        _checklistDetailsService.cloneChecklistDetail({
                            id: checklistDetailId
                        }).done(function (newId) {
                            abp.notify.success(app.localize('ChecklistClonedSuccessfully'));
                            getChecklistDetails();
                            // Optionally, navigate to the cloned checklist for editing
                            // window.location = "/App/ChecklistDetails/CreateOrEdit/" + newId;
                        }).always(function () {
                            abp.ui.clearBusy();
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
            _checklistDetailsService
                .getChecklistDetailsToExcel({
                    filter: $('#ChecklistDetailsTableFilter').val(),
                    checklistNameFilter: $('#ChecklistNameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        var _createOrEditChecklistModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ChecklistDetails/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ChecklistDetails/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditChecklistDetailModal'
        });

        $('#CreateNewChecklistButton').click(function () {
            _createOrEditChecklistModal.open();
        });

        abp.event.on('app.createOrEditChecklistDetailModalSaved', function () {
            getChecklistDetails();
        });

        $('#GetChecklistDetailsButton').click(function (e) {
            e.preventDefault();
            getChecklistDetails();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getChecklistDetails();
            }
        });


    });
})();