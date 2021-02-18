(function () {
    $(function () {

        var _$managementReviewsTable = $('#ManagementReviewsTable');
        var _managementReviewsService = abp.services.app.managementReviews;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ManagementReviews.Create'),
            edit: abp.auth.hasPermission('Pages.ManagementReviews.Edit'),
            'delete': abp.auth.hasPermission('Pages.ManagementReviews.Delete')
        };



        var _viewManagementReviewModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviews/ViewmanagementReviewModal',
            modalClass: 'ViewManagementReviewModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$managementReviewsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _managementReviewsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ManagementReviewsTableFilter').val(),
                        minMeetingTypeFilter: $('#MinMeetingTypeFilterId').val(),
                        maxMeetingTypeFilter: $('#MaxMeetingTypeFilterId').val(),
                        minDepartmentFilter: $('#MinDepartmentFilterId').val(),
                        maxDepartmentFilter: $('#MaxDepartmentFilterId').val(),
                        minMeetingDateFilter: getDateFilter($('#MinMeetingDateFilterId')),
                        maxMeetingDateFilter: getDateFilter($('#MaxMeetingDateFilterId')),
                        meetingLocationFilter: $('#MeetingLocationFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 5,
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
                                    window.location = "/App/ManagementReviews/ViewManagementReview/" + data.record.managementReview.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/ManagementReviews/CreateOrEdit/" + data.record.managementReview.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteManagementReview(data.record.managementReview);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "ltMeetingTypeMeetingTypeName",
                    name: "meetingTypeName"
                },
                {
                    targets: 1,
                    data: "organizationUnitDisplayName",
                    name: "departmentName"
                },
                {
                    targets: 2,
                    data: "managementReview.meetingDate",
                    name: "meetingDate",
                    render: function (meetingDate) {
                        if (meetingDate) {
                            return moment(meetingDate).format('L');
                        }
                        return "";
                    }

                },
                {
                    targets: 3,
                    data: "managementReview.meetingLocation",
                    name: "meetingLocation"
                },
                {
                    targets: 4,
                    data: "ltMonitoringFrequencyFrequencyName",
                    name: "lTMonitoringFrequencyFrequencyName"
                }
            ]
        });

        function getManagementReviews() {
            dataTable.ajax.reload();
        }

        function deleteManagementReview(managementReview) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _managementReviewsService.delete({
                            id: managementReview.id
                        }).done(function () {
                            getManagementReviews(true);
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
            _managementReviewsService
                .getManagementReviewsToExcel({
                    filter: $('#ManagementReviewsTableFilter').val(),
                    minMeetingTypeFilter: $('#MinMeetingTypeFilterId').val(),
                    maxMeetingTypeFilter: $('#MaxMeetingTypeFilterId').val(),
                    minDepartmentFilter: $('#MinDepartmentFilterId').val(),
                    maxDepartmentFilter: $('#MaxDepartmentFilterId').val(),
                    minMeetingDateFilter: getDateFilter($('#MinMeetingDateFilterId')),
                    maxMeetingDateFilter: getDateFilter($('#MaxMeetingDateFilterId')),
                    meetingLocationFilter: $('#MeetingLocationFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditManagementReviewModalSaved', function () {
            getManagementReviews();
        });

        $('#GetManagementReviewsButton').click(function (e) {
            e.preventDefault();
            getManagementReviews();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getManagementReviews();
            }
        });
    });
})();