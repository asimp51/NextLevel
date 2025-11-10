ï»¿(function () {
    $(function () {

        var _$sectorsTable = $('#SectorsTable');
        var _sectorsService = abp.services.app.sectors;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.Sectors.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.Sectors.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.Sectors.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Sectors/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Sectors/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSectorModal'
        });


        var _viewSectorModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Sectors/ViewsectorModal',
            modalClass: 'ViewSectorModal'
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

        var dataTable = _$sectorsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _sectorsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#SectorsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    //width: 120,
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
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewSectorModal.open({ id: data.record.sector.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.sector.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteSector(data.record.sector);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "sector.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "sector.description",
                    name: "description"
                }
            ]
        });

        function getSectors() {
            dataTable.ajax.reload();
        }

        function deleteSector(sector) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _sectorsService.delete({
                            id: sector.id
                        }).done(function () {
                            getSectors(true);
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

        $('#CreateNewSectorButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _sectorsService
                .getSectorsToExcel({
                    filter: $('#SectorsTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditSectorModalSaved', function () {
            getSectors();
        });

        $('#GetSectorsButton').click(function (e) {
            e.preventDefault();
            getSectors();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getSectors();
            }
        });



    });
})();
