ï»¿(function () {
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

        $(document).on("click", ".geticon", function () {


            _createOrEditModalI.open();

        });
        abp.event.on('app.closeIconModal', function () {
            _createOrEditModalI.close();
        });

        var _createOrEditModalI = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/HSEMains/SelectIcon',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/HSEMains/Icon.js',
            modalClass: 'SelectIcon'
        });

        var dataTable = _$hseCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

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
                },
                {
                    targets: 4,
                    data: "hseCategory.goal",
                    name: "goal"
                },
                {
                    targets: 5,
                    data: "hseCategory.frequency",
                    name: "frequency",
                    render: (data, type, row, meta) => {
                        var Frequency = {
                            1:
                            {
                                'title': 'Daily',
                                'class': 'badge-warning'
                            },
                            2:
                            {
                                'title': 'Weekly',
                                'class': 'badge-success'
                            },
                            3:
                            {
                                'title': 'Fortnighty',
                                'class': 'badge-warning'
                            },
                            4:
                            {
                                'title': 'Monthly',
                                'class': 'badge-success'
                            },
                            5:
                            {
                                'title': 'Quarterly',
                                'class': 'badge-warning'
                            },
                            6:
                            {
                                'title': 'Yearly',
                                'class': 'badge-success'
                            },

                        };
                        if (typeof Frequency[data] === 'undefined') {
                            return data;
                        }
                        return '<span>' + Frequency[data].title + '</span>';


                    }
                },
                //{
                //    targets: 6,
                //    data: "hseCategory.impact",
                //    name: "impact",
                //    render: (data, type, row, meta) => {
                //        var Impact = {
                //            1:
                //            {
                //                'title': 'Postive',
                //                'class': 'badge-warning'
                //            },
                //            2:
                //            {
                //                'title': 'Negative',
                //                'class': 'badge-success'
                //            },
                //            3:
                //            {
                //                'title': 'No Impact',
                //                'class': 'badge-success'
                //            },

                //        };
                //        if (typeof Impact[data] === 'undefined') {
                //            return data;
                //        }
                //        return '<span>' + Impact[data].title + '</span>';


                //    }
                //},
                {
                    targets: 6,
                    data: "hseCategory.fonticon",
                    name: "fonticon",
                    render: (data, type, row, meta) => {
                        return ` <div class="col-4 col-sm-3 col-md-3 col-lg-2 col-xl-1 d-flex justify-content-center align-items-center mb-g">
                            <a href="#" class="rounded bg-white p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon shadow-hover-2" >
                                <div class="rounded-top color-fusion-300 w-100 bg-primary-300">
                                    <div class="rounded-top d-flex align-items-center justify-content-center w-100 pt-3 pb-3 pr-2 pl-2 fa-2x hover-bg">
                                        <i class='${data}'></i>
                                    </div>
                                </div>

                            </a>
                        </div>`

                    }
                },
                {
                    targets: 7,
                    data: "hseCategory.isShow",
                    name: "isShow",
                    render: (data, type, row, meta) => {
                        if (data) {
                            return `  <div class="custom-control custom-switch">
            <input id='s${row.hseCategory.id}' class="custom-control-input" value="false" type="checkbox" name="isShow1" checked=\"checked\")>

            <label class="custom-control-label" for='s${row.hseCategory.id}'></label>
        </div>`
                        }
                        else {
                            return `  <div class="custom-control custom-switch">
            <input id='s${row.hseCategory.id}' class="custom-control-input" value="false" type="checkbox" name="isShow1" )>

            <label class="custom-control-label" for='s${row.hseCategory.id}'></label>
        </div>`
                        }


                    }
                    //render: function (isShow) {
                    //    if (isShow) {
                    //        return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
                    //    }
                    //    return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
                    //}
                },
                {
                    targets: 8,
                    data: "hseCategory.favorite",
                    name: "favorite",
                    render: (data, type, row, meta) => {
                        if (data) {
                            return `  <div class="custom-control custom-switch">
            <input id='f${row.hseCategory.id}' class="custom-control-input" value="false" type="checkbox" name="favorite1" checked=\"checked\")>

            <label class="custom-control-label" for='f${row.hseCategory.id}'></label>
        </div>`
                        }
                        else {
                            return `  <div class="custom-control custom-switch">
            <input id='f${row.hseCategory.id}' class="custom-control-input" value="false" type="checkbox" name="favorite1" )>

            <label class="custom-control-label" for='f${row.hseCategory.id}'></label>
        </div>`
                        }


                    }
                    //render: function (isShow) {
                    //    if (isShow) {
                    //        return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
                    //    }
                    //    return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
                    //}
                }

            ]
        });

        $(document).on('change', "input[name='isShow']", function (event, state) {

            if (event.target.checked) {

                $("input[name='isShow']").val(true);

            }
            else {

                $("input[name='isShow']").val(false);

            }
        })
        $(document).on('change', "input[name='isShow1']", function (event, state) {
            var id = this.id
            id = id.substring(1);
            if (event.target.checked) {

                abp.event.trigger('app.UpdateCategory', {
                    id: id,
                    IsShow: true
                });

            }
            else {

                abp.event.trigger('app.UpdateCategory', {
                    id: id,
                    IsShow: false,
                });
            }
        })


        abp.event.on('app.UpdateCategory', function (data) {
            UpdateCategory(data);
        });


        function UpdateCategory(data) {

            _hseCategoriesService.updateCategory({

                id: data.id,
                isShow: data.IsShow
            }).done(function (data) {
                getHSECategories(true);

                //debugger;
                ////  abp.notify.info(app.localize('SavedSuccessfully'));
                ////$("#P" + data.id).attr("data-percent", data.progress.toString());
                //$("#S" + data.id).html(data.progress)
                //$("#P" + data.id).data('easyPieChart').update(data.progress);


            })

        }




        $(document).on('change', "input[name='favorite1']", function (event, state) {
            var id = this.id
            id = id.substring(1);
            if (event.target.checked) {

                abp.event.trigger('app.UpdateCategory1', {
                    id: id,
                    Favorite: true
                });

            }
            else {

                abp.event.trigger('app.UpdateCategory1', {
                    id: id,
                    Favorite: false,
                });
            }
        })


        abp.event.on('app.UpdateCategory1', function (data) {
            UpdateCategory1(data);
        });


        function UpdateCategory1(data) {

            _hseCategoriesService.updateCategory1({

                id: data.id,
                favorite: data.Favorite
            }).done(function (data) {
                debugger;
                getHSECategories(true);

                //debugger;
                abp.notify.warn(app.localize(data.Message));
                ////$("#P" + data.id).attr("data-percent", data.progress.toString());
                //$("#S" + data.id).html(data.progress)
                //$("#P" + data.id).data('easyPieChart').update(data.progress);


            })

        }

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
            bFilter: false,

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
