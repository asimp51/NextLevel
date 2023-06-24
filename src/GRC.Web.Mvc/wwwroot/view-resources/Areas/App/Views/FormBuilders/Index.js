(function () {
    $(function () {

        var _$formBuildersTable = $('#FormBuildersTable');
        var _formBuildersService = abp.services.app.formBuilders;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.FormBuilders.Create'),
            edit: abp.auth.hasPermission('Pages.FormBuilders.Edit'),
            'delete': abp.auth.hasPermission('Pages.FormBuilders.Delete')
        };



        var _viewFormBuilderModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FormBuilders/ViewformBuilderModal',
            modalClass: 'ViewFormBuilderModal'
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

        var dataTable = _$formBuildersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _formBuildersService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#FormBuildersTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        jsonDataFilter: $('#JsonDataFilterId').val(),
                        minIsApprovedFilter: $('#MinIsApprovedFilterId').val(),
                        maxIsApprovedFilter: $('#MaxIsApprovedFilterId').val(),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    width: 120,
                    targets: 4,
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
                                    window.location = "/App/FormBuilders/ViewFormBuilder/" + data.record.formBuilder.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/FormBuilders/CreateOrEdit/" + data.record.formBuilder.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteFormBuilder(data.record.formBuilder);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "formBuilder.formName",
                    name: "formName"
                },
                {
                    targets: 1,
                    data: "formBuilder.formDescription",
                    name: "formDescription"
                },

                {
                    targets: 2,
                    data: "formBuilder.isApproved",
                    name: "isApproved"
                },
                {
                    targets: 3,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                }
            ]
        });

        function getFormBuilders() {
            dataTable.ajax.reload();
        }

        function deleteFormBuilder(formBuilder) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _formBuildersService.delete({
                            id: formBuilder.id
                        }).done(function () {
                            getFormBuilders(true);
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
            _formBuildersService
                .getFormBuildersToExcel({
                    filter: $('#FormBuildersTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    jsonDataFilter: $('#JsonDataFilterId').val(),
                    minIsApprovedFilter: $('#MinIsApprovedFilterId').val(),
                    maxIsApprovedFilter: $('#MaxIsApprovedFilterId').val(),
                    organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditFormBuilderModalSaved', function () {
            getFormBuilders();
        });

        $('#GetFormBuildersButton').click(function (e) {
            e.preventDefault();
            getFormBuilders();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getFormBuilders();
            }
        });



    });
})();
