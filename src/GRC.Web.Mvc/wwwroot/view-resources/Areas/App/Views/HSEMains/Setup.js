(function () {
    $(function () {

        var _$hseCategoriesTable = $('#HSECategoriesTable');
        var _hseCategoriesService = abp.services.app.hSECategories;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.HSECategories.Create'),
            edit: abp.auth.hasPermission('Pages.HSECategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.HSECategories.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSECategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/HSECategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditHSECategoryModal'
        });

        var _viewHSECategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSECategories/ViewhseCategoryModal',
            modalClass: 'ViewHSECategoryModal'
        });

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$hseCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _hseCategoriesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#HSECategoriesTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        minTypeFilter: $('#MinTypeFilterId').val(),
                        maxTypeFilter: $('#MaxTypeFilterId').val(),
                        unitFilter: $('#UnitFilterId').val()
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
                                    _viewHSECategoryModal.open({ id: data.record.hseCategory.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.hseCategory.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteHSECategory(data.record.hseCategory);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "hseCategory.name",
                    name: "name"
                },
                {
                    targets: 2,
                    data: "hseCategory.type",
                    name: "type",
                    render: (data, type, row, meta) => {
                        var Type = {
                            1:
                            {
                                'title': 'Leading',
                                'class': 'badge-warning'
                            },
                            2:
                            {
                                'title': 'Lagging',
                                'class': 'badge-success'
                            },

                        };
                        if (typeof Type[data] === 'undefined') {
                            return data;
                        }
                        return '<span>' + Type[data].title + '</span>';


                    }

                },
                {
                    targets: 3,
                    data: "hseCategory.unit",
                    name: "unit"
                }
            ]
        });

        function getHSECategories() {
            dataTable.ajax.reload();
        }

        function deleteHSECategory(hseCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _hseCategoriesService.delete({
                            id: hseCategory.id
                        }).done(function () {
                            getHSECategories(true);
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

        $('#CreateNewHSECategoryButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _hseCategoriesService
                .getHSECategoriesToExcel({
                    filter: $('#HSECategoriesTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    minTypeFilter: $('#MinTypeFilterId').val(),
                    maxTypeFilter: $('#MaxTypeFilterId').val(),
                    unitFilter: $('#UnitFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditHSECategoryModalSaved', function () {
            getHSECategories();
        });

        $('#GetHSECategoriesButton').click(function (e) {
            e.preventDefault();
            getHSECategories();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getHSECategories();
            }
        });



        $('.js-thead-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#HSECategoriesTable thead').removeClassPrefix('bg-').addClass(theadColor);
        });

        $('.js-tbody-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#HSECategoriesTable').removeClassPrefix('bg-').addClass(theadColor);
        });


        /////////////////////////////////////////////////////////////////////////////////////////////////



        var _$hseSitesTable = $('#HSESitesTable');
        var _hseSitesService = abp.services.app.hSESites;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.HSESites.Create'),
            edit: abp.auth.hasPermission('Pages.HSESites.Edit'),
            'delete': abp.auth.hasPermission('Pages.HSESites.Delete')
        };

        var _createOrEditModalS = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSESites/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/HSESites/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditHSESiteModal'
        });

        var _viewHSESiteModalS = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSESites/ViewhseSiteModal',
            modalClass: 'ViewHSESiteModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable1 = _$hseSitesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _hseSitesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#HSESitesTableFilter').val(),
                        siteNameFilter: $('#SiteNameFilterId').val(),
                        locationFilter: $('#LocationFilterId').val(),
                        fileNameFilter: $('#FileNameFilterId').val(),
                        fileExtensionFilter: $('#FileExtensionFilterId').val(),
                        filePathFilter: $('#FilePathFilterId').val(),
                        minFileSizeFilter: $('#MinFileSizeFilterId').val(),
                        maxFileSizeFilter: $('#MaxFileSizeFilterId').val()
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
                                    _viewHSESiteModalS.open({ id: data.record.hseSite.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModalS.open({ id: data.record.hseSite.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteHSESite(data.record.hseSite);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "hseSite.siteName",
                    name: "siteName"
                },
                {
                    targets: 2,
                    data: "hseSite.location",
                    name: "location"
                },

                {
                    targets: 3,
                    data: "hseSite.filePath",
                    name: "filePath"
                },

            ]
        });

        function getHSESites() {
            dataTable1.ajax.reload();
        }

        function deleteHSESite(hseSite) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _hseSitesService.delete({
                            id: hseSite.id
                        }).done(function () {
                            getHSESites(true);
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

        $('#CreateNewHSESiteButton').click(function () {
            _createOrEditModalS.open();
        });

        $('#ExportToExcelButton').click(function () {
            _hseSitesService
                .getHSESitesToExcel({
                    filter: $('#HSESitesTableFilter').val(),
                    siteNameFilter: $('#SiteNameFilterId').val(),
                    locationFilter: $('#LocationFilterId').val(),
                    fileNameFilter: $('#FileNameFilterId').val(),
                    fileExtensionFilter: $('#FileExtensionFilterId').val(),
                    filePathFilter: $('#FilePathFilterId').val(),
                    minFileSizeFilter: $('#MinFileSizeFilterId').val(),
                    maxFileSizeFilter: $('#MaxFileSizeFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditHSESiteModalSaved', function () {
            getHSESites();
        });

        $('#GetHSESitesButton').click(function (e) {
            e.preventDefault();
            getHSESites();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getHSESites();
            }
        });


        $('.js-thead-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#HSESitesTable thead').removeClassPrefix('bg-').addClass(theadColor);
        });

        ('.js-tbody-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#HSESitesTable').removeClassPrefix('bg-').addClass(theadColor);
        });











    });
})();
