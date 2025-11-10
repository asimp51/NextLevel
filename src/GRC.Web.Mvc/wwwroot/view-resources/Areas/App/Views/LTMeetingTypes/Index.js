ï»¿(function () {
    $(function () {

        var _$ltMeetingTypesTable = $('#LTMeetingTypesTable');
        var _ltMeetingTypesService = abp.services.app.lTMeetingTypes;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.LTMeetingTypes.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.LTMeetingTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.LTMeetingTypes.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTMeetingTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/LTMeetingTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditLTMeetingTypeModal'
        });

        var _viewLTMeetingTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTMeetingTypes/ViewltMeetingTypeModal',
            modalClass: 'ViewLTMeetingTypeModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$ltMeetingTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _ltMeetingTypesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#LTMeetingTypesTableFilter').val(),
                        meetingTypeNameFilter: $('#MeetingTypeNameFilterId').val()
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
                                    _viewLTMeetingTypeModal.open({ id: data.record.ltMeetingType.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.ltMeetingType.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteLTMeetingType(data.record.ltMeetingType);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "ltMeetingType.meetingTypeName",
                    name: "meetingTypeName"
                }
            ]
        });

        function getLTMeetingTypes() {
            dataTable.ajax.reload();
        }

        function deleteLTMeetingType(ltMeetingType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _ltMeetingTypesService.delete({
                            id: ltMeetingType.id
                        }).done(function () {
                            getLTMeetingTypes(true);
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

        $('#CreateNewLTMeetingTypeButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _ltMeetingTypesService
                .getLTMeetingTypesToExcel({
                    filter: $('#LTMeetingTypesTableFilter').val(),
                    meetingTypeNameFilter: $('#MeetingTypeNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLTMeetingTypeModalSaved', function () {
            getLTMeetingTypes();
        });

        $('#GetLTMeetingTypesButton').click(function (e) {
            e.preventDefault();
            getLTMeetingTypes();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getLTMeetingTypes();
            }
        });

        $('.js-thead-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#LTMeetingTypesTable thead').removeClassPrefix('bg-').addClass(theadColor);
        });

        $('.js-tbody-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#LTMeetingTypesTable').removeClassPrefix('bg-').addClass(theadColor);
        });
    });
})();