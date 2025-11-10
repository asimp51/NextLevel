ï»¿(function () {
    $(function () {

        var _$locationsTable = $('#LocationsTable');
        var _locationsService = abp.services.app.locations;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Locations.Create'),
            edit: abp.auth.hasPermission('Pages.Locations.Edit'),
            'delete': abp.auth.hasPermission('Pages.Locations.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Locations/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Locations/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditLocationModal'
        });


        var _viewLocationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Locations/ViewlocationModal',
            modalClass: 'ViewLocationModal'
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

        var dataTable = _$locationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _locationsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#LocationsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        addressFilter: $('#AddressFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    //   width: 120,
                    targets: 3,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewLocationModal.open({ id: data.record.location.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.location.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteLocation(data.record.location);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "location.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "location.description",
                    name: "description"
                },
                {
                    targets: 2,
                    data: "location.address",
                    name: "address"
                }
            ]
        });

        function getLocations() {
            dataTable.ajax.reload();
        }

        function deleteLocation(location) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _locationsService.delete({
                            id: location.id
                        }).done(function () {
                            getLocations(true);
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

        $('#CreateNewLocationButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _locationsService
                .getLocationsToExcel({
                    filter: $('#LocationsTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    addressFilter: $('#AddressFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLocationModalSaved', function () {
            getLocations();
        });

        $('#GetLocationsButton').click(function (e) {
            e.preventDefault();
            getLocations();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getLocations();
            }
        });



    });
})();
