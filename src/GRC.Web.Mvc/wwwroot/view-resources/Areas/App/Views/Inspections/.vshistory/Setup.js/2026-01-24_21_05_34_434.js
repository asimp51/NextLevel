(function () {
    $(function () {

        var _$inpectionTypesTable = $('#InpectionTypesTable');
        var _$inspectionLocationsTable = $('#InspectionLocationsTable');

        var _inpectionTypesService = abp.services.app.inpectionTypes;
        var _inspectionLocationsService = abp.services.app.inspectionLocations;

        // Permissions for InpectionTypes
        var _inpectionTypesPermissions = {
            create: abp.auth.hasPermission('Pages.InpectionTypes.Create'),
            edit: abp.auth.hasPermission('Pages.InpectionTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.InpectionTypes.Delete')
        };

        // Permissions for InspectionLocations
        var _inspectionLocationsPermissions = {
            create: abp.auth.hasPermission('Pages.InspectionLocations.Create'),
            edit: abp.auth.hasPermission('Pages.InspectionLocations.Edit'),
            'delete': abp.auth.hasPermission('Pages.InspectionLocations.Delete')
        };

        // Modal Manager for InpectionTypes
        var _createOrEditInpectionTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InpectionTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InpectionTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditInpectionTypeModal'
        });

        // Modal Manager for InspectionLocations
        var _createOrEditInspectionLocationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InspectionLocations/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InspectionLocations/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditInspectionLocationModal'
        });

        // =====================================================
        // TAB 1: INSPECTION TYPES DataTable
        // =====================================================
        var inpectionTypesDataTable = _$inpectionTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            responsive: true,
            fixedHeader: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _inpectionTypesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#InpectionTypesTableFilter').val()
                    };
                }
            },
            columnDefs: [
                {
                    targets: 0,
                    data: "inpectionType.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "inpectionType.description",
                    name: "description",
                    render: function (data) {
                        return data || '-';
                    }
                },
                {
                    targets: 2,
                    data: null,
                    orderable: false,
                    defaultContent: '',
                    width: '100px',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _inpectionTypesPermissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditInpectionTypeModal.open({ id: data.record.inpectionType.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _inpectionTypesPermissions.delete;
                                },
                                action: function (data) {
                                    deleteInpectionType(data.record.inpectionType);
                                }
                            }
                        ]
                    }
                }
            ]
        });

        // Delete InpectionType
        function deleteInpectionType(inpectionType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _inpectionTypesService.delete({
                            id: inpectionType.id
                        }).done(function () {
                            getInpectionTypes();
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        // Reload InpectionTypes DataTable
        function getInpectionTypes() {
            inpectionTypesDataTable.ajax.reload();
        }

        // Event: Create New InpectionType Button
        $('#CreateNewInpectionTypeButton').click(function (e) {
            e.preventDefault();
            _createOrEditInpectionTypeModal.open();
        });

        // Event: Search InpectionTypes Button
        $('#GetInpectionTypesButton').click(function (e) {
            e.preventDefault();
            getInpectionTypes();
        });

        // Event: On Modal Save for InpectionTypes
        abp.event.on('app.createOrEditInpectionTypeModalSaved', function () {
            getInpectionTypes();
        });

        // =====================================================
        // TAB 2: INSPECTION LOCATIONS DataTable
        // =====================================================
        var inspectionLocationsDataTable = _$inspectionLocationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            responsive: true,
            fixedHeader: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _inspectionLocationsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#InspectionLocationsTableFilter').val()
                    };
                }
            },
            columnDefs: [
                {
                    targets: 0,
                    data: "inspectionLocation.title",
                    name: "title"
                },
                //{
                //    targets: 1,
                //    data: "inspectionLocation.description",
                //    name: "description",
                //    render: function (data) {
                //        return data || '-';
                //    }
                //},
                {
                    targets: 1,
                    data: null,
                    orderable: false,
                    defaultContent: '',
                    width: '100px',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _inspectionLocationsPermissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditInspectionLocationModal.open({ id: data.record.inspectionLocation.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _inspectionLocationsPermissions.delete;
                                },
                                action: function (data) {
                                    deleteInspectionLocation(data.record.inspectionLocation);
                                }
                            }
                        ]
                    }
                }
            ]
        });

        // Delete InspectionLocation
        function deleteInspectionLocation(inspectionLocation) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _inspectionLocationsService.delete({
                            id: inspectionLocation.id
                        }).done(function () {
                            getInspectionLocations();
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        // Reload InspectionLocations DataTable
        function getInspectionLocations() {
            inspectionLocationsDataTable.ajax.reload();
        }

        // Event: Create New InspectionLocation Button
        $('#CreateNewInspectionLocationButton').click(function (e) {
            e.preventDefault();
            _createOrEditInspectionLocationModal.open();
        });

        // Event: Search InspectionLocations Button
        $('#GetInspectionLocationsButton').click(function (e) {
            e.preventDefault();
            getInspectionLocations();
        });

        // Event: On Modal Save for InspectionLocations
        abp.event.on('app.createOrEditInspectionLocationModalSaved', function () {
            getInspectionLocations();
        });

        // =====================================================
        // KEYBOARD SUPPORT
        // =====================================================
        $('#InpectionTypesTableFilter').keypress(function (e) {
            if (e.which === 13) {
                e.preventDefault();
                getInpectionTypes();
            }
        });

        $('#InspectionLocationsTableFilter').keypress(function (e) {
            if (e.which === 13) {
                e.preventDefault();
                getInspectionLocations();
            }
        });

    });
})();
