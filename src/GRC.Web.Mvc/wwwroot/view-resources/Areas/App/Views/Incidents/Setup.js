(function () {
    $(function () {

        var _$incidentCategoriesTable = $('#IncidentCategoriesTable');
        var _incidentCategoriesService = abp.services.app.incidentCategories;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentCategories.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentCategories.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentCategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentCategoryModal'
        });

        var _viewIncidentCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentCategories/ViewincidentCategoryModal',
            modalClass: 'ViewIncidentCategoryModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$incidentCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentCategoriesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentCategoriesTableFilter').val(),
                        categoryNameFilter: $('#CategoryNameFilterId').val(),
                        fonticonFilter: $('#FonticonFilterId').val(),
                        isShowFilter: $('#IsShowFilterId').val(),
                        favoriteFilter: $('#FavoriteFilterId').val(),
                        linkedImageFilter: $('#LinkedImageFilterId').val()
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
                                    _viewIncidentCategoryModal.open({ id: data.record.incidentCategory.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.incidentCategory.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIncidentCategory(data.record.incidentCategory);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "incidentCategory.categoryName",
                    name: "categoryName"
                },
                {
                    targets: 2,
                    data: "incidentCategory.fonticon",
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
                    targets: 3,
                    data: "incidentCategory.isShow",
                    name: "isShow",
                    render: (data, type, row, meta) => {
                        if (data) {
                            return `  <div class="custom-control custom-switch">
            <input id='s${row.incidentCategory.id}' class="custom-control-input" value="false" type="checkbox" name="isShow1" checked=\"checked\")>

            <label class="custom-control-label" for='s${row.incidentCategory.id}'></label>
        </div>`
                        }
                        else {
                            return `  <div class="custom-control custom-switch">
            <input id='s${row.incidentCategory.id}' class="custom-control-input" value="false" type="checkbox" name="isShow1" )>

            <label class="custom-control-label" for='s${row.incidentCategory.id}'></label>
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
                    targets: 4,
                    data: "incidentCategory.favorite",
                    name: "favorite",
                    render: (data, type, row, meta) => {
                        if (data) {
                            return `  <div class="custom-control custom-switch">
            <input id='f${row.incidentCategory.id}' class="custom-control-input" value="false" type="checkbox" name="favorite1" checked=\"checked\")>

            <label class="custom-control-label" for='f${row.incidentCategory.id}'></label>
        </div>`
                        }
                        else {
                            return `  <div class="custom-control custom-switch">
            <input id='f${row.incidentCategory.id}' class="custom-control-input" value="false" type="checkbox" name="favorite1" )>

            <label class="custom-control-label" for='f${row.incidentCategory.id}'></label>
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
                    targets: 5,
                    data: "incidentCategory.linkedImage",
                    name: "linkedImage",
                    render: (data, type, row, meta) => {
                        if (data) {
                            return `  <div class="custom-control custom-switch">
            <input id='s${row.incidentCategory.id}' class="custom-control-input" value="false" type="checkbox" name="linkedImage1" checked=\"checked\")>

            <label class="custom-control-label" for='s${row.incidentCategory.id}'></label>
        </div>`
                        }
                        else {
                            return `  <div class="custom-control custom-switch">
            <input id='s${row.incidentCategory.id}' class="custom-control-input" value="false" type="checkbox" name="linkedImage1" )>

            <label class="custom-control-label" for='s${row.incidentCategory.id}'></label>
        </div>`
                        }


                    }

                }
            ]
        });


        abp.event.on('app.createOrEditIncidentCategoryModalSaved', function () {
            getIncidentCategories();
        });

        function getIncidentCategories() {
            dataTable.ajax.reload();
        }

        function deleteIncidentCategory(incidentCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentCategoriesService.delete({
                            id: incidentCategory.id
                        }).done(function () {
                            getIncidentCategories(true);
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

        $('#CreateNewIncidentCategoryButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _incidentCategoriesService
                .getIncidentCategoriesToExcel({
                    filter: $('#IncidentCategoriesTableFilter').val(),
                    categoryNameFilter: $('#CategoryNameFilterId').val(),
                    fonticonFilter: $('#FonticonFilterId').val(),
                    isShowFilter: $('#IsShowFilterId').val(),
                    favoriteFilter: $('#FavoriteFilterId').val(),
                    linkedImageFilter: $('#LinkedImageFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });



        $('#GetIncidentCategoriesButton').click(function (e) {
            e.preventDefault();
            getIncidentCategories();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncidentCategories();
            }
        });

        $(document).on("click", ".geticon", function () {


            _createOrEditModalI.open();

        });
        abp.event.on('app.closeIconModal', function () {
            _createOrEditModalI.close();
        });

        var _createOrEditModalI = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/incidents/SelectIcon',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/Icon.js',
            modalClass: 'SelectIcon'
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

            _incidentCategoriesService.updateCategory({

                id: data.id,
                isShow: data.IsShow
            }).done(function (data) {
                getIncidentCategories(true);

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

            _incidentCategoriesService.updateCategory1({

                id: data.id,
                favorite: data.Favorite
            }).done(function (data) {
                debugger;
                getIncidentCategories(true);

                //debugger;
                abp.notify.warn(app.localize(data.Message));
                ////$("#P" + data.id).attr("data-percent", data.progress.toString());
                //$("#S" + data.id).html(data.progress)
                //$("#P" + data.id).data('easyPieChart').update(data.progress);


            })

        }







        $('.js-thead-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#IncidentCategoriesTable thead').removeClassPrefix('bg-').addClass(theadColor);
        });

        $('.js-tbody-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#IncidentCategoriesTable').removeClassPrefix('bg-').addClass(theadColor);
        });


        /////////////////////////////////////////////////////////////////////////////////////////////////



        var _$incidentSubCategoriesTable = $('#IncidentSubCategoriesTable');
        var _incidentSubCategoriesService = abp.services.app.incidentSubCategories;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentSubCategories.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentSubCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentSubCategories.Delete')
        };

        var _createOrEditModalIS = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentSubCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentSubCategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentSubCategoryModal'
        });

        var _viewIncidentSubCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentSubCategories/ViewincidentSubCategoryModal',
            modalClass: 'ViewIncidentSubCategoryModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$incidentSubCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentSubCategoriesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentSubCategoriesTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        fonticonFilter: $('#FonticonFilterId').val(),
                        incidentCategoryCategoryNameFilter: $('#IncidentCategoryCategoryNameFilterId').val()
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
                                    _viewIncidentSubCategoryModal.open({ id: data.record.incidentSubCategory.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModalIS.open({ id: data.record.incidentSubCategory.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIncidentSubCategory(data.record.incidentSubCategory);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "incidentSubCategory.name",
                    name: "name"
                },
                //{
                //    targets: 2,
                //    data: "incidentSubCategory.fonticon",
                //    name: "fonticon"
                //},
                {
                    targets: 2,
                    data: "incidentCategoryCategoryName",
                    name: "incidentCategoryFk.categoryName"
                }
            ]
        });

        function getIncidentSubCategories() {
            dataTable.ajax.reload();
        }

        function deleteIncidentSubCategory(incidentSubCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentSubCategoriesService.delete({
                            id: incidentSubCategory.id
                        }).done(function () {
                            getIncidentSubCategories(true);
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

        $('#CreateNewIncidentSubCategoryButton').click(function () {
            _createOrEditModalIS.open();
        });

        $('#ExportToExcelButton').click(function () {
            _incidentSubCategoriesService
                .getIncidentSubCategoriesToExcel({
                    filter: $('#IncidentSubCategoriesTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    fonticonFilter: $('#FonticonFilterId').val(),
                    incidentCategoryCategoryNameFilter: $('#IncidentCategoryCategoryNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentSubCategoryModalSaved', function () {
            getIncidentSubCategories();
        });

        $('#GetIncidentSubCategoriesButton').click(function (e) {
            e.preventDefault();
            getIncidentSubCategories();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncidentSubCategories();
            }
        });




        ///////////////////////////////////////////////////////////////////////////////////////////////


        var _$incidentAnalysisesTable = $('#IncidentAnalysisesTable');
        var _incidentAnalysisesService = abp.services.app.incidentAnalysises;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentAnalysises.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentAnalysises.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentAnalysises.Delete')
        };

        var _createOrEditModalIA = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentAnalysises/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentAnalysises/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentAnalysisModal'
        });

        var _viewIncidentAnalysisModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentAnalysises/ViewincidentAnalysisModal',
            modalClass: 'ViewIncidentAnalysisModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$incidentAnalysisesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentAnalysisesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentAnalysisesTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        fontIconFilter: $('#FontIconFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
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
                                    _viewIncidentAnalysisModal.open({ id: data.record.incidentAnalysis.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModalIA.open({ id: data.record.incidentAnalysis.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIncidentAnalysis(data.record.incidentAnalysis);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "incidentAnalysis.name",
                    name: "name"
                },
                //{
                //    targets: 2,
                //    data: "incidentAnalysis.fontIcon",
                //    name: "fontIcon"
                //},
                //{
                //    targets: 2,
                //    data: "incidentAnalysis.description",
                //    name: "description"
                //}
            ]
        });

        function getIncidentAnalysises() {
            dataTable.ajax.reload();
        }

        function deleteIncidentAnalysis(incidentAnalysis) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentAnalysisesService.delete({
                            id: incidentAnalysis.id
                        }).done(function () {
                            getIncidentAnalysises(true);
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

        $('#CreateNewIncidentAnalysisButton').click(function () {
            _createOrEditModalIA.open();
        });

        $('#ExportToExcelButton').click(function () {
            _incidentAnalysisesService
                .getIncidentAnalysisesToExcel({
                    filter: $('#IncidentAnalysisesTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    fontIconFilter: $('#FontIconFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentAnalysisModalSaved', function () {
            getIncidentAnalysises();
        });

        $('#GetIncidentAnalysisesButton').click(function (e) {
            e.preventDefault();
            getIncidentAnalysises();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncidentAnalysises();
            }
        });


        //////////////////////////////////////////////////////////////////////////////////////////////////////////////



        var _$incidentTreatmentsTable = $('#IncidentTreatmentsTable');
        var _incidentTreatmentsService = abp.services.app.incidentTreatments;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentTreatments.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentTreatments.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentTreatments.Delete')
        };

        var _createOrEditModalIT = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentTreatments/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentTreatments/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentTreatmentModal'
        });

        var _viewIncidentTreatmentModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentTreatments/ViewincidentTreatmentModal',
            modalClass: 'ViewIncidentTreatmentModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$incidentTreatmentsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentTreatmentsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentTreatmentsTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        fontIconFilter: $('#FontIconFilterId').val()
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
                                    _viewIncidentTreatmentModal.open({ id: data.record.incidentTreatment.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModalIT.open({ id: data.record.incidentTreatment.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIncidentTreatment(data.record.incidentTreatment);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "incidentTreatment.name",
                    name: "name"
                },
                //{
                //    targets: 2,
                //    data: "incidentTreatment.description",
                //    name: "description"
                //},
                //{
                //    targets: 3,
                //    data: "incidentTreatment.fontIcon",
                //    name: "fontIcon"
                //}
            ]
        });

        function getIncidentTreatments() {
            dataTable.ajax.reload();
        }

        function deleteIncidentTreatment(incidentTreatment) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentTreatmentsService.delete({
                            id: incidentTreatment.id
                        }).done(function () {
                            getIncidentTreatments(true);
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

        $('#CreateNewIncidentTreatmentButton').click(function () {
            _createOrEditModalIT.open();
        });

        $('#ExportToExcelButton').click(function () {
            _incidentTreatmentsService
                .getIncidentTreatmentsToExcel({
                    filter: $('#IncidentTreatmentsTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    fontIconFilter: $('#FontIconFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentTreatmentModalSaved', function () {
            getIncidentTreatments();
        });

        $('#GetIncidentTreatmentsButton').click(function (e) {
            e.preventDefault();
            getIncidentTreatments();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncidentTreatments();
            }
        });





    });
})();
