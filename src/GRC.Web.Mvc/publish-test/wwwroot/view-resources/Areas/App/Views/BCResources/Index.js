(function () {
    $(function () {

        var _$bcResourcesTable = $('#BCResourcesTable');
        var _bcResourcesService = abp.services.app.bCResources;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCResources.Create'),
            edit: abp.auth.hasPermission('Pages.BCResources.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCResources.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCResources/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCResources/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCResourceModal'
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

        var dataTable = _$bcResourcesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _bcResourcesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCResourcesTableFilter').val(),
                        resourceCategoryFilter: $('#ResourceCategoryFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        subcategoryFilter: $('#SubcategoryFilterId').val(),
                        iconFilter: $('#IconFilterId').val(),
                        colorFilter: $('#ColorFilterId').val()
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
                                    _createOrEditModal.open({ id: data.record.bcResource.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCResource(data.record.bcResource);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcResource.resourceCategory",
                    name: "resourceCategory",
                    render: (data, type, row, meta) => {
                        return `<a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon" >
                              
<span class="ml-5"><i class="jstree-icon jstree-themeicon ${row.bcResource.icon}  jstree-themeicon-custom mr-2 mt-1" style="color:${row.bcResource.color}" role="presentation"></i>${data}</span>
                            </a> `
                    }
                },

                {
                    targets: 1,
                    data: "bcResource.description",
                    name: "description"
                },
                {
                    targets: 2,
                    data: "bcResource.subcategory",
                    name: "subcategory"
                },

            ]
        });

        function getBCResources() {
            dataTable.ajax.reload();
        }

        function deleteBCResource(bcResource) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcResourcesService.delete({
                            id: bcResource.id
                        }).done(function () {
                            getBCResources(true);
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

        $('#CreateNewBCResourceButton').click(function () {
            _createOrEditModal.open();
        });



        abp.event.on('app.createOrEditBCResourceModalSaved', function () {
            getBCResources();
        });

        $('#GetBCResourcesButton').click(function (e) {
            e.preventDefault();
            getBCResources();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCResources();
            }
        });



    });
})();
